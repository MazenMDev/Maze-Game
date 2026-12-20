using System.Drawing.Drawing2D;
using System.Drawing.Text;
using MazeGame.Audio;
using MazeGame.Controls;
using MazeGame.Models;

namespace MazeGame
{
    public partial class MainForm
    {
        const int BoardMargin = 24;
        const int BoardInset = 6;
        const double CellFadeMs = 120;
        const double PathFadeMs = 160;
        const double GoalPulseMs = 560;

        struct CellFx
        {
            public Color From;
            public double Start;
            public double Duration;
        }

        CellFx[,] cellFx;
        double effectsUntil;
        double goalPulseStart = double.NegativeInfinity;
        (int Row, int Col) goalPulseCell;

        int hoverRow = -1;
        int hoverCol = -1;
        PaintStroke? stroke;
        MouseButtons strokeButton;
        bool strokeChanged;

        Font? numberFont;
        float numberFontSize;
        readonly SolidBrush cellBrush = new(Color.Black);

        double Now => clock.Elapsed.TotalMilliseconds;

        readonly record struct BoardLayout(int Pitch, int Gap, int X, int Y, int Span)
        {
            public int CellSize => Pitch - Gap;
            public RectangleF CellRect(int r, int c) => new(X + c * Pitch, Y + r * Pitch, Pitch - Gap, Pitch - Gap);
        }

        BoardLayout GetBoardLayout()
        {
            int w = gridPanel.ClientSize.Width;
            int h = gridPanel.ClientSize.Height;
            int available = Math.Min(w, h) - 2 * (BoardMargin + BoardInset);
            int pitch = Math.Max(2, available / model.Size);
            int gap = pitch >= 8 ? 1 : 0;
            int span = model.Size * pitch - gap;
            return new BoardLayout(pitch, gap, (w - span) / 2, (h - span) / 2, span);
        }

        Color TargetColor(int r, int c)
        {
            switch (model.Cells[r, c])
            {
                case CellType.Wall: return Theme.Required.Obstacle;
                case CellType.Start: return Theme.Required.Start;
                case CellType.Goal: return Theme.Required.Goal;
            }
            var cell = (r, c);
            if (pathCells.Contains(cell)) return Theme.Required.Path;
            if (exploredCells.Contains(cell)) return Theme.Required.Explored;
            if (frontierCells.Contains(cell)) return Theme.Required.Frontier;
            return Theme.Floor;
        }

        Color DisplayColor(int r, int c, double now)
        {
            Color target = TargetColor(r, c);
            ref CellFx fx = ref cellFx[r, c];
            if (fx.Duration <= 0) return target;
            double t = (now - fx.Start) / fx.Duration;
            if (t >= 1)
            {
                fx.Duration = 0;
                return target;
            }
            return Theme.Lerp(fx.From, target, Theme.EaseOut(t));
        }

        void BeginCellFx(int r, int c, double now, double duration = CellFadeMs)
        {
            if (!model.InBounds(r, c)) return;
            Color from = DisplayColor(r, c, now);
            cellFx[r, c] = new CellFx { From = from, Start = now, Duration = duration };
            effectsUntil = Math.Max(effectsUntil, now + duration);
        }

        void StartGoalPulse(int r, int c, double now)
        {
            goalPulseCell = (r, c);
            goalPulseStart = now;
            effectsUntil = Math.Max(effectsUntil, now + GoalPulseMs);
        }

        bool BoardEffectsActive(double now) => now < effectsUntil;

        void gridPanel_Paint(object? sender, PaintEventArgs e)
        {
            long presented = stateVersion;
            double now = Now;
            Graphics g = e.Graphics;
            g.Clear(Theme.Window);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            var L = GetBoardLayout();
            if (L.CellSize >= 2)
            {
                DrawBoard(g, L, now);
            }

            cues.Present(presented, Now);
        }

