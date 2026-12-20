using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace MazeGame.Controls
{
    public enum StatusTone { Neutral, Busy, Hint, Success, Failure }

    public readonly record struct NodeReadout(int Row, int Col, int? G, int? H, char Key, string Caption);

    public class ResultsView : Control
    {
        const int Pad = 18;

        string algorithm = "";
        string status = "Ready";
        StatusTone tone = StatusTone.Neutral;
        IReadOnlyList<(string Label, string Value)> metrics = Array.Empty<(string, string)>();
        IReadOnlyList<(int Row, int Col)> path = Array.Empty<(int, int)>();
        string emptyPathText = "Run a search to see the path.";
        NodeReadout? node;
        string nodeHint = "Hover a cell to see its g(n) and h(n).";

        static readonly (string Label, Color Color)[] Legend =
        {
            ("Start", Theme.Required.Start),
            ("Goal(s)", Theme.Required.Goal),
            ("Obstacle", Theme.Required.Obstacle),
            ("Explored", Theme.Required.Explored),
            ("Frontier", Theme.Required.Frontier),
            ("Final path", Theme.Required.Path),
        };

        public ResultsView()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Panel;
        }

        public string StatusText => status;

        bool showCellKey;
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ShowCellKey
        {
            get => showCellKey;
            set
            {
                if (showCellKey == value) return;
                showCellKey = value;
                Invalidate();
            }
        }

        public void SetAlgorithm(string name)
        {
            if (algorithm == name) return;
            algorithm = name;
            Invalidate();
        }

        public void SetStatus(string text, StatusTone newTone)
        {
            if (status == text && tone == newTone) return;
            status = text;
            tone = newTone;
            AccessibleDescription = text;
            Invalidate();
        }

        public void SetMetrics(IReadOnlyList<(string Label, string Value)> rows)
        {
            metrics = rows;
            Invalidate();
        }

        public void SetPath(IReadOnlyList<(int Row, int Col)> cells, string? emptyText = null)
        {
            path = cells;
            emptyPathText = emptyText ?? "Run a search to see the path.";
            Invalidate();
        }

        public void SetNode(NodeReadout? readout, string? hint = null)
        {
            hint ??= "Hover a cell to see its g(n) and h(n).";
            if (Nullable.Equals(node, readout) && hint == nodeHint) return;
            node = readout;
            nodeHint = hint;
            Invalidate();
        }

        protected override void OnPaintBackground(PaintEventArgs e) { }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Theme.Panel);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var line = new Pen(Theme.Border)) g.DrawLine(line, 0, 0, 0, Height);

            int w = Width - 2 * Pad;
            int y = 18;

            DrawText(g, "Result", Theme.Section, Theme.TextMuted, Pad, y, w);
            y += 22;
            DrawText(g, algorithm, Theme.Title, Theme.Text, Pad - 1, y, w);
            y += 34;

            using (var dot = new SolidBrush(ToneColor(tone))) g.FillEllipse(dot, Pad, y + 5, 8, 8);
            DrawText(g, status, Theme.Body, tone == StatusTone.Neutral ? Theme.TextSecondary : Theme.Text, Pad + 16, y, w - 16);
            y += 30;

            Divider(g, y);
            y += 12;

            foreach (var (label, value) in metrics)
            {
                DrawText(g, label, Theme.Body, Theme.TextSecondary, Pad, y, w);
                TextRenderer.DrawText(g, value, Theme.BodyStrong, new Rectangle(Pad, y, w, 20), Theme.Text,
                    TextFormatFlags.Right | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
                y += 24;
            }

            y += 6;
            Divider(g, y);
            y += 14;

            y = DrawNode(g, y, w);

            Divider(g, y);
            y += 14;

            int legendTop = Height - Pad - 18 - 3 * 24 - 36;

            DrawText(g, "Path", Theme.Section, Theme.TextMuted, Pad, y, w);
            if (path.Count > 0)
            {
                TextRenderer.DrawText(g, path.Count + " cells", Theme.Small, new Rectangle(Pad, y, w, 18), Theme.TextMuted,
                    TextFormatFlags.Right | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            }
            y += 22;
            DrawPath(g, new Rectangle(Pad, y, w, Math.Max(0, legendTop - y - 16)));

            DrawLegend(g, legendTop, w);
        }

        int DrawNode(Graphics g, int y, int w)
        {
            DrawText(g, "Node", Theme.Section, Theme.TextMuted, Pad, y, w);
            if (node is NodeReadout n)
            {
                string where = $"({n.Row},{n.Col})" + (n.Caption.Length > 0 ? "  " + n.Caption : "");
                TextRenderer.DrawText(g, where, Theme.Small, new Rectangle(Pad, y, w, 18), Theme.TextSecondary,
                    TextFormatFlags.Right | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            }
            y += 24;

            if (node is not NodeReadout cell)
            {
                DrawText(g, nodeHint, Theme.Small, Theme.TextMuted, Pad, y, w);
                return y + 30;
            }

            int? f = cell.G.HasValue && cell.H.HasValue ? cell.G + cell.H : null;
            var columns = new (char Key, string Label, int? Value)[]
            {
                ('g', "g(n) cost", cell.G), ('h', "h(n) to goal", cell.H), ('f', "f(n) = g + h", f),
            };
            const int gap = 6;
            int colWidth = (w - 2 * gap) / 3;
            for (int i = 0; i < columns.Length; i++)
            {
                var (key, label, value) = columns[i];
                int x = Pad + i * (colWidth + gap);
                bool driving = key == cell.Key;
                var box = new RectangleF(x, y, colWidth, 46);
                if (driving)
                {
                    using var fill = new SolidBrush(Theme.Raised);
                    using var edge = new Pen(Theme.BorderStrong);
                    Theme.FillRound(g, fill, box, 5);
                    Theme.DrawRound(g, edge, box, 5);
                }
                TextRenderer.DrawText(g, value?.ToString() ?? "–", Theme.Metric, new Rectangle(x + 8, y + 4, colWidth - 10, 24),
                    driving || cell.Key == ' ' ? Theme.Text : Theme.TextSecondary,
                    TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
                TextRenderer.DrawText(g, label, Theme.Small, new Rectangle(x + 8, y + 28, colWidth - 10, 16),
                    driving ? Theme.TextSecondary : Theme.TextMuted,
                    TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }
            return y + 46 + 14;
        }

        void Divider(Graphics g, int y)
        {
            using var pen = new Pen(Theme.Border);
            g.DrawLine(pen, Pad, y, Width - Pad, y);
        }

        static void DrawText(Graphics g, string text, Font font, Color color, int x, int y, int width)
        {
            TextRenderer.DrawText(g, text, font, new Rectangle(x, y, width, font.Height + 4), color,
                TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        }

        static Color ToneColor(StatusTone t) => t switch
        {
            StatusTone.Busy => Theme.Text,
            StatusTone.Hint => Theme.TextSecondary,
            StatusTone.Success => Theme.Required.Path,
            StatusTone.Failure => Theme.Required.Explored,
            _ => Theme.TextMuted,
        };

        void DrawPath(Graphics g, Rectangle area)
        {
            if (path.Count == 0)
            {
                DrawText(g, emptyPathText, Theme.Small, Theme.TextMuted, area.X, area.Y, area.Width);
                return;
            }

            const TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;
            Font font = Theme.Small;
            int lineHeight = font.Height + 3;
            int maxLines = Math.Max(1, area.Height / lineHeight);
            int arrowWidth = TextRenderer.MeasureText(g, " → ", font, Size.Empty, flags).Width;

            var tokens = path.Select(p => $"({p.Row},{p.Col})").ToList();
            var widths = tokens.Select(t => TextRenderer.MeasureText(g, t, font, Size.Empty, flags).Width).ToList();

            var positions = new List<(int Line, int X)>();
            int line = 0, x = 0;
            for (int i = 0; i < tokens.Count; i++)
            {
                int needed = widths[i] + (i < tokens.Count - 1 ? arrowWidth : 0);
                if (x > 0 && x + widths[i] > area.Width) { line++; x = 0; }
                positions.Add((line, x));
                x += needed;
            }

            int shown = tokens.Count;
            string? tail = null;
            if (positions[^1].Line >= maxLines)
            {
                shown = positions.FindLastIndex(p => p.Line < maxLines) + 1;
                while (shown > 1)
                {
                    tail = "+" + (tokens.Count - shown) + " more";
                    var last = positions[shown - 1];
                    int end = last.X + widths[shown - 1] + arrowWidth;
                    int tailWidth = TextRenderer.MeasureText(g, tail, font, Size.Empty, flags).Width;
                    if (last.Line < maxLines && end + tailWidth <= area.Width) break;
                    shown--;
                }
            }

            for (int i = 0; i < shown; i++)
            {
                var (ln, px) = positions[i];
                int py = area.Y + ln * lineHeight;
                TextRenderer.DrawText(g, tokens[i], font, new Point(area.X + px, py), Theme.TextSecondary, flags);
                if (i < tokens.Count - 1)
                    TextRenderer.DrawText(g, " → ", font, new Point(area.X + px + widths[i], py), Theme.TextMuted, flags);
            }

            if (tail != null && shown > 0)
            {
                var (ln, px) = positions[shown - 1];
                TextRenderer.DrawText(g, tail, font, new Point(area.X + px + widths[shown - 1] + arrowWidth, area.Y + ln * lineHeight),
                    Theme.TextMuted, flags);
            }
        }

        void DrawLegend(Graphics g, int top, int w)
        {
            Divider(g, top - 12);
            DrawText(g, "Legend", Theme.Section, Theme.TextMuted, Pad, top, w);
            int colWidth = w / 2;
            using var border = new Pen(Color.FromArgb(56, 255, 255, 255));
            for (int i = 0; i < Legend.Length; i++)
            {
                int col = i % 2, row = i / 2;
                int x = Pad + col * colWidth;
                int y = top + 22 + row * 24;
                var swatch = new RectangleF(x + 0.5f, y + 2.5f, 12, 12);
                using (var b = new SolidBrush(Legend[i].Color)) Theme.FillRound(g, b, swatch, 3);
                Theme.DrawRound(g, border, swatch, 3);
                DrawText(g, Legend[i].Label, Theme.Body, Theme.TextSecondary, x + 20, y, colWidth - 20);
            }

            if (!showCellKey) return;
            int ky = top + 22 + 3 * 24 + 4;
            var sample = new RectangleF(Pad + 0.5f, ky + 0.5f, 28, 28);
            using (var floor = new SolidBrush(Theme.Floor)) Theme.FillRound(g, floor, sample, 3);
            TextRenderer.DrawText(g, "g", Theme.Tiny, new Point(Pad + 3, ky + 1), Theme.Ink, TextFormatFlags.NoPadding);
            var hSize = TextRenderer.MeasureText(g, "h", Theme.Tiny, Size.Empty, TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, "h", Theme.Tiny, new Point(Pad + 27 - hSize.Width, ky + 28 - hSize.Height), Theme.Ink, TextFormatFlags.NoPadding);
            DrawText(g, "g(n)  path cost from the start", Theme.Small, Theme.TextSecondary, Pad + 38, ky, w - 38);
            DrawText(g, "h(n)  distance to nearest goal", Theme.Small, Theme.TextSecondary, Pad + 38, ky + 15, w - 38);
        }
    }
}
