using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace MazeGame.Controls
{
    public enum GraphiteButtonStyle { Secondary, Primary, Ghost, Choice }
    public enum SwatchShape { None, Square, Circle, Ring, Dashed }

    public class GraphiteButton : Button
    {
        bool hover;
        bool pressed;
        bool isChecked;
        GraphiteButtonStyle style = GraphiteButtonStyle.Secondary;
        SwatchShape swatch = SwatchShape.None;
        Color swatchColor = Color.Empty;
        string hint = "";

        public GraphiteButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            UseVisualStyleBackColor = false;
            Font = Theme.Body;
        }

        [DefaultValue(GraphiteButtonStyle.Secondary)]
        public GraphiteButtonStyle Style
        {
            get => style;
            set { style = value; Invalidate(); }
        }

        [DefaultValue(false)]
        public bool Checked
        {
            get => isChecked;
            set
            {
                if (isChecked == value) return;
                isChecked = value;
                AccessibilityNotifyClients(AccessibleEvents.StateChange, -1);
                Invalidate();
            }
        }

        [DefaultValue(SwatchShape.None)]
        public SwatchShape Swatch
        {
            get => swatch;
            set { swatch = value; Invalidate(); }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color SwatchColor
        {
            get => swatchColor;
            set { swatchColor = value; Invalidate(); }
        }

        [DefaultValue("")]
        public string Hint
        {
            get => hint;
            set { hint = value ?? ""; Invalidate(); }
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; pressed = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) { pressed = true; Invalidate(); }
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            pressed = false;
            Invalidate();
            base.OnMouseUp(e);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            if (!Enabled) { hover = false; pressed = false; }
            Invalidate();
            base.OnEnabledChanged(e);
        }

        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

        protected override void OnPaintBackground(PaintEventArgs e) { }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent?.BackColor ?? Theme.Panel);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var (fill, border, text) = Colors();
            var rect = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            const float radius = 6f;

            if (fill.A > 0)
            {
                using var b = new SolidBrush(fill);
                Theme.FillRound(g, b, rect, radius);
            }
            if (border.A > 0)
            {
                using var p = new Pen(border);
                Theme.DrawRound(g, p, rect, radius);
            }

            bool focusCue = Focused && ShowFocusCues;
            if (focusCue)
            {
                using var p = new Pen(Theme.TextMuted);
                Theme.DrawRound(g, p, new RectangleF(1.5f, 1.5f, Width - 3f, Height - 3f), radius - 1);
            }

            int x = 10;
            if (swatch != SwatchShape.None)
            {
                DrawSwatch(g, new RectangleF(x, (Height - 10) / 2f, 10, 10));
                x += 17;
            }

            var hintWidth = 0;
            if (hint.Length > 0)
            {
                hintWidth = TextRenderer.MeasureText(hint, Theme.Small).Width;
                var hintRect = new Rectangle(Width - hintWidth - 8, 0, hintWidth, Height);
                TextRenderer.DrawText(g, hint, Theme.Small, hintRect,
                    Enabled ? Theme.TextMuted : Theme.TextDisabled,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Right | TextFormatFlags.NoPadding);
            }

            bool alignLeft = swatch != SwatchShape.None || TextAlign == ContentAlignment.MiddleLeft;
            var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis |
                        TextFormatFlags.NoPrefix | (alignLeft ? TextFormatFlags.Left | TextFormatFlags.NoPadding : TextFormatFlags.HorizontalCenter);
            var textRect = alignLeft
                ? new Rectangle(x, 0, Width - x - (hintWidth > 0 ? hintWidth + 14 : 8), Height)
                : new Rectangle(6, 0, Width - 12, Height);
            if (pressed && style == GraphiteButtonStyle.Primary) textRect.Offset(0, 1);
            TextRenderer.DrawText(g, Text, Font, textRect, text, flags);
        }

        (Color fill, Color border, Color text) Colors()
        {
            if (!Enabled)
            {
                return style switch
                {
                    GraphiteButtonStyle.Primary => (Theme.Raised, Color.Empty, Theme.TextDisabled),
                    GraphiteButtonStyle.Secondary => (Theme.Hover, Theme.Border, Theme.TextDisabled),
                    GraphiteButtonStyle.Choice when isChecked => (Theme.Hover, Theme.Border, Theme.TextMuted),
                    _ => (Color.Empty, Color.Empty, Theme.TextDisabled),
                };
            }

            return style switch
            {
                GraphiteButtonStyle.Primary => (pressed ? Theme.PrimaryPressed : hover ? Theme.PrimaryHover : Theme.PrimaryFill,
                                                Color.Empty, Theme.PrimaryText),
                GraphiteButtonStyle.Secondary => (pressed ? Theme.Raised : hover ? Theme.RaisedHover : Theme.Raised,
                                                  Theme.Border, Theme.Text),
                GraphiteButtonStyle.Ghost => (pressed ? Theme.Raised : hover ? Theme.Hover : Color.Empty,
                                              Color.Empty, hover ? Theme.Text : Theme.TextSecondary),
                _ => isChecked
                    ? (Theme.Raised, Theme.BorderStrong, Theme.Text)
                    : (pressed ? Theme.Raised : hover ? Theme.Hover : Color.Empty,
                       Color.Empty, hover ? Theme.Text : Theme.TextSecondary),
            };
        }

        void DrawSwatch(Graphics g, RectangleF r)
        {
            Color c = Enabled ? swatchColor : Theme.Lerp(swatchColor, Theme.Panel, 0.55);
            switch (swatch)
            {
                case SwatchShape.Square:
                    using (var b = new SolidBrush(c)) Theme.FillRound(g, b, r, 2.5f);
                    using (var p = new Pen(Color.FromArgb(60, 255, 255, 255))) Theme.DrawRound(g, p, r, 2.5f);
                    break;
                case SwatchShape.Circle:
                    using (var b = new SolidBrush(c)) g.FillEllipse(b, r);
                    break;
                case SwatchShape.Ring:
                    using (var p = new Pen(c, 2f)) g.DrawEllipse(p, RectangleF.Inflate(r, -1, -1));
                    break;
                case SwatchShape.Dashed:
                    using (var p = new Pen(Enabled ? Theme.TextMuted : Theme.TextDisabled) { DashStyle = DashStyle.Dash })
                        Theme.DrawRound(g, p, r, 2f);
                    break;
            }
        }
    }
}
