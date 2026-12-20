using System.Diagnostics;
using System.Text.Json;
using MazeGame.Animation;
using MazeGame.Audio;
using MazeGame.Bridge;
using MazeGame.Controls;
using MazeGame.Models;
using Timer = System.Windows.Forms.Timer;

namespace MazeGame
{
    public partial class MainForm : Form
    {
        static readonly string[] AlgorithmIds = { "BFS", "DFS", "UCS", "Greedy Best-First", "A*" };

        static readonly Dictionary<string, string> AlgorithmNotes = new()
        {
            ["BFS"] = "Expands the shallowest node first (first in, first out).",
            ["DFS"] = "Expands the deepest node first (last in, first out). The path may not be shortest.",
            ["UCS"] = "Expands the node with the lowest path cost g(n).",
            ["Greedy Best-First"] = "Expands the node with the lowest h(n). Fast, but not always shortest.",
            ["A*"] = "Expands the node with the lowest f(n) = g(n) + h(n). Finds a shortest path.",
        };

        const string CellKeyNote = "Cells show g(n) top-left and h(n) bottom-right.";

        static char OrderingKey(string algorithm) => algorithm switch
        {
            "UCS" => 'g',
            "Greedy Best-First" => 'h',
            "A*" => 'f',
            _ => ' ',
        };

        GridModel model;
        readonly string scriptPath;
        readonly string pythonInputPath = Path.Combine(Path.GetTempPath(), "maze_input.json");

        readonly HashSet<(int, int)> pathCells = new();
        readonly HashSet<(int, int)> exploredCells = new();
        readonly HashSet<(int, int)> frontierCells = new();

        CellType selectedTool = CellType.Wall;
        string selectedAlgorithm = "BFS";
        readonly GraphiteButton[] toolButtons;
        readonly GraphiteButton[] algorithmButtons;

        SearchPlayback? playback;
        int runId;
        bool searchRunning;
        (int Row, int Col)? currentNode;
        (int Row, int Col)? readoutCell;
        int[,] gValues;
        int[,] hValues;
        readonly List<PlaybackEvent> eventBuffer = new();

        readonly Stopwatch clock = Stopwatch.StartNew();
        readonly Timer frameTimer = new() { Interval = 15 };
        double lastFrameMs;

        long stateVersion;

        readonly SoundBank? soundBank;
        readonly WaveOutPlayer? soundPlayer;
        readonly SoundCues cues;

        public MainForm()
        {
            InitializeComponent();
            model = new GridModel(sizeStepper.Value);
            cellFx = new CellFx[model.Size, model.Size];
            gValues = NewValueGrid(model.Size);
            hValues = NewValueGrid(model.Size);
            scriptPath = FindScript();

            toolButtons = new[] { toolWall, toolStart, toolGoal, toolErase };
            toolWall.Tag = CellType.Wall;
            toolStart.Tag = CellType.Start;
            toolGoal.Tag = CellType.Goal;
            toolErase.Tag = CellType.Empty;

            algorithmButtons = new[] { algoBfs, algoDfs, algoUcs, algoGreedy, algoAstar };
            for (int i = 0; i < algorithmButtons.Length; i++) algorithmButtons[i].Tag = AlgorithmIds[i];

            try
            {
                soundBank = SoundBank.Create();
                soundPlayer = new WaveOutPlayer(SoundBank.SampleRate);
            }
            catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException or OutOfMemoryException)
            {
                soundBank = null;
                soundPlayer = null;
            }
            cues = new SoundCues(soundBank, soundPlayer is { IsAvailable: true } ? soundPlayer : null);

            ApplyTheme();
            frameTimer.Tick += FrameTick;

            SelectTool(CellType.Wall);
            SelectAlgorithm("BFS");
            UpdateSpeedLabel();
            UpdateSoundAvailability();
            UpdateNewGridButton();
            ClearSearch(animate: false);
        }

