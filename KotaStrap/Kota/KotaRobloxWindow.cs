using System.Runtime.InteropServices;

namespace KotaStrap.Kota
{
    /// <summary>
    /// Finds Roblox's game window by listing the open windows and matching the process ID.
    /// This never opens the Roblox process itself (Roblox's anti-cheat refuses that), it only looks at windows.
    /// </summary>
    public static class KotaRobloxWindow
    {
        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        public static IntPtr Find(int processId)
        {
            IntPtr best = IntPtr.Zero;
            long bestArea = 0;

            EnumWindows((hWnd, _) =>
            {
                GetWindowThreadProcessId(hWnd, out uint pid);

                if (pid != processId || !IsWindowVisible(hWnd) || GetWindow(hWnd, GW_OWNER) != IntPtr.Zero)
                    return true;

                // pick the biggest visible top-level window: that's the game window
                if (GetWindowRect(hWnd, out RECT rect))
                {
                    long area = (long)(rect.Right - rect.Left) * (rect.Bottom - rect.Top);

                    if (area > bestArea)
                    {
                        bestArea = area;
                        best = hWnd;
                    }
                }

                return true;
            }, IntPtr.Zero);

            return best;
        }

        public static bool IsAlive(IntPtr hWnd) => hWnd != IntPtr.Zero && IsWindow(hWnd);

        private const uint GW_OWNER = 4;

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT { public int Left, Top, Right, Bottom; }

        [DllImport("user32.dll")] private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);
        [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);
        [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern bool IsWindow(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);
        [DllImport("user32.dll")] private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);
    }
}
