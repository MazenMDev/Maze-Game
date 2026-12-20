using System.ComponentModel;
using System.Drawing.Drawing2D;
using Timer = System.Windows.Forms.Timer;

namespace MazeGame.Controls
{
    public class SizeStepper : Control
    {
        int value = 15;
        int minimum = 5;
        int maximum = 30;
        int hoverPart;
        int pressedPart;
        readonly Timer repeat = new();

        public event EventHandler? ValueChanged;

        public SizeStepper()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.Selectable, true);
            TabStop = true;
            Font = Theme.BodyStrong;
            Size = new Size(120, 30);
            AccessibleRole = AccessibleRole.SpinButton;
            AccessibleName = "Grid size";
            repeat.Tick += (_, _) =>
            {
                repeat.Interval = 70;
                Step(pressedPart);
            };
        }

        [DefaultValue(15)]
        public int Value
        {
            get => value;
            set
            {
                int v = Math.Clamp(value, minimum, maximum);
                if (v == this.value) return;
                this.value = v;
                Invalidate();
                AccessibilityNotifyClients(AccessibleEvents.ValueChange, -1);
                ValueChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        [DefaultValue(5)]
        public int Minimum { get => minimum; set { minimum = value; Value = this.value; Invalidate(); } }

        [DefaultValue(30)]
        public int Maximum { get => maximum; set { maximum = value; Value = this.value; Invalidate(); } }

        Rectangle MinusRect => new(0, 0, Height, Height);
        Rectangle PlusRect => new(Width - Height, 0, Height, Height);

        int PartAt(Point p) => MinusRect.Contains(p) ? -1 : PlusRect.Contains(p) ? 1 : 0;

        void Step(int part)
        {
            if (part != 0) Value += part;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int part = PartAt(e.Location);
            if (part != hoverPart) { hoverPart = part; Invalidate(); }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hoverPart = 0;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (!Enabled || e.Button != MouseButtons.Left) return;
            Focus();
            pressedPart = PartAt(e.Location);
            if (pressedPart == 0) return;
            Step(pressedPart);
            repeat.Interval = 400;
            repeat.Start();
            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            repeat.Stop();
            pressedPart = 0;
            Invalidate();
            base.OnMouseUp(e);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            if (Enabled) Step(Math.Sign(e.Delta));
            base.OnMouseWheel(e);
        }

        protected override bool IsInputKey(Keys keyData) =>
            keyData is Keys.Up or Keys.Down or Keys.Left or Keys.Right || base.IsInputKey(keyData);

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode is Keys.Up or Keys.Right) { Step(1); e.Handled = true; }
            else if (e.KeyCode is Keys.Down or Keys.Left) { Step(-1); e.Handled = true; }
            base.OnKeyDown(e);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            repeat.Stop();
            pressedPart = 0;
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

            var outer = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            using (var b = new SolidBrush(Theme.Window)) Theme.FillRound(g, b, outer, 6);
            using (var p = new Pen(Focused && ShowFocusCues ? Theme.TextMuted : Theme.Border)) Theme.DrawRound(g, p, outer, 6);

            DrawPart(g, MinusRect, -1, value > minimum);
            DrawPart(g, PlusRect, 1, value < maximum);

            var textRect = new Rectangle(Height, 0, Width - 2 * Height, Height);
            TextRenderer.DrawText(g, $"{value} × {value}", Font, textRect,
                Enabled ? Theme.Text : Theme.TextDisabled,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }

        void DrawPart(Graphics g, Rectangle r, int part, bool canStep)
        {
            bool active = Enabled && canStep;
            if (active && (hoverPart == part || pressedPart == part))
            {
                var inner = RectangleF.Inflate(r, -3, -3);
                using var b = new SolidBrush(pressedPart == part ? Theme.RaisedHover : Theme.Raised);
                Theme.FillRound(g, b, inner, 4);
            }

            Color ink = !active ? Theme.TextDisabled : hoverPart == part ? Theme.Text : Theme.TextSecondary;
            using var pen = new Pen(ink, 1.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            float cx = r.X + r.Width / 2f;
            float cy = r.Y + r.Height / 2f;
            g.DrawLine(pen, cx - 4.5f, cy, cx + 4.5f, cy);
            if (part == 1) g.DrawLine(pen, cx, cy - 4.5f, cx, cy + 4.5f);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) repeat.Dispose();
            base.Dispose(disposing);
        }
    }
}