        void DrawBoard(Graphics g, BoardLayout L, double now)
        {
            var frame = new RectangleF(L.X - BoardInset, L.Y - BoardInset, L.Span + 2 * BoardInset, L.Span + 2 * BoardInset);
            using (var b = new SolidBrush(Theme.BoardFrame)) Theme.FillRound(g, b, frame, 8);

            float radius = L.CellSize >= 24 ? 3 : L.CellSize >= 12 ? 2 : 0;
            bool showNumbers = L.CellSize >= 18 && IsHeuristicAlgorithm(selectedAlgorithm);
            if (showNumbers) EnsureNumberFont(L.CellSize);
            using var floorInk = new SolidBrush(Color.FromArgb(120, Theme.Ink));
            using var colourInk = new SolidBrush(Color.FromArgb(165, Theme.Ink));
            int floorArgb = Theme.Floor.ToArgb();
            float inset = Math.Max(1.5f, L.CellSize * 0.06f);

            var piece = playback?.PiecePosition();
            (int Row, int Col)? rookResting = playback is { IsFinished: true } && piece is var (pr, pc) ? ((int)pr, (int)pc) : null;

            using var cellShape = radius > 0 ? Theme.RoundRect(new RectangleF(0, 0, L.CellSize, L.CellSize), radius) : null;

            for (int r = 0; r < model.Size; r++)
            {
                for (int c = 0; c < model.Size; c++)
                {
                    var rect = L.CellRect(r, c);
                    cellBrush.Color = DisplayColor(r, c, now);
                    if (cellShape == null)
                    {
                        g.FillRectangle(cellBrush, rect);
                    }
                    else
                    {
                        g.TranslateTransform(rect.X, rect.Y);
                        g.FillPath(cellBrush, cellShape);
                        g.TranslateTransform(-rect.X, -rect.Y);
                    }

                    switch (model.Cells[r, c])
                    {
                        case CellType.Start:
                            DrawStartPiece(g, rect, 1f);
                            break;
                        case CellType.Goal:
                            if (rookResting != (r, c)) DrawGoalPiece(g, rect, 1f, r, c);
                            break;
                        case CellType.Empty when showNumbers:
                            var ink = cellBrush.Color.ToArgb() == floorArgb ? floorInk : colourInk;
                            int gv = GValue(r, c);
                            if (gv >= 0)
                                g.DrawString(NumberText(gv), numberFont!, ink, rect.X + inset - 1, rect.Y + inset - 2);
                            int hv = HValue(r, c);
                            if (hv >= 0)
                            {
                                string text = NumberText(hv);
                                var size = g.MeasureString(text, numberFont!, PointF.Empty, StringFormat.GenericTypographic);
                                g.DrawString(text, numberFont!, ink, rect.Right - inset - size.Width, rect.Bottom - inset - size.Height,
                                    StringFormat.GenericTypographic);
                            }
                            break;
                    }
                }
            }

            DrawGoalPulse(g, L, now);
            DrawHover(g, L, radius);
            if (piece is (double row, double col)) DrawRook(g, L, row, col, radius);
        }

        static readonly string[] Numbers = Enumerable.Range(0, 200).Select(i => i.ToString()).ToArray();
        static string NumberText(int v) => v < Numbers.Length ? Numbers[v] : v.ToString();

        void EnsureNumberFont(int cellSize)
        {
            float size = Math.Clamp(cellSize * 0.2f, 6f, 8.25f);
            if (numberFont != null && Math.Abs(size - numberFontSize) < 0.01f) return;
            numberFont?.Dispose();
            numberFont = new Font("Segoe UI", size, FontStyle.Regular);
            numberFontSize = size;
        }

        static void DrawStartPiece(Graphics g, RectangleF rect, float alpha) =>
            ChessPieces.Draw(g, ChessPiece.Pawn, rect, 0.74f, Color.FromArgb((int)(255 * alpha), Color.White));

        void DrawGoalPiece(Graphics g, RectangleF rect, float alpha, int r, int c)
        {
            var ink = Color.FromArgb((int)(255 * alpha), Theme.Ink);
            int index = model.Goals.Count > 1 && rect.Width >= 22 && alpha >= 1f ? model.Goals.IndexOf((r, c)) + 1 : 0;
            if (index <= 0)
            {
                ChessPieces.Draw(g, ChessPiece.Queen, rect, 0.8f, ink);
                return;
            }
            var shifted = new RectangleF(rect.X + rect.Width * 0.1f, rect.Y + rect.Height * 0.08f, rect.Width, rect.Height);
            ChessPieces.Draw(g, ChessPiece.Queen, shifted, 0.7f, ink);
            TextRenderer.DrawText(g, "G" + index, Theme.Tiny, new Point((int)rect.X + 2, (int)rect.Y + 1), Theme.Ink, TextFormatFlags.NoPadding);
        }

        void DrawRook(Graphics g, BoardLayout L, double row, double col, float radius)
        {
            var rect = new RectangleF((float)(L.X + col * L.Pitch), (float)(L.Y + row * L.Pitch), L.CellSize, L.CellSize);
            if (L.CellSize < 16)
            {
                using var pen = new Pen(Theme.Ink, 1.5f);
                Theme.DrawRound(g, pen, RectangleF.Inflate(rect, 1, 1), radius + 1);
                return;
            }
            ChessPieces.Draw(g, ChessPiece.Rook, rect, 0.8f, Color.White, Theme.Ink, shadow: true);
        }

        void DrawGoalPulse(Graphics g, BoardLayout L, double now)
        {
            double t = (now - goalPulseStart) / GoalPulseMs;
            if (t < 0 || t >= 1) return;
            var rect = L.CellRect(goalPulseCell.Row, goalPulseCell.Col);
            float grow = (float)(Theme.EaseOut(t) * L.Pitch * 0.7);
            var ring = RectangleF.Inflate(rect, grow, grow);
            int alpha = (int)(200 * (1 - t));
            using var pen = new Pen(Color.FromArgb(alpha, Theme.Required.Goal), 2.5f);
            Theme.DrawRound(g, pen, ring, 4 + grow / 2);
        }

