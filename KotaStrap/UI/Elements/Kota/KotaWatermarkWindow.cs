using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace KotaStrap.UI.Elements.Kota
{
    /// <summary>
    /// The KotaStrap banner shown in a corner of the Roblox window (transparent background, clicks go straight through).
    /// Only visible while Roblox is the active window, so it never floats over other apps.
    /// It's a separate overlay window - nothing is drawn inside or injected into Roblox.
    /// </summary>
    public sealed class KotaWatermarkWindow : Window
    {
        private const string LOG_IDENT = "KotaWatermarkWindow";

        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_TRANSPARENT = 0x00000020;
        private const int WS_EX_TOOLWINDOW = 0x00000080;
        private const int WS_EX_LAYERED = 0x00080000;
        private const int WS_EX_NOACTIVATE = 0x08000000;
        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOACTIVATE = 0x0010;
        private static readonly IntPtr HWND_TOPMOST = new(-1);

        private const double BannerWidth = 190; // DIPs
        private const double EdgeMargin = 14;   // DIPs

        private readonly int _processId;
        private readonly WatermarkCorner _corner;
        private readonly DispatcherTimer _timer;

        private IntPtr _overlayHwnd;
        private IntPtr _robloxHwnd;

        public KotaWatermarkWindow(int processId, WatermarkCorner corner)
        {
            _processId = processId;
            _corner = corner;

            Title = "KotaStrap Watermark";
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

            var banner = new Image
            {
                Source = new BitmapImage(new Uri("pack://application:,,,/Resources/WordmarkDark.png")),
                Width = BannerWidth,
                Opacity = 0.85,
                Effect = new DropShadowEffect { BlurRadius = 8, ShadowDepth = 0, Opacity = 0.9, Color = Colors.Black }
            };
            RenderOptions.SetBitmapScalingMode(banner, BitmapScalingMode.HighQuality);
            Content = banner;

            SourceInitialized += (_, _) =>
            {
                _overlayHwnd = new WindowInteropHelper(this).Handle;
                int style = GetWindowLong(_overlayHwnd, GWL_EXSTYLE);
                SetWindowLong(_overlayHwnd, GWL_EXSTYLE, style | WS_EX_TRANSPARENT | WS_EX_TOOLWINDOW | WS_EX_LAYERED | WS_EX_NOACTIVATE);
            };

            _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
            _timer.Tick += (_, _) => UpdatePosition();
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

        private void UpdatePosition()
        {
            try
            {
                if (_robloxHwnd == IntPtr.Zero || !IsWindow(_robloxHwnd))
                {
                    using var process = Process.GetProcessById(_processId);
                    process.Refresh();
                    _robloxHwnd = process.MainWindowHandle;
                }

                bool show = _robloxHwnd != IntPtr.Zero
                    && !IsIconic(_robloxHwnd)
                    && GetForegroundWindow() == _robloxHwnd;

                if (!show)
                {
                    if (IsVisible)
                        Hide();
                    return;
                }

                if (!GetClientRect(_robloxHwnd, out RECT client))
                    return;

                var topLeft = new POINT { X = 0, Y = 0 };
                ClientToScreen(_robloxHwnd, ref topLeft);

                if (!IsVisible)
                    Show();

                var dpi = VisualTreeHelper.GetDpi(this);
                int width = (int)Math.Round(ActualWidth * dpi.DpiScaleX);
                int height = (int)Math.Round(ActualHeight * dpi.DpiScaleY);
                int margin = (int)Math.Round(EdgeMargin * dpi.DpiScaleX);

                int left = topLeft.X + margin;
                int top = topLeft.Y + margin;
                int right = topLeft.X + client.Right - width - margin;
                int bottom = topLeft.Y + client.Bottom - height - margin;

                (int x, int y) = _corner switch
                {
                    WatermarkCorner.TopLeft => (left, top),
                    WatermarkCorner.TopRight => (right, top),
                    WatermarkCorner.BottomLeft => (left, bottom),
                    _ => (right, bottom)
                };

                SetWindowPos(_overlayHwnd, HWND_TOPMOST, x, y, 0, 0, SWP_NOSIZE | SWP_NOACTIVATE);
            }
            catch (ArgumentException)
            {
                // roblox has closed
                _timer.Stop();
                Hide();
            }
            catch (Exception ex)
            {
                App.Logger.WriteException(LOG_IDENT, ex);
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
