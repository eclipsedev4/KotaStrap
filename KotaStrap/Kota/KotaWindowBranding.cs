using System.Runtime.InteropServices;

namespace KotaStrap.Kota
{
    /// <summary>
    /// When Roblox was launched through KotaStrap, renames its window to "Roblox with KotaStrap"
    /// and gives it the KotaStrap icon (title bar + taskbar).
    /// Only touches the window (title + icon) - nothing inside the game.
    /// Runs from the watcher, which only exists for Roblox sessions KotaStrap started,
    /// and which stays alive for the whole session (the icon belongs to this process).
    /// </summary>
    public sealed class KotaWindowBranding : IDisposable
    {
        public const string WindowTitle = "Roblox with KotaStrap";

        private const string LOG_IDENT_CLASS = "KotaWindowBranding";

        private const uint WM_SETICON = 0x0080;
        private const uint WM_GETICON = 0x007F;
        private const int ICON_SMALL = 0;
        private const int ICON_BIG = 1;
        private const uint SMTO_ABORTIFHUNG = 0x0002;

        private readonly int _processId;
        private readonly System.Drawing.Icon _bigIcon;
        private readonly System.Drawing.Icon _smallIcon;

        public KotaWindowBranding(int processId)
        {
            _processId = processId;

            var icon = Properties.Resources.IconKotaStrap;
            _bigIcon = new System.Drawing.Icon(icon, 32, 32);
            _smallIcon = new System.Drawing.Icon(icon, 16, 16);
        }

        /// <summary>
        /// Keeps the branding applied until Roblox closes (Roblox can recreate its window, e.g. on fullscreen).
        /// </summary>
        public async Task Run(CancellationToken token)
        {
            const string LOG_IDENT = $"{LOG_IDENT_CLASS}::Run";

            bool loggedSuccess = false;

            while (!token.IsCancellationRequested)
            {
                try
                {
                    using var process = Process.GetProcessById(_processId);

                    if (process.HasExited)
                        return;

                    process.Refresh();
                    IntPtr hwnd = process.MainWindowHandle;

                    if (hwnd != IntPtr.Zero && Apply(hwnd) && !loggedSuccess)
                    {
                        App.Logger.WriteLine(LOG_IDENT, "Branded the Roblox window");
                        loggedSuccess = true;
                    }
                }
                catch (ArgumentException)
                {
                    // process is gone
                    return;
                }
                catch (Exception ex)
                {
                    App.Logger.WriteException(LOG_IDENT, ex);
                }

                try
                {
                    await Task.Delay(1000, token);
                }
                catch (TaskCanceledException)
                {
                    return;
                }
            }
        }

        private bool Apply(IntPtr hwnd)
        {
            if (!IsWindow(hwnd))
                return false;

            var current = new StringBuilder(256);
            GetWindowText(hwnd, current, current.Capacity);

            if (current.ToString() != WindowTitle)
                SetWindowText(hwnd, WindowTitle);

            SendMessageTimeout(hwnd, WM_GETICON, (IntPtr)ICON_BIG, IntPtr.Zero, SMTO_ABORTIFHUNG, 500, out IntPtr currentBig);

            if (currentBig != _bigIcon.Handle)
            {
                SendMessageTimeout(hwnd, WM_SETICON, (IntPtr)ICON_BIG, _bigIcon.Handle, SMTO_ABORTIFHUNG, 500, out _);
                SendMessageTimeout(hwnd, WM_SETICON, (IntPtr)ICON_SMALL, _smallIcon.Handle, SMTO_ABORTIFHUNG, 500, out _);
            }

            return true;
        }

        public void Dispose()
        {
            _bigIcon.Dispose();
            _smallIcon.Dispose();
        }

        [DllImport("user32.dll")]
        private static extern bool IsWindow(IntPtr hWnd);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern bool SetWindowText(IntPtr hWnd, string lpString);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessageTimeout(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam,
            uint fuFlags, uint uTimeout, out IntPtr lpdwResult);
    }
}