        void DrawHover(Graphics g, BoardLayout L, float radius)
        {
            if (IsBusy || !model.InBounds(hoverRow, hoverCol)) return;
            var rect = L.CellRect(hoverRow, hoverCol);
            var type = model.Cells[hoverRow, hoverCol];
            var tool = stroke == null ? selectedTool : CellType.Empty;

            if (stroke == null)
            {
                switch (tool)
                {
                    case CellType.Wall when type == CellType.Empty:
                        Ghost(Theme.Required.Obstacle, 90);
                        break;
                    case CellType.Wall when type == CellType.Wall:
                        Ghost(Theme.Floor, 170);
                        break;
                    case CellType.Start when type == CellType.Empty:
                        Ghost(Theme.Required.Start, 110);
                        DrawStartPiece(g, rect, 0.7f);
                        break;
                    case CellType.Goal when type == CellType.Empty:
                        Ghost(Theme.Required.Goal, 120);
                        DrawGoalPiece(g, rect, 0.5f, hoverRow, hoverCol);
                        break;
                    case CellType.Goal when type == CellType.Goal:
                    case CellType.Empty when type != CellType.Empty:
                        Ghost(Theme.Floor, 170);
                        break;
                }
            }

            using var pen = new Pen(Color.FromArgb(120, Theme.Ink), 1f);
            Theme.DrawRound(g, pen, new RectangleF(rect.X + 0.5f, rect.Y + 0.5f, rect.Width - 1, rect.Height - 1), radius);

            void Ghost(Color color, int alpha)
            {
                using var b = new SolidBrush(Color.FromArgb(alpha, color));
                Theme.FillRound(g, b, rect, radius);
            }
        }

        void gridPanel_MouseDown(object? sender, MouseEventArgs e)
        {
            if (IsBusy || stroke != null) return;
            CellType tool;
            if (e.Button == MouseButtons.Left) tool = selectedTool;
            else if (e.Button == MouseButtons.Right) tool = CellType.Empty;
            else return;

            ActiveControl = null;
            gridPanel.Capture = true;
            strokeButton = e.Button;

            var (gx, gy) = ToGridUnits(e.Location);
            var s = new PaintStroke(model, tool, gx, gy);
            stroke = s;
            ApplyStroke(() => s.Begin());
        }

        void gridPanel_MouseMove(object? sender, MouseEventArgs e)
        {
            TrackHover(e.Location);
            if (stroke == null) return;

            if ((MouseButtons & strokeButton) == 0)
            {
                EndStroke();
                return;
            }

            var (gx, gy) = ToGridUnits(e.Location);
            var s = stroke;
            ApplyStroke(() => s.MoveTo(gx, gy));
        }

        void gridPanel_MouseUp(object? sender, MouseEventArgs e)
        {
            if (e.Button == strokeButton) EndStroke();
        }

        void gridPanel_MouseCaptureChanged(object? sender, EventArgs e)
        {
            if (!gridPanel.Capture) EndStroke();
        }

        void gridPanel_MouseLeave(object? sender, EventArgs e)
        {
            hoverRow = -1;
            hoverCol = -1;
            UpdateNodeReadout();
            gridPanel.Invalidate();
        }

        void EndStroke()
        {
            if (stroke == null) return;
            stroke = null;
            strokeChanged = false;
            if (gridPanel.Capture) gridPanel.Capture = false;
            gridPanel.Invalidate();
        }

        void ApplyStroke(Func<bool> step)
        {
            var before = (CellType[,])model.Cells.Clone();
            if (!step()) return;

            if (!strokeChanged)
            {
                strokeChanged = true;
                if (pathCells.Count > 0 || exploredCells.Count > 0 || frontierCells.Count > 0) ClearSearch(animate: true);
            }

            double now = Now;
            for (int r = 0; r < model.Size; r++)
            {
                for (int c = 0; c < model.Size; c++)
                {
                    if (before[r, c] == model.Cells[r, c]) continue;
                    var after = model.Cells[r, c];
                    model.Cells[r, c] = before[r, c];
                    BeginCellFx(r, c, now, CellFadeMs);
                    model.Cells[r, c] = after;
                }
            }

            EnsureFrameTimer();
            UpdateRunState();
            UpdateNodeReadout();
            gridPanel.Invalidate();
        }

        (double X, double Y) ToGridUnits(Point p)
        {
            var L = GetBoardLayout();
            return ((p.X - L.X) / (double)L.Pitch, (p.Y - L.Y) / (double)L.Pitch);
        }

        void TrackHover(Point p)
        {
            var (gx, gy) = ToGridUnits(p);
            int row = (int)Math.Floor(gy);
            int col = (int)Math.Floor(gx);
            if (!model.InBounds(row, col)) { row = -1; col = -1; }

            if (row != hoverRow || col != hoverCol)
            {
                hoverRow = row;
                hoverCol = col;
                UpdateNodeReadout();
                gridPanel.Invalidate();
            }
        }
    }
}
