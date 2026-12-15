using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shell;
using Shapes = System.Windows.Shapes;

namespace Wordspace
{
    internal sealed partial class MainWindow
    {
        private const double TitleBarHeight = 62;
        private const double WindowResizeEdge = 6;
        private bool acrylicActive;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        [StructLayout(LayoutKind.Sequential)]
        private struct WindowCompositionAttributeData
        {
            public int Attribute;
            public IntPtr Data;
            public int SizeOfData;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct AccentPolicy
        {
            public int AccentState;
            public int AccentFlags;
            public int GradientColor;
            public int AnimationId;
        }

        [DllImport("user32.dll")]
        private static extern int SetWindowCompositionAttribute(IntPtr hwnd, ref WindowCompositionAttributeData data);

        private void ConfigureWindowChrome()
        {
            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.CanResize;
            WindowChrome.SetWindowChrome(this, new WindowChrome
            {
                CaptionHeight = TitleBarHeight - WindowResizeEdge,
                ResizeBorderThickness = new Thickness(WindowResizeEdge),
                GlassFrameThickness = new Thickness(-1),
                CornerRadius = new CornerRadius(14),
                UseAeroCaptionButtons = false
            });
            SourceInitialized += (sender, args) => EnableGlassBackdrop();
        }

        private void EnableGlassBackdrop()
        {
            try
            {
                var hwnd = new WindowInteropHelper(this).Handle;
                if (hwnd == IntPtr.Zero) return;

                int dark = 1;
                DwmSetWindowAttribute(hwnd, 20, ref dark, sizeof(int));

                int corner = 2; // DWMWCP_ROUND
                DwmSetWindowAttribute(hwnd, 33, ref corner, sizeof(int));

                bool applied = false;
                int backdrop = 3; // DWMSBT_TRANSIENTWINDOW (Windows 11 Acrylic)
                if (DwmSetWindowAttribute(hwnd, 38, ref backdrop, sizeof(int)) == 0)
                {
                    applied = true;
                }
                else
                {
                    var accent = new AccentPolicy { AccentState = 3, AccentFlags = 2 }; // ACCENT_ENABLE_BLURBEHIND
                    int size = Marshal.SizeOf(accent);
                    IntPtr ptr = Marshal.AllocHGlobal(size);
                    try
                    {
                        Marshal.StructureToPtr(accent, ptr, false);
                        var data = new WindowCompositionAttributeData { Attribute = 19, Data = ptr, SizeOfData = size };
                        applied = SetWindowCompositionAttribute(hwnd, ref data) != 0;
                    }
                    finally { Marshal.FreeHGlobal(ptr); }
                }

                if (applied)
                {
                    var source = HwndSource.FromHwnd(hwnd);
                    if (source != null && source.CompositionTarget != null)
                        source.CompositionTarget.BackgroundColor = Colors.Transparent;
                    acrylicActive = true;
                    Background = Brushes.Transparent;
                    UpdateShellBackdrop(AppTheme.Find(progress.ActiveThemeId));
                }
            }
            catch (Exception) { acrylicActive = false; }
        }

        private static Brush TranslucentBrush(string hex, byte alpha)
        {
            var c = (Color)ColorConverter.ConvertFromString(hex);
            var brush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(alpha, c.R, c.G, c.B));
            brush.Freeze();
            return brush;
        }

        private void UpdateShellBackdrop(AppTheme palette)
        {
            if (shellRoot == null || palette == null) return;
            if (acrylicActive)
            {
                Background = Brushes.Transparent;
                shellRoot.Background = TranslucentBrush(palette.Background, 0xB4);
            }
            else
            {
                Background = Color(palette.Background);
                shellRoot.Background = Color(palette.Background);
            }
        }

        private static Grid GlassBackdrop(AppTheme palette)
        {
            var background = new Grid { IsHitTestVisible = false, ClipToBounds = true };
            background.Children.Add(AnimatedGlow(palette.Glow1, new Point(.08, .04), .62, .72, 26, 18, 13.5, 0));
            background.Children.Add(AnimatedGlow(palette.Glow2, new Point(.93, .12), .60, .68, -24, 22, 16.0, 2.2));
            background.Children.Add(AnimatedGlow(palette.Glow3, new Point(.18, .92), .54, .50, 20, -22, 18.0, 1.1));
            background.Children.Add(AnimatedGlow(palette.Glow4, new Point(.82, .88), .58, .54, -22, -16, 15.0, 3.4));
            return background;
        }

