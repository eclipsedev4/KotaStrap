using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace KotaStrap.UI.Elements.Kota
{
    /// <summary>
    /// The KotaStrap opening animation, shown when KotaStrap's menu or settings open.
    /// </summary>
    public partial class KotaSplashWindow : Window
    {
        private static readonly TimeSpan HoldAfterAnimation = TimeSpan.FromSeconds(0.9);

        private bool _closing;

        public KotaSplashWindow()
        {
            InitializeComponent();

            Loaded += (_, _) =>
            {
                BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromSeconds(0.35)));
                Logo.Play();
            };

            Logo.Completed += (_, _) =>
            {
                var timer = new DispatcherTimer { Interval = HoldAfterAnimation };
                timer.Tick += (_, _) =>
                {
                    timer.Stop();
                    FadeOutAndClose();
                };
                timer.Start();
            };
        }

        /// <summary>
        /// Shows the intro (blocking for ~4.5s) unless it's turned off or KotaStrap is running quietly.
        /// </summary>
        public static void ShowIfEnabled()
        {
            if (!App.Settings.Prop.KotaShowSplash || App.LaunchSettings.QuietFlag.Active)
                return;

            try
            {
                new KotaSplashWindow().ShowDialog();
            }
            catch (Exception ex)
            {
                // an intro should never stop the app from opening
                App.Logger.WriteException("KotaSplashWindow::ShowIfEnabled", ex);
            }
        }

        private void FadeOutAndClose()
        {
            if (_closing)
                return;

            _closing = true;

            var fade = new DoubleAnimation(Opacity, 0, TimeSpan.FromSeconds(0.45));
            fade.Completed += (_, _) => Close();
            BeginAnimation(OpacityProperty, fade);
        }

        private void Window_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Logo.ShowFinished();
            FadeOutAndClose();
        }
    }
}