        static string FindScript()
        {
            string? dir = AppContext.BaseDirectory;
            while (dir != null)
            {
                string p = Path.Combine(dir, "algorithms", "search_algorithms.py");
                if (File.Exists(p)) return p;
                dir = Path.GetDirectoryName(dir);
            }
            return "";
        }

        void ApplyTheme()
        {
            BackColor = Theme.Window;
            ForeColor = Theme.Text;
            sidebar.BackColor = Theme.Panel;
            gridPanel.BackColor = Theme.Window;

            foreach (var section in new[] { mazeSection, algorithmSection, playbackSection })
            {
                section.Font = Theme.Section;
                section.ForeColor = Theme.TextMuted;
            }
            foreach (var caption in new[] { sizeCaption, speedCaption, soundCaption })
            {
                caption.Font = Theme.Body;
                caption.ForeColor = Theme.TextSecondary;
            }
            speedValue.Font = Theme.Body;
            speedValue.ForeColor = Theme.Text;
            algorithmInfo.Font = Theme.Small;
            algorithmInfo.ForeColor = Theme.TextMuted;
            shortcutHint.Font = Theme.Small;
            shortcutHint.ForeColor = Theme.TextMuted;

            toolWall.SwatchColor = Theme.Required.Obstacle;
            toolStart.SwatchColor = Theme.Required.Start;
            toolGoal.SwatchColor = Theme.Required.Goal;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            WindowChrome.Apply(Handle, Theme.Window, Theme.TextSecondary, Theme.Border);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            frameTimer.Stop();
            cues.Cancel();
            soundPlayer?.Dispose();
            soundBank?.Dispose();
            base.OnFormClosed(e);
        }

        void sidebar_Paint(object? sender, PaintEventArgs e)
        {
            using var pen = new Pen(Theme.Border);
            e.Graphics.DrawLine(pen, sidebar.Width - 1, 0, sidebar.Width - 1, sidebar.Height);
        }

        void SelectTool(CellType tool)
        {
            selectedTool = tool;
            foreach (var b in toolButtons) b.Checked = (CellType)b.Tag! == tool;
            gridPanel.Invalidate();
        }

        void SelectAlgorithm(string id)
        {
            selectedAlgorithm = id;
            foreach (var b in algorithmButtons) b.Checked = (string)b.Tag! == id;
            algorithmInfo.Text = IsHeuristicAlgorithm(id) ? AlgorithmNotes[id] + "\n\n" + CellKeyNote : AlgorithmNotes[id];
            if (!IsBusy) resultsView.SetAlgorithm(id);
            resultsView.ShowCellKey = IsHeuristicAlgorithm(id);
            UpdateNodeReadout();
            gridPanel.Invalidate();
        }

        static bool IsHeuristicAlgorithm(string id) => id is "A*" or "Greedy Best-First";

        void toolButton_Click(object? sender, EventArgs e)
        {
            if (sender is GraphiteButton { Tag: CellType tool }) SelectTool(tool);
        }

        void algorithmButton_Click(object? sender, EventArgs e)
        {
            if (sender is not GraphiteButton { Tag: string id } || IsBusy) return;
            if (id == selectedAlgorithm) return;
            SelectAlgorithm(id);
            if (pathCells.Count > 0 || exploredCells.Count > 0) ClearSearch(animate: true);
        }

        void sizeStepper_ValueChanged(object? sender, EventArgs e) => UpdateNewGridButton();

        void UpdateNewGridButton()
        {
            int v = sizeStepper.Value;
            newGridButton.Text = v == model.Size ? "Reset grid" : $"Create {v} × {v} grid";
        }

        void newGridButton_Click(object? sender, EventArgs e)
        {
            if (IsBusy) return;
            ResetGrid(sizeStepper.Value);
        }

        void ResetGrid(int size)
        {
            EndStroke();
            ClearSearch(animate: false);
            model = new GridModel(size);
            cellFx = new CellFx[size, size];
            gValues = NewValueGrid(size);
            hValues = NewValueGrid(size);
            hoverRow = -1;
            hoverCol = -1;
            UpdateNewGridButton();
            UpdateRunState();
            gridPanel.Invalidate();
        }

