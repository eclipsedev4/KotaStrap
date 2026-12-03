using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace KotaStrap.UI.Elements.Kota
{
    /// <summary>
    /// KotaStrap opening animation: logo -> text comes out -> line draws underneath.
    /// Deliberately slow (about 4 seconds) so it reads as an intro, not a flicker.
    /// </summary>
    public partial class KotaAnimatedLogo : UserControl
    {
        // seconds
        private const double IconStart = 0.2, IconLength = 1.3;
        private const double TextStart = 1.4, TextLength = 1.4;
        private const double LineStart = 2.7, LineLength = 1.2;

        public static readonly TimeSpan TotalLength = TimeSpan.FromSeconds(LineStart + LineLength);

        public event EventHandler? Completed;

        public bool HasCompleted { get; private set; }

        public KotaAnimatedLogo()
        {
            InitializeComponent();
        }

        public void Play()
        {
            HasCompleted = false;

            var easeOut = new CubicEase { EasingMode = EasingMode.EaseOut };
            var easeInOut = new CubicEase { EasingMode = EasingMode.EaseInOut };
            var settle = new BackEase { EasingMode = EasingMode.EaseOut, Amplitude = 0.35 };

            // 1. logo mark
            IconLayer.BeginAnimation(OpacityProperty, Animate(0, 1, IconStart, IconLength * 0.7, easeOut));
            IconScale.BeginAnimation(ScaleTransform.ScaleXProperty, Animate(0.6, 1, IconStart, IconLength, settle));
            IconScale.BeginAnimation(ScaleTransform.ScaleYProperty, Animate(0.6, 1, IconStart, IconLength, settle));
            IconSpin.BeginAnimation(RotateTransform.AngleProperty, Animate(-35, 0, IconStart, IconLength, settle));

            // 2. text slides out from behind the mark
            TextLayer.BeginAnimation(OpacityProperty, Animate(0, 1, TextStart, TextLength * 0.6, easeOut));
            TextSlide.BeginAnimation(TranslateTransform.XProperty, Animate(-520, 0, TextStart, TextLength, easeOut));

            // 3. underline draws left to right
            var line = Animate(0, 1, LineStart, LineLength, easeInOut);
            line.Completed += (_, _) =>
            {
                HasCompleted = true;
                Completed?.Invoke(this, EventArgs.Empty);
            };
            LineGrow.BeginAnimation(ScaleTransform.ScaleXProperty, line);
        }

        /// <summary>
        /// Jump straight to the finished logo (used when skipping).
        /// </summary>
        public void ShowFinished()
        {
            IconLayer.BeginAnimation(OpacityProperty, null);
            IconScale.BeginAnimation(ScaleTransform.ScaleXProperty, null);
            IconScale.BeginAnimation(ScaleTransform.ScaleYProperty, null);
            IconSpin.BeginAnimation(RotateTransform.AngleProperty, null);
            TextLayer.BeginAnimation(OpacityProperty, null);
            TextSlide.BeginAnimation(TranslateTransform.XProperty, null);
            LineGrow.BeginAnimation(ScaleTransform.ScaleXProperty, null);

            IconLayer.Opacity = 1;
            IconScale.ScaleX = IconScale.ScaleY = 1;
            IconSpin.Angle = 0;
            TextLayer.Opacity = 1;
            TextSlide.X = 0;
            LineGrow.ScaleX = 1;

            HasCompleted = true;
        }

        private static DoubleAnimation Animate(double from, double to, double start, double length, IEasingFunction ease) => new()
        {
            From = from,
            To = to,
            BeginTime = TimeSpan.FromSeconds(start),
            Duration = TimeSpan.FromSeconds(length),
            EasingFunction = ease,
            FillBehavior = FillBehavior.HoldEnd
        };
    }
}