        private static Border AnimatedGlow(string shade, Point origin, double width, double height,
            double dx, double dy, double seconds, double beginSeconds)
        {
            var brush = new RadialGradientBrush
            {
                Center = origin, GradientOrigin = origin, RadiusX = width, RadiusY = height
            };
            brush.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString(shade), 0));
            brush.GradientStops.Add(new GradientStop(Colors.Transparent, 1));
            brush.Freeze();
            var orb = new Border { Background = brush, Opacity = 0.88 };
            if (SystemParameters.ClientAreaAnimation)
            {
                var move = new TranslateTransform();
                orb.RenderTransform = move;
                orb.Loaded += (s, e) =>
                {
                    var ease = new SineEase { EasingMode = EasingMode.EaseInOut };
                    var animX = new DoubleAnimation(0, dx, new Duration(TimeSpan.FromSeconds(seconds)))
                    {
                        AutoReverse = true, RepeatBehavior = RepeatBehavior.Forever,
                        BeginTime = TimeSpan.FromSeconds(beginSeconds), EasingFunction = ease
                    };
                    var animY = new DoubleAnimation(0, dy, new Duration(TimeSpan.FromSeconds(seconds * 1.18)))
                    {
                        AutoReverse = true, RepeatBehavior = RepeatBehavior.Forever,
                        BeginTime = TimeSpan.FromSeconds(beginSeconds), EasingFunction = ease
                    };
                    var pulse = new DoubleAnimation(0.76, 1.0, new Duration(TimeSpan.FromSeconds(seconds * 0.85)))
                    {
                        AutoReverse = true, RepeatBehavior = RepeatBehavior.Forever,
                        BeginTime = TimeSpan.FromSeconds(beginSeconds), EasingFunction = ease
                    };
                    move.BeginAnimation(TranslateTransform.XProperty, animX);
                    move.BeginAnimation(TranslateTransform.YProperty, animY);
                    orb.BeginAnimation(UIElement.OpacityProperty, pulse);
                };
            }
            return orb;
        }

        private Border WindowButtons()
        {
            var minimize = CaptionButton("Свернуть окно", "M 3,8 L 13,8", () => SystemCommands.MinimizeWindow(this));
            var maximize = CaptionButton("Развернуть окно", "M 3,3 L 13,3 13,13 3,13 Z", () =>
            {
                if (WindowState == WindowState.Maximized) SystemCommands.RestoreWindow(this);
                else SystemCommands.MaximizeWindow(this);
            });
            var close = CaptionButton("Закрыть окно", "M 4,4 L 12,12 M 12,4 L 4,12", () => SystemCommands.CloseWindow(this), true);
            Action updateMaximize = () =>
            {
                bool expanded = WindowState == WindowState.Maximized;
                string text = expanded ? "Восстановить размер окна" : "Развернуть окно";
                maximize.Content = CaptionGlyph(expanded ? "M 6,3 L 13,3 13,10 11,10 M 3,6 L 10,6 10,13 3,13 Z" :
                    "M 3,3 L 13,3 13,13 3,13 Z");
                maximize.ToolTip = text;
                AutomationProperties.SetName(maximize, text);
            };
            StateChanged += (sender, args) => updateMaximize();
            var strip = new Border
            {
                Background = Theme("GlassPill"), BorderBrush = Theme("Border"), BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(14), Padding = new Thickness(2), Child = Row(minimize, maximize, close)
            };
            return strip;
        }

        private static Button CaptionButton(string name, string icon, Action click, bool closes = false)
        {
            var button = Button(name, click, closes ? "CloseCaptionButton" : "CaptionButton");
            button.Content = CaptionGlyph(icon);
            button.ToolTip = name;
            WindowChrome.SetIsHitTestVisibleInChrome(button, true);
            return button;
        }

        private static Canvas CaptionGlyph(string icon)
        {
            var canvas = new Canvas { Width = 16, Height = 16, IsHitTestVisible = false };
            canvas.Children.Add(new Shapes.Path
            {
                Stroke = Theme("Ink"), Data = Geometry.Parse(icon), StrokeThickness = 1.25,
                StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round, StrokeLineJoin = PenLineJoin.Round
            });
            return canvas;
        }
    }
}