        void speedSlider_ValueChanged(object? sender, EventArgs e) => UpdateSpeedLabel();

        void UpdateSpeedLabel()
        {
            double ms = speedSlider.MsPerStep;
            speedValue.Text = (ms >= 20 ? Math.Round(ms / 5) * 5 : Math.Round(ms)) + " ms per step";
        }

        void soundToggle_CheckedChanged(object? sender, EventArgs e)
        {
            cues.Enabled = soundToggle.Checked;
            if (!soundToggle.Checked) soundPlayer?.StopAll();
        }

        void UpdateSoundAvailability()
        {
            bool available = soundPlayer is { IsAvailable: true } && soundBank != null;
            soundToggle.Enabled = available;
            if (!available)
            {
                soundToggle.Checked = false;
                soundCaption.Text = "Sound unavailable";
            }
            cues.Enabled = available && soundToggle.Checked;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Space:
                    RunOrSkip();
                    return true;
                case Keys.Escape when IsPlaying:
                    SkipToEnd();
                    return true;
                case Keys.D1 or Keys.NumPad1 when !IsBusy: SelectTool(CellType.Wall); return true;
                case Keys.D2 or Keys.NumPad2 when !IsBusy: SelectTool(CellType.Start); return true;
                case Keys.D3 or Keys.NumPad3 when !IsBusy: SelectTool(CellType.Goal); return true;
                case Keys.D4 or Keys.NumPad4 when !IsBusy: SelectTool(CellType.Empty); return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        bool IsPlaying => playback != null && !playback.IsFinished;
        bool IsBusy => searchRunning || IsPlaying;

        void runButton_Click(object? sender, EventArgs e) => RunOrSkip();

        void clearButton_Click(object? sender, EventArgs e)
        {
            if (searchRunning) return;
            ClearSearch(animate: true);
        }

        void RunOrSkip()
        {
            if (IsPlaying) SkipToEnd();
            else _ = StartSearchAsync();
        }

        void UpdateRunState()
        {
            if (IsBusy) return;
            bool ready = model.Start != null && model.Goals.Count > 0;
            runButton.Style = ready ? GraphiteButtonStyle.Primary : GraphiteButtonStyle.Secondary;
            if (pathCells.Count == 0 && exploredCells.Count == 0)
            {
                if (ready) resultsView.SetStatus("Ready to run", StatusTone.Neutral);
                else resultsView.SetStatus(MissingSetupMessage(), StatusTone.Hint);
            }
        }

        string MissingSetupMessage() =>
            model.Start == null && model.Goals.Count == 0 ? "Place a start and a goal"
            : model.Start == null ? "Place a start"
            : "Place at least one goal";

        async Task StartSearchAsync()
        {
            if (searchRunning) return;
            if (model.Start == null || model.Goals.Count == 0)
            {
                resultsView.SetStatus(MissingSetupMessage() + " to run", StatusTone.Hint);
                return;
            }
            if (scriptPath.Length == 0)
            {
                resultsView.SetStatus("Couldn't find search_algorithms.py", StatusTone.Failure);
                return;
            }

            var walls = new List<int[]>();
            for (int r = 0; r < model.Size; r++)
                for (int c = 0; c < model.Size; c++)
                    if (model.Cells[r, c] == CellType.Wall)
                        walls.Add(new[] { r, c });

            var input = new
            {
                size = model.Size,
                start = new[] { model.Start.Value.Row, model.Start.Value.Col },
                goals = model.Goals.Select(g => new[] { g.Row, g.Col }).ToList(),
                walls,
                algorithm = selectedAlgorithm,
            };

            ClearSearch(animate: true);
            searchRunning = true;
            SetEditingLocked(true);
            runButton.Style = GraphiteButtonStyle.Secondary;
            resultsView.SetAlgorithm(selectedAlgorithm);
            resultsView.SetStatus("Searching…", StatusTone.Busy);

            (int ExitCode, string Output, string Error) run;
            try
            {
                string json = JsonSerializer.Serialize(input);
                run = await Task.Run(() => RunPython(json));
            }
            catch (Exception ex)
            {
                searchRunning = false;
                SetEditingLocked(false);
                resultsView.SetStatus("Couldn't start Python", StatusTone.Failure);
                MessageBox.Show(this, "Couldn't start Python: " + ex.Message, "Maze Search Game", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            searchRunning = false;
            if (run.ExitCode != 0)
            {
                SetEditingLocked(false);
                resultsView.SetStatus("The search script failed", StatusTone.Failure);
                MessageBox.Show(this, run.Error, "Python error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SearchResult? result;
            try { result = JsonSerializer.Deserialize<SearchResult>(run.Output); }
            catch (JsonException) { result = null; }
            if (result == null)
            {
                SetEditingLocked(false);
                resultsView.SetStatus("The search script returned no result", StatusTone.Failure);
                return;
            }

            StartPlayback(result);
        }

        (int, string, string) RunPython(string json)
        {
            File.WriteAllText(pythonInputPath, json);
            var info = new ProcessStartInfo("python", $"\"{scriptPath}\" \"{pythonInputPath}\"")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using var p = Process.Start(info)!;
            var stderr = p.StandardError.ReadToEndAsync();
            string output = p.StandardOutput.ReadToEnd();
            p.WaitForExit();
            return (p.ExitCode, output, stderr.Result);
        }

        void StartPlayback(SearchResult result)
        {
            ClearSearch(animate: false);
            runId++;
            playback = new SearchPlayback(result);
            cues.BeginRun(runId);

            SetEditingLocked(true);
            runButton.Style = GraphiteButtonStyle.Secondary;
            runButton.Text = "Skip to end";
            resultsView.SetAlgorithm(result.Algorithm);
            resultsView.SetStatus("Exploring nodes…", StatusTone.Busy);
            ShowLiveMetrics();

            lastFrameMs = Now;
            frameTimer.Start();
            FrameTick(null, EventArgs.Empty);
        }

        void FrameTick(object? sender, EventArgs e)
        {
            double now = Now;
            double elapsed = Math.Min(now - lastFrameMs, 100);
            lastFrameMs = now;

            bool changed = false;
            if (playback != null && !playback.IsFinished)
            {
                eventBuffer.Clear();
                playback.Advance(elapsed, speedSlider.MsPerStep, eventBuffer);
                if (eventBuffer.Count > 0)
                {
                    ApplyEvents(eventBuffer, now, instant: false);
                    changed = true;
                }
            }

            bool effects = BoardEffectsActive(now);
            if (changed || effects || IsPlaying)
            {
                gridPanel.Invalidate();
                gridPanel.Update();
            }

            if (!IsPlaying && !effects) frameTimer.Stop();
        }

        void EnsureFrameTimer()
        {
            if (frameTimer.Enabled) return;
            lastFrameMs = Now;
            frameTimer.Start();
        }

        void ApplyEvents(List<PlaybackEvent> events, double now, bool instant)
        {
            var pb = playback!;
            var result = pb.Result;
            int run = runId;
            stateVersion++;

            foreach (var ev in events)
            {
                var cell = (ev.Row, ev.Col);
                switch (ev.Kind)
                {
                    case PlaybackEventKind.NodeExplored:
                        if (!instant) BeginCellFx(ev.Row, ev.Col, now);
                        frontierCells.Remove(cell);
                        exploredCells.Add(cell);
                        SetNodeValues(ev.Row, ev.Col, result.ExploredG, result.ExploredH, ev.Index);
                        if (ev.Index < result.FrontierAdded.Count)
                        {
                            var added = result.FrontierAdded[ev.Index];
                            for (int j = 0; j < added.Count; j++)
                            {
                                var f = (added[j][0], added[j][1]);
                                if (exploredCells.Contains(f) || pathCells.Contains(f)) continue;
                                if (ev.Index < result.FrontierAddedG.Count)
                                    SetNodeValues(f.Item1, f.Item2, result.FrontierAddedG[ev.Index], result.FrontierAddedH.ElementAtOrDefault(ev.Index), j);
                                if (frontierCells.Contains(f)) continue;
                                if (!instant) BeginCellFx(f.Item1, f.Item2, now);
                                frontierCells.Add(f);
                            }
                        }
                        currentNode = cell;
                        readoutCell = cell;
                        if (!instant)
                            cues.Raise(CueKind.NodeExplored, run, stateVersion, now, (double)(ev.Index + 1) / pb.ExploredTotal);
                        break;

                    case PlaybackEventKind.PathStep:
                        if (ev.Index == 0)
                        {
                            foreach (var f in frontierCells.ToList())
                            {
                                if (!instant) BeginCellFx(f.Item1, f.Item2, now);
                                frontierCells.Remove(f);
                                gValues[f.Item1, f.Item2] = -1;
                                hValues[f.Item1, f.Item2] = -1;
                            }
                            currentNode = null;
                        }
                        if (!instant) BeginCellFx(ev.Row, ev.Col, now, PathFadeMs);
                        exploredCells.Remove(cell);
                        pathCells.Add(cell);
                        readoutCell = cell;
                        break;

                    case PlaybackEventKind.GoalReached:
                        StartGoalPulse(ev.Row, ev.Col, now);
                        cues.Raise(CueKind.GoalReached, run, stateVersion, now);
                        break;

                    case PlaybackEventKind.Finished:
                        OnPlaybackFinished();
                        break;
                }
            }

            if (!pb.IsFinished)
            {
                resultsView.SetStatus(pb.ExploredShown < pb.ExploredTotal ? "Exploring nodes…" : "Tracing the path…", StatusTone.Busy);
                ShowLiveMetrics();
            }
            UpdateNodeReadout();
        }

        void SetNodeValues(int r, int c, List<int>? g, List<int>? h, int index)
        {
            if (g != null && index < g.Count) gValues[r, c] = g[index];
            if (h != null && index < h.Count) hValues[r, c] = h[index];
        }

        int Heuristic(int r, int c)
        {
            if (model.Goals.Count == 0) return -1;
            int best = int.MaxValue;
            foreach (var goal in model.Goals) best = Math.Min(best, Math.Abs(r - goal.Row) + Math.Abs(c - goal.Col));
            return best;
        }

        int GValue(int r, int c) => gValues[r, c];
        int HValue(int r, int c) => hValues[r, c] >= 0 ? hValues[r, c] : Heuristic(r, c);

        void UpdateNodeReadout()
        {
            (int Row, int Col)? cell = null;
            string caption = "";
            if (IsPlaying)
            {
                cell = readoutCell;
                caption = playback!.ExploredShown < playback.ExploredTotal ? "expanding" : "on the path";
            }
            else if (model.InBounds(hoverRow, hoverCol) && model.Cells[hoverRow, hoverCol] != CellType.Wall)
            {
                cell = (hoverRow, hoverCol);
            }
            else if (readoutCell != null)
            {
                cell = readoutCell;
                caption = model.Cells[readoutCell.Value.Row, readoutCell.Value.Col] == CellType.Goal ? "goal" : "";
            }

            if (cell is not (int r, int c) || !model.InBounds(r, c))
            {
                resultsView.SetNode(null, model.Goals.Count == 0 ? "Place a goal to see h(n)." : null);
                return;
            }
            int g = GValue(r, c), h = HValue(r, c);
            if (model.Cells[r, c] == CellType.Start) g = 0;
            resultsView.SetNode(new NodeReadout(r, c, g >= 0 ? g : null, h >= 0 ? h : null, OrderingKey(selectedAlgorithm), caption));
        }

        void SkipToEnd()
        {
            if (!IsPlaying) return;
            eventBuffer.Clear();
            playback!.SkipToEnd(eventBuffer);
            ApplyEvents(eventBuffer, Now, instant: true);
            EnsureFrameTimer();
            gridPanel.Invalidate();
        }

        void OnPlaybackFinished()
        {
            currentNode = null;
            runButton.Text = "Run search";
            SetEditingLocked(false);
            ShowResults(playback!.Result);
        }

        void SetEditingLocked(bool locked)
        {
            foreach (var b in toolButtons) b.Enabled = !locked;
            foreach (var b in algorithmButtons) b.Enabled = !locked;
            sizeStepper.Enabled = !locked;
            newGridButton.Enabled = !locked;
            clearButton.Enabled = !searchRunning;
            if (locked) EndStroke();
            else UpdateRunState();
            gridPanel.Invalidate();
        }

        void ClearSearch(bool animate)
        {
            bool wasPlaying = IsPlaying;
            playback = null;
            runId++;
            cues.Cancel();

            double now = Now;
            if (animate)
            {
                foreach (var c in exploredCells.Concat(frontierCells).Concat(pathCells).ToList())
                    BeginCellFx(c.Item1, c.Item2, now);
                EnsureFrameTimer();
            }
            else
            {
                Array.Clear(cellFx);
            }
            goalPulseStart = double.NegativeInfinity;

            pathCells.Clear();
            exploredCells.Clear();
            frontierCells.Clear();
            currentNode = null;
            readoutCell = null;
            ClearValueGrid(gValues);
            ClearValueGrid(hValues);
            stateVersion++;

            runButton.Text = "Run search";
            if (wasPlaying) SetEditingLocked(false);
            resultsView.SetAlgorithm(selectedAlgorithm);
            resultsView.SetPath(Array.Empty<(int, int)>());
            resultsView.SetMetrics(new[]
            {
                ("Goal reached", "–"), ("Path cost g(n)", "–"), ("Nodes explored", "–"), ("Time", "–"),
            });
            UpdateRunState();
            UpdateNodeReadout();
            gridPanel.Invalidate();
        }

        static int[,] NewValueGrid(int size)
        {
            var grid = new int[size, size];
            ClearValueGrid(grid);
            return grid;
        }

        static void ClearValueGrid(int[,] grid)
        {
            for (int r = 0; r < grid.GetLength(0); r++)
                for (int c = 0; c < grid.GetLength(1); c++)
                    grid[r, c] = -1;
        }

        void ShowLiveMetrics()
        {
            resultsView.SetMetrics(new[]
            {
                ("Goal reached", "–"), ("Path cost g(n)", "–"),
                ("Nodes explored", (playback?.ExploredShown ?? 0).ToString()), ("Time", "–"),
            });
        }

        void ShowResults(SearchResult r)
        {
            resultsView.SetAlgorithm(r.Algorithm);
            string time = r.TimeMs.ToString("0.###") + " ms";

            if (r.Path.Count == 0)
            {
                resultsView.SetMetrics(new[]
                {
                    ("Goal reached", "None"), ("Path cost g(n)", "–"), ("Nodes explored", r.Expanded.ToString()), ("Time", time),
                });
                resultsView.SetPath(Array.Empty<(int, int)>(), "No goal is reachable from the start.");
                resultsView.SetStatus("No path found", StatusTone.Failure);
                return;
            }

            int goalNumber = r.GoalReached == null ? 0
                : model.Goals.FindIndex(g => g.Row == r.GoalReached[0] && g.Col == r.GoalReached[1]) + 1;
            resultsView.SetMetrics(new[]
            {
                ("Goal reached", goalNumber > 0 ? $"G{goalNumber}  ({r.GoalReached![0]},{r.GoalReached[1]})" : "Yes"),
                ("Path cost g(n)", r.PathCost.ToString()),
                ("Nodes explored", r.Expanded.ToString()),
                ("Time", time),
            });
            resultsView.SetPath(r.Path.Select(p => (p[0], p[1])).ToList());
            resultsView.SetStatus("Path found in " + time, StatusTone.Success);
        }
    }
}
