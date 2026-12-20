using System.Drawing;
using System.Drawing.Drawing2D;

namespace MazeGame
{
    internal static class Theme
    {
        public static class Required
        {
            public static readonly Color Start = Color.FromArgb(0x1E, 0x6F, 0xD9);
            public static readonly Color Goal = Color.FromArgb(0xF2, 0xB7, 0x05);
            public static readonly Color Obstacle = Color.FromArgb(0x2B, 0x2B, 0x2B);
            public static readonly Color Explored = Color.FromArgb(0xF2, 0x8B, 0x82);
            public static readonly Color Frontier = Color.FromArgb(0xFF, 0xD2, 0x7A);
            public static readonly Color Path = Color.FromArgb(0x4C, 0xAF, 0x50);
        }

        public static readonly Color Window = Hex(0x151514);
        public static readonly Color Panel = Hex(0x1A1A18);
        public static readonly Color Hover = Hex(0x21201D);
        public static readonly Color Raised = Hex(0x262522);
        public static readonly Color RaisedHover = Hex(0x2E2D29);
        public static readonly Color Border = Hex(0x2C2B27);
        public static readonly Color BorderStrong = Hex(0x3D3B36);
        public static readonly Color Text = Hex(0xECEBE6);
        public static readonly Color TextSecondary = Hex(0xA29E95);
        public static readonly Color TextMuted = Hex(0x76726A);
        public static readonly Color TextDisabled = Hex(0x4F4C46);

        public static readonly Color PrimaryFill = Hex(0xECEBE6);
        public static readonly Color PrimaryHover = Hex(0xFFFFFF);
        public static readonly Color PrimaryPressed = Hex(0xD3D0C8);
        public static readonly Color PrimaryText = Hex(0x1A1A18);

        public static readonly Color BoardFrame = Hex(0xD3CFC6);
        public static readonly Color Floor = Hex(0xEEEBE5);
        public static readonly Color Ink = Hex(0x1A1A18);

        public static readonly Font Body = new("Segoe UI", 9f);
        public static readonly Font BodyStrong = new("Segoe UI Semibold", 9f);
        public static readonly Font Section = new("Segoe UI Semibold", 8.25f);
        public static readonly Font Small = new("Segoe UI", 8.25f);
        public static readonly Font Title = new("Segoe UI Semibold", 15f);
        public static readonly Font Metric = new("Segoe UI Semibold", 12f);
        public static readonly Font Tiny = new("Segoe UI", 6.75f);

        static Color Hex(int rgb) => Color.FromArgb((rgb >> 16) & 0xFF, (rgb >> 8) & 0xFF, rgb & 0xFF);

        public static Color WithAlpha(Color c, int alpha) => Color.FromArgb(Math.Clamp(alpha, 0, 255), c.R, c.G, c.B);

        public static Color Lerp(Color a, Color b, double t)
        {
            if (t <= 0) return a;
            if (t >= 1) return b;
            return Color.FromArgb(
                (int)Math.Round(a.A + (b.A - a.A) * t),
                (int)Math.Round(a.R + (b.R - a.R) * t),
                (int)Math.Round(a.G + (b.G - a.G) * t),
                (int)Math.Round(a.B + (b.B - a.B) * t));
        }

        public static double EaseOut(double t)
        {
            t = Math.Clamp(t, 0, 1);
            double u = 1 - t;
            return 1 - u * u * u;
        }

        public static GraphicsPath RoundRect(RectangleF r, float radius)
        {
            var path = new GraphicsPath();
            float d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
            if (d <= 0.5f)
            {
                path.AddRectangle(r);
                return path;
            }
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void FillRound(Graphics g, Brush brush, RectangleF r, float radius)
        {
            if (radius <= 0.5f)
            {
                g.FillRectangle(brush, r);
                return;
            }
            using var path = RoundRect(r, radius);
            g.FillPath(brush, path);
        }

        public static void DrawRound(Graphics g, Pen pen, RectangleF r, float radius)
        {
            using var path = RoundRect(r, radius);
            g.DrawPath(pen, path);
        }
    }
}
