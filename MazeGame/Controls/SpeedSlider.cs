using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace MazeGame.Controls
{
    public class SpeedSlider : Control
    {
        public const double SlowestMs = 500;
        public const double FastestMs = 4;
        const int ThumbRadius = 7;

        double position = PositionFor(100);
        bool hover;
        bool dragging;

        public event EventHandler? ValueChanged;

        public SpeedSlider()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.Selectable, true);
            TabStop = true;
            Size = new Size(216, 24);
            AccessibleRole = AccessibleRole.Slider;
            AccessibleName = "Playback speed";
        }

        static double PositionFor(double ms) => Math.Log(ms / SlowestMs) / Math.Log(FastestMs / SlowestMs);

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double MsPerStep
        {
            get => SlowestMs * Math.Pow(FastestMs / SlowestMs, position);
            set => Position = PositionFor(Math.Clamp(value, FastestMs, SlowestMs));
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double Position
        {
            get => position;
            set
            {
                double v = Math.Clamp(value, 0, 1);
                if (Math.Abs(v - position) < 1e-9) return;
                position = v;
                Invalidate();
                AccessibilityNotifyClients(AccessibleEvents.ValueChange, -1);
                ValueChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        float TrackLeft => ThumbRadius + 1;
        float TrackRight => Width - ThumbRadius - 1;

        void SetFromX(int x) => Position = (x - TrackLeft) / (TrackRight - TrackLeft);

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (!Enabled || e.Button != MouseButtons.Left) return;
            Focus();
            dragging = true;
            Capture = true;
            SetFromX(e.X);
            Invalidate();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (dragging) SetFromX(e.X);
            if (!hover) { hover = true; Invalidate(); }
            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            dragging = false;
            Capture = false;
            Invalidate();
            base.OnMouseUp(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hover = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseCaptureChanged(EventArgs e)
        {
            dragging = false;
            Invalidate();
            base.OnMouseCaptureChanged(e);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            if (Enabled) Position += Math.Sign(e.Delta) * 0.04;
            base.OnMouseWheel(e);
        }

        protected override bool IsInputKey(Keys keyData) =>
            keyData is Keys.Left or Keys.Right or Keys.Up or Keys.Down or Keys.Home or Keys.End || base.IsInputKey(keyData);

        protected override void OnKeyDown(KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Right or Keys.Up: Position += 0.02; e.Handled = true; break;
                case Keys.Left or Keys.Down: Position -= 0.02; e.Handled = true; break;
                case Keys.PageUp: Position += 0.1; e.Handled = true; break;
                case Keys.PageDown: Position -= 0.1; e.Handled = true; break;
                case Keys.Home: Position = 0; e.Handled = true; break;
                case Keys.End: Position = 1; e.Handled = true; break;
            }
            base.OnKeyDown(e);
        }

        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

        protected override void OnPaintBackground(PaintEventArgs e) { }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent?.BackColor ?? Theme.Panel);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float cy = Height / 2f;
            float thumbX = TrackLeft + (float)position * (TrackRight - TrackLeft);

            using (var b = new SolidBrush(Theme.Raised))
                Theme.FillRound(g, b, new RectangleF(TrackLeft, cy - 2, TrackRight - TrackLeft, 4), 2);
            using (var b = new SolidBrush(Enabled ? Theme.TextSecondary : Theme.TextDisabled))
                Theme.FillRound(g, b, new RectangleF(TrackLeft, cy - 2, Math.Max(4, thumbX - TrackLeft), 4), 2);

            float r = ThumbRadius + (hover || dragging ? 1 : 0);
            if (Focused && ShowFocusCues)
            {
                using var ring = new Pen(Theme.TextMuted, 1f);
                g.DrawEllipse(ring, thumbX - r - 3, cy - r - 3, (r + 3) * 2, (r + 3) * 2);
            }
            using (var b = new SolidBrush(Enabled ? Theme.Text : Theme.TextMuted))
                g.FillEllipse(b, thumbX - r, cy - r, r * 2, r * 2);
        }
    }
}
