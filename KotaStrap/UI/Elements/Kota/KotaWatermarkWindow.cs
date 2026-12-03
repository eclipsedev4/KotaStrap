using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;

namespace KotaStrap.UI.Elements.Kota
{
    /// <summary>
    /// The KotaStrap banner shown in a corner of the Roblox window (transparent background, clicks go straight through).
    /// </summary>
    public sealed class KotaWatermarkWindow : KotaOverlayWindow
    {
        // Watermark@2x.png is 392px wide, shown at half size so it stays sharp on high-DPI screens
        private const double BannerWidth = 196; // DIPs

        public KotaWatermarkWindow(int processId, WatermarkCorner corner)
            : base(processId, corner, TimeSpan.FromMilliseconds(250))
        {
            Title = "KotaStrap Watermark";

            var banner = new Image
            {
                // pre-shrunk from the full-size logo with a thin dark outline baked in,
                // so it reads on bright and dark backgrounds without a box behind it
                Source = new BitmapImage(new Uri("pack://application:,,,/Resources/Kota/Watermark@2x.png")),
                Width = BannerWidth,
                SnapsToDevicePixels = true,
                UseLayoutRounding = true
            };
            RenderOptions.SetBitmapScalingMode(banner, BitmapScalingMode.HighQuality);
            Content = banner;
        }
    }
}
