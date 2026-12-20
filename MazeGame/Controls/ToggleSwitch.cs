using System.Drawing.Drawing2D;

namespace MazeGame.Controls
{
    public class ToggleSwitch : CheckBox
    {
        bool hover;

        public ToggleSwitch()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            AutoSize = false;
            Size = new Size(34, 20);
            Text = "";
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnCheckedChanged(EventArgs e) { Invalidate(); base.OnCheckedChanged(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

        protected override void OnPaintBackground(PaintEventArgs e) { }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent?.BackColor ?? Theme.Panel);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var track = new RectangleF(1, 1, Width - 2, Height - 2);
            float radius = track.Height / 2;
            Color fill = !Enabled ? Theme.Hover
                       : Checked ? (hover ? Theme.PrimaryHover : Theme.PrimaryFill)
                       : (hover ? Theme.RaisedHover : Theme.Raised);
            using (var b = new SolidBrush(fill)) Theme.FillRound(g, b, track, radius);
            if (!Checked || !Enabled)
            {
                using var p = new Pen(Theme.BorderStrong);
                Theme.DrawRound(g, p, track, radius);
            }
            if (Focused && ShowFocusCues)
            {
                using var p = new Pen(Theme.TextMuted);
                Theme.DrawRound(g, p, RectangleF.Inflate(track, 1, 1), radius + 1);
            }

            float d = track.Height - 6;
            float x = Checked ? track.Right - 3 - d : track.X + 3;
            Color knob = !Enabled ? Theme.TextDisabled : Checked ? Theme.PrimaryText : Theme.TextSecondary;
            using (var b = new SolidBrush(knob)) g.FillEllipse(b, x, track.Y + 3, d, d);
        }
    }
}
