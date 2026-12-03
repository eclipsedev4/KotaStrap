using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Shell;

using KotaStrap.UI.Elements.Bootstrapper.Base;

using ProgressBarStyle = System.Windows.Forms.ProgressBarStyle;

namespace KotaStrap.UI.Elements.Bootstrapper
{
    /// <summary>
    /// KotaStrap's launch window: the animated KotaStrap logo plays while Roblox updates / starts.
    /// </summary>
    public partial class KotaDialog : Window, IBootstrapperDialog
    {
        public KotaStrap.Bootstrapper? Bootstrapper { get; set; }

        private bool _isClosing;

        private string _message = "";
        private ProgressBarStyle _progressStyle = ProgressBarStyle.Marquee;
        private int _progressValue;
        private int _progressMaximum = 100;
        private bool _cancelEnabled;
        private double _marqueeTrackWidth = -1;

        public KotaDialog()
        {
            InitializeComponent();

            Title = App.Settings.Prop.BootstrapperTitle;
            TaskbarItemInfo = new TaskbarItemInfo();
            CancelButton.Visibility = Visibility.Collapsed;

            Loaded += (_, _) =>
            {
                Logo.Play();
                UpdateProgressVisuals();
            };

            SizeChanged += (_, _) => UpdateProgressVisuals();
        }

        // the bootstrapper sets these from a background thread, so everything goes through the dispatcher
        private void OnUi(Action action)
        {
            if (Dispatcher.CheckAccess())
                action();
            else
                Dispatcher.BeginInvoke(action);
        }

        #region IBootstrapperDialog
        public string Message
        {
            get => _message;
            set
            {
                _message = value;
                OnUi(() => StatusText.Text = value);
            }
        }

        public ProgressBarStyle ProgressStyle
        {
            get => _progressStyle;
            set
            {
                _progressStyle = value;
                OnUi(UpdateProgressVisuals);
            }
        }

        public int ProgressValue
        {
            get => _progressValue;
            set
            {
                _progressValue = value;
                OnUi(UpdateProgressVisuals);
            }
        }

        public int ProgressMaximum
        {
            get => _progressMaximum;
            set
            {
                _progressMaximum = value;
                OnUi(UpdateProgressVisuals);
            }
        }

        public TaskbarItemProgressState TaskbarProgressState
        {
            get => Dispatcher.Invoke(() => TaskbarItemInfo.ProgressState);
            set => OnUi(() => TaskbarItemInfo.ProgressState = value);
        }

        public double TaskbarProgressValue
        {
            get => Dispatcher.Invoke(() => TaskbarItemInfo.ProgressValue);
            set => OnUi(() => TaskbarItemInfo.ProgressValue = value);
        }

        public bool CancelEnabled
        {
            get => _cancelEnabled;
            set
            {
                _cancelEnabled = value;
                OnUi(() => CancelButton.Visibility = value ? Visibility.Visible : Visibility.Collapsed);
            }
        }

        public void ShowBootstrapper() => ShowDialog();

        public void CloseBootstrapper()
        {
            _isClosing = true;
            Dispatcher.BeginInvoke(Close);
        }

        public void ShowSuccess(string message, Action? callback) => BaseFunctions.ShowSuccess(message, callback);
        #endregion

        private void UpdateProgressVisuals()
        {
            double trackWidth = ProgressFill.Parent is FrameworkElement track ? track.ActualWidth : 0;

            if (_progressStyle == ProgressBarStyle.Marquee)
            {
                ProgressFill.Width = 0;
                MarqueeHost.Visibility = Visibility.Visible;

                if (trackWidth > 0 && trackWidth != _marqueeTrackWidth)
                {
                    _marqueeTrackWidth = trackWidth;
                    var sweep = new DoubleAnimation(-MarqueeBlock.Width, trackWidth, TimeSpan.FromSeconds(1.4))
                    {
                        RepeatBehavior = RepeatBehavior.Forever,
                        EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
                    };
                    MarqueeSlide.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty, sweep);
                }
            }
            else
            {
                MarqueeSlide.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty, null);
                _marqueeTrackWidth = -1;
                MarqueeHost.Visibility = Visibility.Collapsed;

                double fraction = _progressMaximum > 0 ? Math.Clamp((double)_progressValue / _progressMaximum, 0, 1) : 0;
                ProgressFill.Width = trackWidth * fraction;
            }
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                DragMove();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e) => Close();

        private void Window_Closing(object? sender, CancelEventArgs e)
        {
            if (!_isClosing)
                Bootstrapper?.Cancel();
        }
    }
}
