using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;

namespace KotaStrap.UI.Elements.Kota
{
    /// <summary>
    /// Base for KotaStrap's in-game overlays (watermark, keystrokes): a transparent, click-through window
    /// pinned to a corner of the Roblox window. Only visible while Roblox is the active window.
    /// It's a separate window on top - nothing is drawn inside or injected into Roblox.
    /// </summary>
    public abstract class KotaOverlayWindow : Window
    {
        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_TRANSPARENT = 0x00000020;
        private const int WS_EX_TOOLWINDOW = 0x00000080;
        private const int WS_EX_LAYERED = 0x00080000;
        private const int WS_EX_NOACTIVATE = 0x08000000;
        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOACTIVATE = 0x0010;
        private static readonly IntPtr HWND_TOPMOST = new(-1);

        private const double EdgeMargin = 14; // DIPs

        // Roblox's own top bar (menu, chat, etc.) - top corners sit below it so its buttons stay clear
        private const double RobloxTopBarHeight = 58; // DIPs

        private int _processId;

        /// <summary>The Roblox process to follow. The watcher changes it if Roblox hands the game to another process.</summary>
        public int ProcessId
        {
            get => _processId;
            set
            {
                _processId = value;
                _robloxHwnd = IntPtr.Zero;
            }
        }
        private readonly WatermarkCorner _corner;
        private readonly DispatcherTimer _timer;

        private IntPtr _overlayHwnd;
        private IntPtr _robloxHwnd;

        protected bool RobloxActive { get; private set; }

        protected KotaOverlayWindow(int processId, WatermarkCorner corner, TimeSpan tickInterval)
        {
            _processId = processId;
            _corner = corner;

            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            ResizeMode = ResizeMode.NoResize;
            SizeToContent = SizeToContent.WidthAndHeight;
            ShowInTaskbar = false;
            ShowActivated = false;
            Topmost = true;
            Focusable = false;
            IsHitTestVisible = false;
            WindowStartupLocation = WindowStartupLocation.Manual;
            Left = -10000;
            Top = -10000;

            SourceInitialized += (_, _) =>
            {
                _overlayHwnd = new WindowInteropHelper(this).Handle;
                int style = GetWindowLong(_overlayHwnd, GWL_EXSTYLE);
                SetWindowLong(_overlayHwnd, GWL_EXSTYLE, style | WS_EX_TRANSPARENT | WS_EX_TOOLWINDOW | WS_EX_LAYERED | WS_EX_NOACTIVATE);
            };

            _timer = new DispatcherTimer(DispatcherPriority.Render) { Interval = tickInterval };
            _timer.Tick += (_, _) => Tick();
        }

        public void Start()
        {
            Show();
            Hide();
            _timer.Start();
        }

        public void Stop()
        {
            _timer.Stop();
            Close();
        }

        /// <summary>Called every tick while Roblox is open (RobloxActive says if it's the focused window).</summary>
        protected virtual void OnTick() { }

        private void Tick()
        {
            try
            {
                // find the window without opening the Roblox process (its anti-cheat blocks that)
                if (!KotaStrap.Kota.KotaRobloxWindow.IsAlive(_robloxHwnd))
                    _robloxHwnd = KotaStrap.Kota.KotaRobloxWindow.Find(_processId);

                RobloxActive = _robloxHwnd != IntPtr.Zero
                    && !IsIconic(_robloxHwnd)
                    && GetForegroundWindow() == _robloxHwnd;

                OnTick();

                if (!RobloxActive)
                {
                    if (IsVisible)
                        Hide();
                    return;
                }

                if (!GetClientRect(_robloxHwnd, out RECT client))
                    return;

                var origin = new POINT { X = 0, Y = 0 };
                ClientToScreen(_robloxHwnd, ref origin);

                if (!IsVisible)
                    Show();

                var dpi = VisualTreeHelper.GetDpi(this);
                int width = (int)Math.Round(ActualWidth * dpi.DpiScaleX);
                int height = (int)Math.Round(ActualHeight * dpi.DpiScaleY);
                int margin = (int)Math.Round(EdgeMargin * dpi.DpiScaleX);

                int left = origin.X + margin;
                int top = origin.Y + margin + (int)Math.Round(RobloxTopBarHeight * dpi.DpiScaleY);
                int right = origin.X + client.Right - width - margin;
                int bottom = origin.Y + client.Bottom - height - margin;

                (int x, int y) = _corner switch
                {
                    WatermarkCorner.TopLeft => (left, top),
                    WatermarkCorner.TopRight => (right, top),
                    WatermarkCorner.BottomLeft => (left, bottom),
                    _ => (right, bottom)
                };

                SetWindowPos(_overlayHwnd, HWND_TOPMOST, x, y, 0, 0, SWP_NOSIZE | SWP_NOACTIVATE);
            }
            catch (Exception ex)
            {
                App.Logger.WriteException(GetType().Name, ex);
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT { public int Left, Top, Right, Bottom; }

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT { public int X, Y; }

        [DllImport("user32.dll")] private static extern bool IsWindow(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern bool IsIconic(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] private static extern bool GetClientRect(IntPtr hWnd, out RECT lpRect);
        [DllImport("user32.dll")] private static extern bool ClientToScreen(IntPtr hWnd, ref POINT lpPoint);
        [DllImport("user32.dll")] private static extern int GetWindowLong(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll")] private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);
        [DllImport("user32.dll")] private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);
    }
}
