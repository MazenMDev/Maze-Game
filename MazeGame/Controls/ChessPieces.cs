using System.Drawing.Drawing2D;

namespace MazeGame.Controls
{
    public enum ChessPiece { Pawn, Queen, Rook }

    public static class ChessPieces
    {
        static readonly Dictionary<ChessPiece, GraphicsPath> Paths = new();

        static GraphicsPath PathFor(ChessPiece piece)
        {
            if (!Paths.TryGetValue(piece, out var path))
            {
                path = Build(piece);
                Paths[piece] = path;
            }
            return path;
        }

        static GraphicsPath Build(ChessPiece piece)
        {
            var p = new GraphicsPath(FillMode.Winding);
            switch (piece)
            {
                case ChessPiece.Pawn:
                    p.AddEllipse(37.5f, 12.5f, 25, 25);
                    p.AddPolygon(Pts(35, 40, 65, 40, 65, 47, 35, 47));
                    p.AddPolygon(Pts(41, 46, 59, 46, 62, 60, 70, 77, 30, 77, 38, 60));
                    AddRounded(p, 23, 76, 54, 14, 3);
                    break;

                case ChessPiece.Queen:
                    foreach (var (x, y) in new[] { (21f, 29f), (35.5f, 21f), (50f, 17f), (64.5f, 21f), (79f, 29f) })
                        p.AddEllipse(x - 5.5f, y - 5.5f, 11, 11);
                    p.AddPolygon(Pts(31, 63, 21, 30, 33, 47, 35.5f, 22, 44, 45, 50, 18,
                                     56, 45, 64.5f, 22, 67, 47, 79, 30, 69, 63));
                    p.AddPolygon(Pts(30, 61, 70, 61, 70, 68, 30, 68));
                    p.AddPolygon(Pts(33, 67, 67, 67, 73, 81, 27, 81));
                    AddRounded(p, 22, 80, 56, 12, 3);
                    break;

                case ChessPiece.Rook:
                    p.AddPolygon(Pts(25, 12, 37, 12, 37, 22, 44, 22, 44, 12, 56, 12, 56, 22, 63, 22, 63, 12,
                                     75, 12, 75, 32, 67, 37, 67, 71, 76, 77, 76, 90, 24, 90, 24, 77,
                                     33, 71, 33, 37, 25, 32));
                    break;
            }
            return p;
        }

        static PointF[] Pts(params float[] xy)
        {
            var pts = new PointF[xy.Length / 2];
            for (int i = 0; i < pts.Length; i++) pts[i] = new PointF(xy[2 * i], xy[2 * i + 1]);
            return pts;
        }

        static void AddRounded(GraphicsPath p, float x, float y, float w, float h, float r)
        {
            using var rounded = Theme.RoundRect(new RectangleF(x, y, w, h), r);
            p.AddPath(rounded, false);
        }

        public static void Draw(Graphics g, ChessPiece piece, RectangleF cell, float scale, Color fill,
                                Color? outline = null, bool shadow = false)
        {
            float size = Math.Min(cell.Width, cell.Height) * scale;
            if (size < 4) return;
            float k = size / 100f;
            var state = g.Save();
            g.TranslateTransform(cell.X + (cell.Width - size) / 2, cell.Y + (cell.Height - size) / 2);
            g.ScaleTransform(k, k);

            if (shadow)
            {
                using var shade = new SolidBrush(Color.FromArgb(Math.Min(60, (int)(fill.A * 0.24)), 0, 0, 0));
                g.FillEllipse(shade, 16, 85, 68, 13);
            }

            var path = PathFor(piece);
            using (var brush = new SolidBrush(fill)) g.FillPath(brush, path);
            if (outline is Color o)
            {
                float px = Math.Max(1.1f, size * 0.04f);
                using var pen = new Pen(o, px / k) { LineJoin = LineJoin.Round };
                g.DrawPath(pen, path);
            }
            g.Restore(state);
        }
    }
}
