using System.Runtime.InteropServices;

namespace MazeGame.Controls
{
    internal static class WindowChrome
    {
        const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
        const int DWMWA_BORDER_COLOR = 34;
        const int DWMWA_CAPTION_COLOR = 35;
        const int DWMWA_TEXT_COLOR = 36;

        [DllImport("dwmapi.dll")]
        static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

        public static void Apply(IntPtr hwnd, Color caption, Color text, Color border)
        {
            try
            {
                int on = 1;
                DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE, ref on, sizeof(int));
                int captionRef = ToColorRef(caption);
                DwmSetWindowAttribute(hwnd, DWMWA_CAPTION_COLOR, ref captionRef, sizeof(int));
                int textRef = ToColorRef(text);
                DwmSetWindowAttribute(hwnd, DWMWA_TEXT_COLOR, ref textRef, sizeof(int));
                int borderRef = ToColorRef(border);
                DwmSetWindowAttribute(hwnd, DWMWA_BORDER_COLOR, ref borderRef, sizeof(int));
            }
            catch (DllNotFoundException)
            {
            }
        }

        static int ToColorRef(Color c) => c.R | (c.G << 8) | (c.B << 16);
    }
}
