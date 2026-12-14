using System;
using System.Drawing;
using System.Windows.Forms;
using MazeGame.Bridge;
using MazeGame.Models;
using System.Diagnostics;
using System.Text.Json;

namespace MazeGame {
    public sealed class DoubleBufferedPanel : Panel {
        public DoubleBufferedPanel() {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer,
                true);
        }
    }

    public partial class MainForm : Form {
        GridModel model;
        const int offset = 20;
        string ScriptPath = "";

        HashSet<(int, int)> pathCells = new();
        HashSet<(int, int)> exploredCells = new();
        HashSet<(int, int)> frontierCells = new();

        public MainForm() {
            InitializeComponent();
            model = new GridModel((int)sizeInput.Value);

            string? dir = AppContext.BaseDirectory;
            while (dir != null){

                string p=Path.Combine(dir, "algorithms", "search_algorithms.py");
                if (File.Exists(p)){
                    ScriptPath=p;
                    break;
                }
                dir=Path.GetDirectoryName(dir);

            }

            foreach (CellType type in Enum.GetValues<CellType>()) {
                comboBox1.Items.Add(type);
            }
            comboBox1.SelectedIndex = 0;
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;

            algorithmComboBox.Items.AddRange(new object[] { "DFS", "BFS", "UCS", "Greedy Best-First", "A*" });
            algorithmComboBox.SelectedIndex = 0;
            algorithmComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            algorithmComboBox.SelectedIndexChanged += algorithmComboBox_SelectedIndexChanged;
        }

        private void gridPanel_Paint(object sender, PaintEventArgs e) {
            int cellSize = GetCellSize();
            if (cellSize <= 0) return;
            bool showHeuristics = IsHeuristicAlgorithmSelected() && model.Goals.Count > 0;
            using var heuristicFont = new Font(Font.FontFamily, Math.Max(6, Math.Min(9, cellSize * 0.45f)), FontStyle.Bold);
            using var heuristicFormat = new StringFormat {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            for (int r = 0; r < model.Size; r++) {
                for (int c = 0; c < model.Size; c++) {
                    int x = offset + c * cellSize;
                    int y = offset + r * cellSize;

                    Brush brush;
                    if (model.Cells[r, c] == CellType.Wall)
                        brush = Brushes.Black;
                    else if (model.Cells[r, c] == CellType.Start)
                        brush = Brushes.DodgerBlue;
                    else if (model.Cells[r, c] == CellType.Goal)
                        brush = Brushes.Gold;
                    else if (pathCells.Contains((r, c)))
                        brush = Brushes.LimeGreen;
                    else if (exploredCells.Contains((r, c)))
                        brush = Brushes.Salmon;
                    else if (frontierCells.Contains((r, c)))
                        brush = Brushes.Khaki;
                    else
                        brush = Brushes.White;

                    e.Graphics.FillRectangle(brush, x, y, cellSize, cellSize);
                    e.Graphics.DrawRectangle(Pens.Black, x, y, cellSize, cellSize);

                    if (model.Cells[r, c] == CellType.Goal) {
                        int index = model.Goals.IndexOf((r, c)) + 1;
                        e.Graphics.DrawString("G" + index, Font, Brushes.Black, x + 2, y + 2);
                    }

                    if (showHeuristics) {
                        int heuristic = model.Goals.Min(goal =>
                            Math.Abs(r - goal.Row) + Math.Abs(c - goal.Col));
                        e.Graphics.DrawString(
                            heuristic.ToString(),
                            heuristicFont,
                            Brushes.Black,
                            new RectangleF(x, y, cellSize, cellSize),
                            heuristicFormat);
                    }
                }
            }
        }

        private void algorithmComboBox_SelectedIndexChanged(object? sender, EventArgs e) {
            heuristicInfoLabel.Visible = IsHeuristicAlgorithmSelected();
            gridPanel.Invalidate();
        }

        private bool IsHeuristicAlgorithmSelected() {
            string? algorithm = algorithmComboBox.SelectedItem?.ToString();
            return algorithm == "A*" || algorithm == "Greedy Best-First";
        }

        private void createButton_Click(object sender, EventArgs e) {
            ResetGrid((int)sizeInput.Value);
        }

        private void resetButton_Click(object sender, EventArgs e) {
            ResetGrid(model.Size);
        }

        private void clearButton_Click(object sender, EventArgs e) {
            ClearSearch();
            gridPanel.Invalidate();
        }

        private void ResetGrid(int size) {
            model = new GridModel(size);
            ClearSearch();
            gridPanel.Invalidate();
        }

        private void gridPanel_Resize(object sender, EventArgs e) {
            gridPanel.Invalidate();
        }

        private void sizeInput_KeyDown(object sender, KeyEventArgs e) {
            if (e.KeyCode == Keys.Enter) {
                createButton.PerformClick();
                e.SuppressKeyPress = true;
            }
        }

        private int GetCellSize() {
            return (Math.Min(gridPanel.Width, gridPanel.Height) - 2 * offset) / model.Size;
        }

        private void gridPanel_MouseDown(object sender, MouseEventArgs e) {
            PaintCellFromMouse(e);
        }

        private void gridPanel_MouseMove(object sender, MouseEventArgs e) {
            if (e.Button == MouseButtons.Left) {
                PaintCellFromMouse(e);
            }
        }

        private void PaintCellFromMouse(MouseEventArgs e) {
            int cellSize = GetCellSize();
            if (cellSize <= 0) return;
            if (e.X < offset || e.Y < offset) return;

            int c = (e.X - offset) / cellSize;
            int r = (e.Y - offset) / cellSize;
            if (c >= model.Size || r >= model.Size) return;

            CellType mode = (CellType)comboBox1.SelectedItem!;
            this.ActiveControl = null;

            switch (mode) {
                case CellType.Wall:
                    model.ToggleWall(r, c);
                    break;
                case CellType.Start:
                    model.SetStart(r, c);
                    break;
                case CellType.Goal:
                    model.ToggleGoal(r, c);
                    break;
                case CellType.Empty:
                    model.Erase(r, c);
                    break;
            }

            ClearSearch();
            gridPanel.Invalidate();
        }

        private async void button1_Click(object sender, EventArgs e) {
            if (model.Start == null) {
                MessageBox.Show("Choose a start cell first.");
                return;
            }
            if (model.Goals.Count == 0) {
                MessageBox.Show("Choose at least one goal.");
                return;
            }

            var walls = new List<int[]>();
            for (int r = 0; r < model.Size; r++)
                for (int c = 0; c < model.Size; c++)
                    if (model.Cells[r, c] == CellType.Wall)
                        walls.Add(new[] { r, c });

            var input = new {
                size = model.Size,
                start = new[] { model.Start.Value.Row, model.Start.Value.Col },
                goals = model.Goals.Select(g => new[] { g.Row, g.Col }).ToList(),
                walls = walls,
                algorithm = (string)algorithmComboBox.SelectedItem!
            };

            string inputPath = Path.Combine(Path.GetTempPath(), "maze_input.json");
            File.WriteAllText(inputPath, JsonSerializer.Serialize(input));

            var info = new ProcessStartInfo("python", $"\"{ScriptPath}\" \"{inputPath}\"") {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            string output, error;
            int exitCode;
            try {
                using var p = Process.Start(info)!;
                output = p.StandardOutput.ReadToEnd();
                error = p.StandardError.ReadToEnd();
                p.WaitForExit();
                exitCode = p.ExitCode;
            }
            catch (Exception ex) {
                MessageBox.Show("Couldn't start Python: " + ex.Message);
                return;
            }

            if (exitCode != 0) {
                MessageBox.Show(error, "Python error");
                return;
            }

            var result = JsonSerializer.Deserialize<SearchResult>(output)!;

            ClearSearch();
            gridPanel.Invalidate();

            button1.Enabled = false;
            int delay = speedSlider.Value;

            for (int i = 0; i < result.Explored.Count; i++) {
                var cell = result.Explored[i];
                var explored = (cell[0], cell[1]);
                frontierCells.Remove(explored);
                exploredCells.Add(explored);

                if (i < result.FrontierAdded.Count) {
                    foreach (var added in result.FrontierAdded[i]) {
                        var frontier = (added[0], added[1]);
                        if (!exploredCells.Contains(frontier) && !pathCells.Contains(frontier))
                            frontierCells.Add(frontier);
                    }
                }

                gridPanel.Invalidate();
                await Task.Delay(delay);
            }

            frontierCells.Clear();

            foreach (var cell in result.Path) {
                var path = (cell[0], cell[1]);
                exploredCells.Remove(path);
                pathCells.Add(path);
                gridPanel.Invalidate();
                await Task.Delay(delay);
            }

            button1.Enabled = true;
            ShowResults(result);
            gridPanel.Invalidate();
        }

        private void ClearSearch() {
            pathCells.Clear();
            exploredCells.Clear();
            frontierCells.Clear();
            resultsLabel.Text = "";
        }

        private void ShowResults(SearchResult r) {
            if (r.Path.Count == 0) {
                resultsLabel.Text = $"Algorithm: {r.Algorithm}\nNo path found\nExplored nodes: {r.Expanded}";
                return;
            }

            int goalNumber = model.Goals.FindIndex(g => g.Row == r.GoalReached![0] && g.Col == r.GoalReached[1]) + 1;
            string pathText = string.Join(" > ", r.Path.Select(p => $"({p[0]},{p[1]})"));

            resultsLabel.Text =
                $"Algorithm: {r.Algorithm}\n" +
                $"Goal reached: G{goalNumber}\n" +
                $"Path: {pathText}\n" +
                $"Path cost: {r.PathCost}\n" +
                $"Explored nodes: {r.Expanded}\n" +
                $"Time: {r.TimeMs} ms";
        }

        private void resultsLabel_Click(object sender, EventArgs e) {

        }
    }
}