using System;
using System.Runtime.InteropServices;
using System.Drawing;
using System.Windows.Forms;

namespace keymou
{
    public class MouseController
    {
        [DllImport("user32.dll", SetLastError = true)]
        private static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, IntPtr dwExtraInfo);

        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(out Point lpPoint);

        [DllImport("user32.dll")]
        private static extern bool SetCursorPos(int x, int y);

        private const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
        private const uint MOUSEEVENTF_LEFTUP = 0x0004;
        private const uint MOUSEEVENTF_RIGHTDOWN = 0x0008;
        private const uint MOUSEEVENTF_RIGHTUP = 0x0010;
        private const uint MOUSEEVENTF_MIDDLEDOWN = 0x0020;
        private const uint MOUSEEVENTF_MIDDLEUP = 0x0040;
        private const uint MOUSEEVENTF_WHEEL = 0x0800;

        public int CursorSpeed { get; set; } = 10;
        public int MinSpeed { get; set; } = 1;
        public int MaxSpeed { get; set; } = 100;

        public void MoveMouse(int deltaX, int deltaY)
        {
            GetCursorPos(out Point currentPos);
            int newX = currentPos.X + (deltaX * CursorSpeed);
            int newY = currentPos.Y + (deltaY * CursorSpeed);

            // Clamp to screen bounds
            int screenWidth = Screen.PrimaryScreen.Bounds.Width;
            int screenHeight = Screen.PrimaryScreen.Bounds.Height;

            newX = Math.Max(0, Math.Min(newX, screenWidth - 1));
            newY = Math.Max(0, Math.Min(newY, screenHeight - 1));

            SetCursorPos(newX, newY);
        }

        public void LeftClick()
        {
            mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, IntPtr.Zero);
            System.Threading.Thread.Sleep(50);
            mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, IntPtr.Zero);
        }

        public void RightClick()
        {
            mouse_event(MOUSEEVENTF_RIGHTDOWN, 0, 0, 0, IntPtr.Zero);
            System.Threading.Thread.Sleep(50);
            mouse_event(MOUSEEVENTF_RIGHTUP, 0, 0, 0, IntPtr.Zero);
        }

        public void MiddleClick()
        {
            mouse_event(MOUSEEVENTF_MIDDLEDOWN, 0, 0, 0, IntPtr.Zero);
            System.Threading.Thread.Sleep(50);
            mouse_event(MOUSEEVENTF_MIDDLEUP, 0, 0, 0, IntPtr.Zero);
        }

        public void Scroll(int scrollAmount)
        {
            mouse_event(MOUSEEVENTF_WHEEL, 0, 0, (uint)(scrollAmount * 120), IntPtr.Zero);
        }

        public void LeftMouseDown()
        {
            mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, IntPtr.Zero);
        }

        public void LeftMouseUp()
        {
            mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, IntPtr.Zero);
        }

        public void DoubleClick()
        {
            LeftClick();
            System.Threading.Thread.Sleep(50);
            LeftClick();
        }

        public Point GetCursorPosition()
        {
            GetCursorPos(out Point pos);
            return pos;
        }
    }
}
