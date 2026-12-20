using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MazeGame.Bridge;
using MazeGame.Models;
using System.Diagnostics;
using System.Text.Json;
using Timer = System.Windows.Forms.Timer;
namespace MazeGame
{
    public sealed class DoubleBufferedPanel : Panel
    {
        public DoubleBufferedPanel()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer,
                true);
        }
    }

    public partial class MainForm : Form
    {
        GridModel model;
        const int offset = 20;
        string ScriptPath = "";

        HashSet<(int, int)> pathCells = new();
        HashSet<(int, int)> exploredCells = new();
        HashSet<(int, int)> frontierCells = new();

        static readonly Color CardColor = Color.FromArgb(22, 29, 46);
        static readonly Color GridColor = Color.FromArgb(16, 23, 40);
        static readonly Color EdgeColor = Color.FromArgb(35, 44, 68);
        static readonly Color FloorColor = Color.FromArgb(27, 36, 56);
        static readonly Color WallColor = Color.FromArgb(7, 10, 18);
        static readonly Color AccentColor = Color.FromArgb(76, 141, 255);
        static readonly Color AccentDeep = Color.FromArgb(47, 98, 224);
        static readonly Color IdleButton = Color.FromArgb(35, 49, 79);
        static readonly Color GreenColor = Color.FromArgb(59, 224, 122);
        static readonly Color GoldColor = Color.FromArgb(255, 201, 60);
        static readonly Color SalmonColor = Color.FromArgb(255, 122, 107);
        static readonly Color KhakiColor = Color.FromArgb(232, 217, 138);
        static readonly Color MutedColor = Color.FromArgb(124, 137, 168);
        static readonly Color DarkInk = Color.FromArgb(16, 20, 31);

        static readonly SolidBrush gridBrush = new SolidBrush(GridColor);
        static readonly SolidBrush floorBrush = new SolidBrush(FloorColor);
        static readonly SolidBrush wallBrush = new SolidBrush(WallColor);
        static readonly SolidBrush startBrush = new SolidBrush(Color.FromArgb(59, 130, 246));
        static readonly SolidBrush goalBrush = new SolidBrush(GoldColor);
        static readonly SolidBrush pathBrush = new SolidBrush(GreenColor);
        static readonly SolidBrush exploredBrush = new SolidBrush(SalmonColor);
        static readonly SolidBrush frontierBrush = new SolidBrush(KhakiColor);
        static readonly SolidBrush darkInkBrush = new SolidBrush(DarkInk);
        static readonly SolidBrush lightInkBrush = new SolidBrush(Color.FromArgb(150, 163, 192));
        static readonly SolidBrush pathGlowBrush = new SolidBrush(Color.FromArgb(55, 59, 224, 122));
        static readonly SolidBrush hoverBrush = new SolidBrush(Color.FromArgb(40, 76, 141, 255));
        static readonly SolidBrush rookBrush = new SolidBrush(Color.FromArgb(244, 247, 255));
        static readonly SolidBrush rookShadow = new SolidBrush(Color.FromArgb(70, 0, 0, 0));
        static readonly Pen rookPen = new Pen(DarkInk, 2);
        static readonly Pen edgePen = new Pen(EdgeColor);
        static readonly Pen goalPen = new Pen(DarkInk, 2);
        static readonly Pen hoverPen = new Pen(AccentColor, 2);

        Timer uiTimer = new Timer();
        (int Row, int Col)? piece;
        float pieceRow = 0;
        float pieceCol = 0;
        int tick = 0;
        int revealStart = -1000;
        int hoverRow = -1;
        int hoverCol = -1;
        int statusShown = 0;
        string statusText = "Ready";
        PaintStroke? stroke;
        bool strokeChanged;

        public MainForm()
        {
            InitializeComponent();
            model = new GridModel((int)sizeInput.Value);

            string? dir = AppContext.BaseDirectory;
            while (dir != null)
            {

                string p = Path.Combine(dir, "algorithms", "search_algorithms.py");
                if (File.Exists(p))
                {
                    ScriptPath = p;
                    break;
                }
                dir = Path.GetDirectoryName(dir);

            }

            foreach (CellType type in Enum.GetValues<CellType>())
            {
                comboBox1.Items.Add(type);
            }
            comboBox1.SelectedIndex = 0;
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;

            algorithmComboBox.Items.AddRange(new object[] { "DFS", "BFS", "UCS", "Greedy Best-First", "A*" });
            algorithmComboBox.SelectedIndex = 0;
            algorithmComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            algorithmComboBox.SelectedIndexChanged += algorithmComboBox_SelectedIndexChanged;

            RoundCorners(leftPanel, 16);
            RoundCorners(resultsPanel, 16);
            RoundCorners(legendPanel, 14);
            RoundCorners(gridPanel, 18);
            RoundCorners(runHost, 14);
            RoundCorners(button1, 12);
            RoundCorners(createButton, 9);
            RoundCorners(resetButton, 8);
            RoundCorners(clearButton, 8);
            RoundCorners(logoPanel, 9);
            RoundCorners(statusDot, 4);

            ClearSearch();
            revealStart = tick;

            uiTimer.Interval = 60;
            uiTimer.Tick += uiTimer_Tick;
            uiTimer.Start();
        }

        private void RoundCorners(Control c, int radius)
        {
            c.Region = new Region(RoundRect(new Rectangle(0, 0, c.Width, c.Height), radius));
        }

        static GraphicsPath RoundRect(Rectangle r, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        static Color Blend(Color a, Color b, float t)
        {
            return Color.FromArgb(
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t));
        }

        private float RevealAmount()
        {
            float t = (tick - revealStart) / 11f;
            if (t < 0) t = 0;
            if (t > 1) t = 1;
            return t;
        }

        private bool GlowReady()
        {
            return button1.Enabled && model.Start != null && model.Goals.Count > 0;
        }

        private void uiTimer_Tick(object? sender, EventArgs e)
        {
            tick++;

            if (RevealAmount() < 1f) gridPanel.Invalidate();

            if (GlowReady())
            {
                float phase = (float)((Math.Sin(tick * 0.12) + 1) / 2);
                button1.BackColor = Blend(AccentDeep, AccentColor, phase);
                runHost.Invalidate();
            }
            else if (button1.BackColor != IdleButton)
            {
                button1.BackColor = IdleButton;
            }

            if (!button1.Enabled && statusText != "Searching the maze")
            {
                SetStatus("Searching the maze", AccentColor);
            }

            if (piece != null)
            {
                float dr = piece.Value.Row - pieceRow;
                float dc = piece.Value.Col - pieceCol;

                if (Math.Abs(dr) + Math.Abs(dc) > 3f)
                {
                    pieceRow = piece.Value.Row;
                    pieceCol = piece.Value.Col;
                }
                else
                {
                    pieceRow += dr * 0.55f;
                    pieceCol += dc * 0.55f;
                }

                if (Math.Abs(piece.Value.Row - pieceRow) + Math.Abs(piece.Value.Col - pieceCol) > 0.02f)
                {
                    gridPanel.Invalidate();
                }
            }

            if (statusShown < statusText.Length)
            {
                statusShown += 2;
                if (statusShown > statusText.Length) statusShown = statusText.Length;
                statusLabel.Text = statusText.Substring(0, statusShown);
            }
        }

        private void SetStatus(string text, Color dot)
        {
            statusText = text;
            statusShown = 0;
            statusLabel.Text = "";
            statusDot.BackColor = dot;
        }

        private void gridPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath card = RoundRect(new Rectangle(0, 0, gridPanel.Width - 1, gridPanel.Height - 1), 18))
            {
                g.FillPath(gridBrush, card);
                g.DrawPath(edgePen, card);
            }

            int cellSize = GetCellSize();
            if (cellSize <= 0) return;

            bool showHeuristics = IsHeuristicAlgorithmSelected() && model.Goals.Count > 0;
            using var heuristicFont = new Font(Font.FontFamily, Math.Max(6, Math.Min(9, cellSize * 0.45f)), FontStyle.Bold);
            using var heuristicFormat = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            foreach (var cell in pathCells)
            {
                int px = offset + cell.Item2 * cellSize;
                int py = offset + cell.Item1 * cellSize;
                using (GraphicsPath halo = RoundRect(new Rectangle(px - 2, py - 2, cellSize + 4, cellSize + 4), Math.Max(4, cellSize / 5)))
                {
                    g.FillPath(pathGlowBrush, halo);
                }
            }

            float reveal = RevealAmount();

            for (int r = 0; r < model.Size; r++)
            {
                for (int c = 0; c < model.Size; c++)
                {
                    int x = offset + c * cellSize;
                    int y = offset + r * cellSize;

                    Brush brush;
                    if (model.Cells[r, c] == CellType.Wall)
                        brush = wallBrush;
                    else if (model.Cells[r, c] == CellType.Start)
                        brush = startBrush;
                    else if (model.Cells[r, c] == CellType.Goal)
                        brush = goalBrush;
                    else if (pathCells.Contains((r, c)))
                        brush = pathBrush;
                    else if (exploredCells.Contains((r, c)))
                        brush = exploredBrush;
                    else if (frontierCells.Contains((r, c)))
                        brush = frontierBrush;
                    else
                        brush = floorBrush;

                    float t = reveal * 1.9f - (r + c) * 0.05f;
                    if (t < 0) t = 0;
                    if (t > 1) t = 1;

                    int grow = (int)((cellSize - 4) * (0.35f + 0.65f * t));
                    if (grow < 3) continue;

                    int gx = x + (cellSize - grow) / 2;
                    int gy = y + (cellSize - grow) / 2;
                    int radius = Math.Max(3, Math.Min(grow / 6, grow / 2));

                    using (GraphicsPath tile = RoundRect(new Rectangle(gx, gy, grow, grow), radius))
                    {
                        g.FillPath(brush, tile);
                    }

                    if (model.Cells[r, c] == CellType.Start)
                    {
                        int cx = x + cellSize / 2;
                        int cy = y + cellSize / 2;
                        int s = Math.Max(3, cellSize / 6);
                        Point[] play = {
                            new Point(cx - s / 2, cy - s),
                            new Point(cx + s, cy),
                            new Point(cx - s / 2, cy + s)
                        };
                        g.FillPolygon(Brushes.White, play);
                    }

                    if (model.Cells[r, c] == CellType.Goal)
                    {
                        int cx = x + cellSize / 2;
                        int cy = y + cellSize / 2;
                        int rr = Math.Max(4, cellSize / 4);
                        g.DrawEllipse(goalPen, cx - rr, cy - rr, rr * 2, rr * 2);
                        g.FillEllipse(darkInkBrush, cx - rr / 2, cy - rr / 2, rr, rr);

                        if (model.Goals.Count > 1)
                        {
                            int index = model.Goals.IndexOf((r, c)) + 1;
                            g.DrawString("G" + index, Font, darkInkBrush, x + 3, y + 2);
                        }
                    }

                    if (showHeuristics)
                    {
                        int heuristic = model.Goals.Min(goal =>
                            Math.Abs(r - goal.Row) + Math.Abs(c - goal.Col));
                        g.DrawString(
                            heuristic.ToString(),
                            heuristicFont,
                            brush == floorBrush ? lightInkBrush : darkInkBrush,
                            new RectangleF(x, y, cellSize, cellSize),
                            heuristicFormat);
                    }
                }
            }

            if (hoverRow >= 0 && hoverCol >= 0 && hoverRow < model.Size && hoverCol < model.Size)
            {
                int hx = offset + hoverCol * cellSize;
                int hy = offset + hoverRow * cellSize;
                int hr = Math.Max(3, cellSize / 6);
                using (GraphicsPath hot = RoundRect(new Rectangle(hx + 1, hy + 1, cellSize - 2, cellSize - 2), hr))
                {
                    g.FillPath(hoverBrush, hot);
                    g.DrawPath(hoverPen, hot);
                }
            }

            if (piece != null)
            {
                int px = offset + (int)(pieceCol * cellSize);
                int py = offset + (int)(pieceRow * cellSize);
                DrawRook(g, px, py, cellSize);
            }
        }

        private void DrawRook(Graphics g, int x, int y, int cellSize)
        {
            if (cellSize < 16) return;

            int w = Math.Max(10, cellSize / 2);
            int h = Math.Max(12, cellSize * 3 / 5);
            int left = x + (cellSize - w) / 2;
            int top = y + (cellSize - h) / 2;

            int baseH = Math.Max(3, h / 6);
            int barH = Math.Max(2, h / 6);
            int teethH = Math.Max(3, h / 5);
            int toothW = Math.Max(3, w / 4);
            int bodyTop = top + teethH + barH;
            int bodyBottom = top + h - baseH;

            g.FillEllipse(rookShadow, left - 2, top + h - baseH, w + 4, baseH + 3);

            g.FillRectangle(rookBrush, left, top + h - baseH, w, baseH);
            g.DrawRectangle(rookPen, left, top + h - baseH, w, baseH);

            Point[] body = {
                new Point(left + w / 5, bodyTop),
                new Point(left + w - w / 5, bodyTop),
                new Point(left + w - w / 8, bodyBottom),
                new Point(left + w / 8, bodyBottom)
            };
            g.FillPolygon(rookBrush, body);
            g.DrawPolygon(rookPen, body);

            g.FillRectangle(rookBrush, left, top + teethH, w, barH);
            g.DrawRectangle(rookPen, left, top + teethH, w, barH);

            g.FillRectangle(rookBrush, left, top, toothW, teethH);
            g.FillRectangle(rookBrush, left + (w - toothW) / 2, top, toothW, teethH);
            g.FillRectangle(rookBrush, left + w - toothW, top, toothW, teethH);
            g.DrawRectangle(rookPen, left, top, toothW, teethH);
            g.DrawRectangle(rookPen, left + (w - toothW) / 2, top, toothW, teethH);
            g.DrawRectangle(rookPen, left + w - toothW, top, toothW, teethH);
        }

        private void legendPanel_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            string[] names = { "Start", "Goal", "Wall", "Path", "Explored", "Frontier" };
            Brush[] colors = { startBrush, goalBrush, wallBrush, pathBrush, exploredBrush, frontierBrush };

            for (int i = 0; i < names.Length; i++)
            {
                int x = 14 + i * 83;
                int y = 19;

                using (GraphicsPath swatch = RoundRect(new Rectangle(x, y, 14, 14), 4))
                {
                    e.Graphics.FillPath(colors[i], swatch);
                }
                e.Graphics.DrawString(names[i], legendPanel.Font, lightInkBrush, x + 21, y + 1);
            }
        }

        private void logoPanel_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (Pen path = new Pen(Color.White, 2))
            {
                e.Graphics.DrawLine(path, 9, 21, 15, 21);
                e.Graphics.DrawLine(path, 15, 21, 15, 9);
                e.Graphics.DrawLine(path, 15, 9, 21, 9);
            }
            e.Graphics.FillEllipse(Brushes.White, 6, 18, 6, 6);
            e.Graphics.FillEllipse(Brushes.White, 18, 6, 6, 6);
        }

        private void runHost_Paint(object sender, PaintEventArgs e)
        {
            if (!GlowReady()) return;

            float phase = (float)((Math.Sin(tick * 0.12) + 1) / 2);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            for (int i = 0; i < 4; i++)
            {
                int alpha = (int)((14 + 62 * phase) / (i + 1));
                using (Pen glow = new Pen(Color.FromArgb(alpha, AccentColor), 2))
                {
                    using (GraphicsPath halo = RoundRect(new Rectangle(4 - i, 4 - i, runHost.Width - 8 + i * 2, runHost.Height - 8 + i * 2), 12 + i))
                    {
                        e.Graphics.DrawPath(glow, halo);
                    }
                }
            }
        }

        private void algorithmComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            heuristicInfoLabel.Visible = IsHeuristicAlgorithmSelected();
            gridPanel.Invalidate();
        }

        private bool IsHeuristicAlgorithmSelected()
        {
            string? algorithm = algorithmComboBox.SelectedItem?.ToString();
            return algorithm == "A*" || algorithm == "Greedy Best-First";
        }

        private void createButton_Click(object sender, EventArgs e)
        {
            ResetGrid((int)sizeInput.Value);
        }

        private void resetButton_Click(object sender, EventArgs e)
        {
            ResetGrid(model.Size);
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            ClearSearch();
            gridPanel.Invalidate();
        }

        private void ResetGrid(int size)
        {
            EndStroke();
            model = new GridModel(size);
            ClearSearch();
            hoverRow = -1;
            hoverCol = -1;
            revealStart = tick;
            gridPanel.Invalidate();
        }

        private void gridPanel_Resize(object sender, EventArgs e)
        {
            gridPanel.Invalidate();
        }

        private void sizeInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                createButton.PerformClick();
                e.SuppressKeyPress = true;
            }
        }

        private int GetCellSize()
        {
            return (Math.Min(gridPanel.Width, gridPanel.Height) - 2 * offset) / model.Size;
        }

        private void gridPanel_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            if (GetCellSize() <= 0 || comboBox1.SelectedItem is not CellType tool) return;

            this.ActiveControl = null;

            gridPanel.Capture = true;

            var (gx, gy) = ToGridUnits(e.Location);
            stroke = new PaintStroke(model, tool, gx, gy);
            ApplyStrokeResult(stroke.Begin());
        }

        private void gridPanel_MouseMove(object sender, MouseEventArgs e)
        {
            TrackHover(e);

            if (stroke == null) return;

            if ((MouseButtons & MouseButtons.Left) == 0)
            {
                EndStroke();
                return;
            }

            var (gx, gy) = ToGridUnits(e.Location);
            ApplyStrokeResult(stroke.MoveTo(gx, gy));
        }

        private void gridPanel_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) EndStroke();
        }

        private void gridPanel_MouseCaptureChanged(object? sender, EventArgs e)
        {
            if (!gridPanel.Capture) EndStroke();
        }

        private void EndStroke()
        {
            if (stroke == null) return;
            stroke = null;
            strokeChanged = false;
            if (gridPanel.Capture) gridPanel.Capture = false;
        }

        private void ApplyStrokeResult(bool changed)
        {
            if (!changed) return;

            if (!strokeChanged)
            {
                strokeChanged = true;
                ClearSearch();
            }
            gridPanel.Invalidate();
        }

        private (double X, double Y) ToGridUnits(Point p)
        {
            double cellSize = GetCellSize();
            return ((p.X - offset) / cellSize, (p.Y - offset) / cellSize);
        }

        private void gridPanel_MouseLeave(object sender, EventArgs e)
        {
            hoverRow = -1;
            hoverCol = -1;
            gridPanel.Invalidate();
        }

        private void TrackHover(MouseEventArgs e)
        {
            int cellSize = GetCellSize();
            int row = -1;
            int col = -1;

            if (cellSize > 0 && e.X >= offset && e.Y >= offset)
            {
                col = (e.X - offset) / cellSize;
                row = (e.Y - offset) / cellSize;
                if (col >= model.Size || row >= model.Size)
                {
                    row = -1;
                    col = -1;
                }
            }

            if (row != hoverRow || col != hoverCol)
            {
                hoverRow = row;
                hoverCol = col;
                gridPanel.Invalidate();
            }
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            if (model.Start == null)
            {
                MessageBox.Show("Choose a start cell first.");
                return;
            }
            if (model.Goals.Count == 0)
            {
                MessageBox.Show("Choose at least one goal.");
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
                walls = walls,
                algorithm = (string)algorithmComboBox.SelectedItem!
            };

            string inputPath = Path.Combine(Path.GetTempPath(), "maze_input.json");
            File.WriteAllText(inputPath, JsonSerializer.Serialize(input));

            var info = new ProcessStartInfo("python", $"\"{ScriptPath}\" \"{inputPath}\"")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            string output, error;
            int exitCode;
            try
            {
                using var p = Process.Start(info)!;
                output = p.StandardOutput.ReadToEnd();
                error = p.StandardError.ReadToEnd();
                p.WaitForExit();
                exitCode = p.ExitCode;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Couldn't start Python: " + ex.Message);
                return;
            }

            if (exitCode != 0)
            {
                MessageBox.Show(error, "Python error");
                return;
            }

            var result = JsonSerializer.Deserialize<SearchResult>(output)!;

            ClearSearch();
            gridPanel.Invalidate();

            button1.Enabled = false;
            int delay = speedSlider.Value;

            for (int i = 0; i < result.Explored.Count; i++)
            {
                var cell = result.Explored[i];
                var explored = (cell[0], cell[1]);
                frontierCells.Remove(explored);
                exploredCells.Add(explored);

                if (i < result.FrontierAdded.Count)
                {
                    foreach (var added in result.FrontierAdded[i])
                    {
                        var frontier = (added[0], added[1]);
                        if (!exploredCells.Contains(frontier) && !pathCells.Contains(frontier))
                            frontierCells.Add(frontier);
                    }
                }

                piece = explored;
                gridPanel.Invalidate();
                await Task.Delay(delay);
            }

            frontierCells.Clear();

            foreach (var cell in result.Path)
            {
                var path = (cell[0], cell[1]);
                exploredCells.Remove(path);
                pathCells.Add(path);
                piece = path;
                gridPanel.Invalidate();
                await Task.Delay(delay);
            }

            button1.Enabled = true;
            ShowResults(result);
            gridPanel.Invalidate();
        }

        private void ClearSearch()
        {
            pathCells.Clear();
            exploredCells.Clear();
            frontierCells.Clear();
            resultsLabel.Text = "";
            piece = null;
            resultsAlgoLabel.Text = algorithmComboBox.SelectedItem?.ToString() ?? "";
            SetStatus("Ready", MutedColor);
        }

        private void ShowResults(SearchResult r)
        {
            resultsAlgoLabel.Text = r.Algorithm;

            if (r.Path.Count == 0)
            {
                resultsLabel.Text =
                    "GOAL        none reached\n" +
                    "EXPLORED    " + r.Expanded + " nodes\n" +
                    "TIME        " + r.TimeMs + " ms\n" +
                    "\n" +
                    "No path found.";
                SetStatus("No path found", SalmonColor);
                return;
            }

            int goalNumber = model.Goals.FindIndex(g => g.Row == r.GoalReached![0] && g.Col == r.GoalReached[1]) + 1;
            string pathText = string.Join(" > ", r.Path.Select(p => $"({p[0]},{p[1]})"));

            resultsLabel.Text =
                "GOAL        G" + goalNumber + "\n" +
                "PATH COST   " + r.PathCost + "\n" +
                "EXPLORED    " + r.Expanded + " nodes\n" +
                "TIME        " + r.TimeMs + " ms\n" +
                "\n" +
                "PATH  " + r.Path.Count + " steps\n" +
                pathText;

            SetStatus("Path found in " + r.TimeMs + " ms", GreenColor);
        }

        private void resultsLabel_Click(object sender, EventArgs e)
        {

        }

        private void speedSlider_Scroll(object sender, EventArgs e)
        {
            speedLabel.Text = "SPEED   " + speedSlider.Value + " ms";
        }
    }
}
