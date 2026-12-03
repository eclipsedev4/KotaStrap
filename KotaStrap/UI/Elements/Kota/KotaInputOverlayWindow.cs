using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;

namespace KotaStrap.UI.Elements.Kota
{
    /// <summary>
    /// Keystrokes + mouse overlay: a small keyboard outline that lights up the keys you press, and a mouse outline
    /// that lights up the button you click with your clicks-per-second on each button.
    /// Display only - it just reads which keys are down while Roblox is the active window, and never sends input.
    /// </summary>
    public sealed class KotaInputOverlayWindow : KotaOverlayWindow
    {
        private const int VK_LBUTTON = 0x01, VK_RBUTTON = 0x02, VK_SHIFT = 0x10, VK_SPACE = 0x20;

        private static readonly Brush Outline = new SolidColorBrush(Color.FromArgb(0xE0, 0xFF, 0xFF, 0xFF));
        private static readonly Brush IdleFill = new SolidColorBrush(Color.FromArgb(0x70, 0x00, 0x00, 0x00));
        private static readonly Brush PressedFill = new SolidColorBrush(Color.FromArgb(0xF0, 0xFF, 0xFF, 0xFF));
        private static readonly Brush IdleText = Brushes.White;
        private static readonly Brush PressedText = Brushes.Black;

        private readonly List<(int Vk, Border Cap, TextBlock Label)> _keys = new();

        private readonly Border _leftButton, _rightButton;
        private readonly TextBlock _leftText, _rightText;

        private readonly Queue<DateTime> _leftClicks = new(), _rightClicks = new();
        private bool _leftWasDown, _rightWasDown;

        public KotaInputOverlayWindow(int processId, WatermarkCorner corner)
            : base(processId, corner, TimeSpan.FromMilliseconds(10))
        {
            Title = "KotaStrap Keystrokes";

            // keyboard
            var keyboard = new StackPanel { VerticalAlignment = VerticalAlignment.Bottom };
            keyboard.Children.Add(Row(Key('Q'), Key('W'), Key('E'), Key('R')));
            keyboard.Children.Add(Row(Key('A'), Key('S'), Key('D'), Key('F')));
            keyboard.Children.Add(Row(Key(VK_SHIFT, "Shift", 70), Key(VK_SPACE, "Space", 70)));

            // mouse
            (_leftButton, _leftText) = MouseButton(new CornerRadius(34, 0, 0, 0), new Thickness(0, 0, 0.75, 1.5));
            (_rightButton, _rightText) = MouseButton(new CornerRadius(0, 34, 0, 0), new Thickness(0.75, 0, 0, 1.5));

            var buttons = new Grid();
            buttons.ColumnDefinitions.Add(new ColumnDefinition());
            buttons.ColumnDefinitions.Add(new ColumnDefinition());
            Grid.SetColumn(_rightButton, 1);
            buttons.Children.Add(_leftButton);
            buttons.Children.Add(_rightButton);

            var mouseBody = new Grid();
            mouseBody.RowDefinitions.Add(new RowDefinition { Height = new GridLength(50) });
            mouseBody.RowDefinitions.Add(new RowDefinition());
            mouseBody.Children.Add(buttons);

            var mouse = new Border
            {
                Width = 68,
                Height = 104,
                CornerRadius = new CornerRadius(34),
                BorderBrush = Outline,
                BorderThickness = new Thickness(1.5),
                Background = IdleFill,
                Child = mouseBody,
                Margin = new Thickness(10, 0, 0, 0),
                VerticalAlignment = VerticalAlignment.Bottom,
                ClipToBounds = true
            };

            var root = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Effect = new DropShadowEffect { BlurRadius = 6, ShadowDepth = 0, Opacity = 0.8, Color = Colors.Black }
            };
            root.Children.Add(keyboard);
            root.Children.Add(mouse);

            Content = root;
        }

        private UIElement Row(params UIElement[] keys)
        {
            var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 4) };
            foreach (var key in keys)
                row.Children.Add(key);
            return row;
        }

        private UIElement Key(char letter) => Key(letter, letter.ToString(), 32);

        private UIElement Key(int vk, string text, double width)
        {
            var label = new TextBlock
            {
                Text = text,
                Foreground = IdleText,
                FontSize = 12,
                FontWeight = FontWeights.SemiBold,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            var cap = new Border
            {
                Width = width,
                Height = 32,
                Margin = new Thickness(0, 0, 4, 0),
                CornerRadius = new CornerRadius(6),
                BorderBrush = Outline,
                BorderThickness = new Thickness(1.5),
                Background = IdleFill,
                Child = label
            };

            _keys.Add((vk, cap, label));
            return cap;
        }

        private static (Border, TextBlock) MouseButton(CornerRadius corners, Thickness divider)
        {
            var text = new TextBlock
            {
                Text = "0",
                Foreground = IdleText,
                FontSize = 13,
                FontWeight = FontWeights.SemiBold,
                TextAlignment = TextAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 8, 0, 0)
            };

            var button = new Border
            {
                CornerRadius = corners,
                BorderBrush = Outline,
                BorderThickness = divider,
                Background = Brushes.Transparent,
                Child = text
            };

            return (button, text);
        }

        protected override void OnTick()
        {
            // only look at the keyboard/mouse while Roblox is the focused window
            if (!RobloxActive)
                return;

            foreach (var (vk, cap, label) in _keys)
            {
                bool down = IsDown(vk);
                cap.Background = down ? PressedFill : IdleFill;
                label.Foreground = down ? PressedText : IdleText;
            }

            var now = DateTime.UtcNow;
            UpdateButton(VK_LBUTTON, ref _leftWasDown, _leftClicks, _leftButton, _leftText, now);
            UpdateButton(VK_RBUTTON, ref _rightWasDown, _rightClicks, _rightButton, _rightText, now);
        }

        private static void UpdateButton(int vk, ref bool wasDown, Queue<DateTime> clicks, Border button, TextBlock text, DateTime now)
        {
            bool down = IsDown(vk);

            if (down && !wasDown)
                clicks.Enqueue(now);

            wasDown = down;

            // clicks per second = clicks in the last second
            while (clicks.Count > 0 && (now - clicks.Peek()).TotalSeconds > 1)
                clicks.Dequeue();

            button.Background = down ? PressedFill : Brushes.Transparent;
            text.Foreground = down ? PressedText : IdleText;
            text.Text = clicks.Count.ToString();
        }

        private static bool IsDown(int vk) => (GetAsyncKeyState(vk) & 0x8000) != 0;

        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);
    }
}
