using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace AspectRatioFixes
{
    // Finds the size of the monitor the game window is on (Windows only), so multi-monitor setups use the right
    // display instead of Unity's primary display.
    internal static class WindowsMonitor
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct RECT { public int Left, Top, Right, Bottom; }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        private struct MONITORINFO
        {
            public int cbSize;
            public RECT rcMonitor;
            public RECT rcWork;
            public uint dwFlags;
        }

        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll")] private static extern bool EnumWindows(EnumWindowsProc cb, IntPtr lParam);
        [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);
        [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr hWnd);
        [DllImport("user32.dll", CharSet = CharSet.Auto)] private static extern int GetClassName(IntPtr hWnd, System.Text.StringBuilder sb, int max);
        [DllImport("user32.dll")] private static extern IntPtr MonitorFromWindow(IntPtr hWnd, uint flags);
        [DllImport("user32.dll", CharSet = CharSet.Auto)] private static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO info);

        private const uint MONITOR_DEFAULTTONEAREST = 2;

        internal static bool TryGetGameMonitorSize(out int width, out int height)
        {
            width = height = 0;
            if (Application.platform != RuntimePlatform.WindowsPlayer) return false;
            try
            {
                IntPtr hwnd = FindGameWindow();
                if (hwnd == IntPtr.Zero) return false;
                IntPtr monitor = MonitorFromWindow(hwnd, MONITOR_DEFAULTTONEAREST);
                if (monitor == IntPtr.Zero) return false;
                MONITORINFO info = new MONITORINFO { cbSize = Marshal.SizeOf(typeof(MONITORINFO)) };
                if (!GetMonitorInfo(monitor, ref info)) return false;
                width = info.rcMonitor.Right - info.rcMonitor.Left;
                height = info.rcMonitor.Bottom - info.rcMonitor.Top;
                return width > 0 && height > 0;
            }
            catch (Exception e)
            {
                AspectRatioFixes.Instance.LogWarn("Could not read the game window's monitor: " + e.Message);
                return false;
            }
        }

        private static IntPtr FindGameWindow()
        {
            uint myPid = (uint)System.Diagnostics.Process.GetCurrentProcess().Id;
            IntPtr found = IntPtr.Zero;
            EnumWindows((hWnd, _) =>
            {
                GetWindowThreadProcessId(hWnd, out uint pid);
                if (pid != myPid || !IsWindowVisible(hWnd)) return true;
                var sb = new System.Text.StringBuilder(64);
                GetClassName(hWnd, sb, sb.Capacity);
                if (sb.ToString() != "UnityWndClass") return true;
                found = hWnd;
                return false;
            }, IntPtr.Zero);
            return found;
        }
    }
}
