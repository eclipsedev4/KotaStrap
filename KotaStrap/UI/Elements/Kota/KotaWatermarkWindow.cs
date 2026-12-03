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
        private const double BannerWidth = 190; // DIPs

        public KotaWatermarkWindow(int processId, WatermarkCorner corner)
            : base(processId, corner, TimeSpan.FromMilliseconds(250))
        {
            Title = "KotaStrap Watermark";

            var banner = new Image
            {
                Source = new BitmapImage(new Uri("pack://application:,,,/Resources/WordmarkDark.png")),
                Width = BannerWidth,
                Opacity = 0.85,
                Effect = new DropShadowEffect { BlurRadius = 8, ShadowDepth = 0, Opacity = 0.9, Color = Colors.Black }
            };
            RenderOptions.SetBitmapScalingMode(banner, BitmapScalingMode.HighQuality);
            Content = banner;
        }
    }
}
