using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shell;
using Shapes = System.Windows.Shapes;

namespace Wordspace
{
    internal sealed partial class MainWindow
    {
        private const double TitleBarHeight = 62;
        private const double WindowResizeEdge = 6;
        private bool micaActive;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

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

                // Windows 11 Mica (DWMSBT_MAINWINDOW = 2): hardware-cached translucency with zero per-frame lag
                int backdrop = 2;
                if (DwmSetWindowAttribute(hwnd, 38, ref backdrop, sizeof(int)) == 0)
                {
                    var source = HwndSource.FromHwnd(hwnd);
                    if (source != null && source.CompositionTarget != null)
                        source.CompositionTarget.BackgroundColor = Colors.Transparent;
                    micaActive = true;
                    Background = Brushes.Transparent;
                    UpdateShellBackdrop(AppTheme.Find(progress.ActiveThemeId));
                }
            }
            catch (Exception) { micaActive = false; }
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
            if (micaActive)
            {
                Background = Brushes.Transparent;
                shellRoot.Background = TranslucentBrush(palette.Background, 0xDF);
            }
            else
            {
                Background = Color(palette.Background);
                shellRoot.Background = Color(palette.Background);
            }
        }

        private static Grid GlassBackdrop(AppTheme palette)
        {
            var background = new Grid { IsHitTestVisible = false, CacheMode = new BitmapCache() };
            background.Children.Add(Glow(palette.Glow1, new Point(.08, .04), .56, .66));
            background.Children.Add(Glow(palette.Glow2, new Point(.93, .12), .54, .62));
            background.Children.Add(Glow(palette.Glow3, new Point(.18, .92), .48, .44));
            background.Children.Add(Glow(palette.Glow4, new Point(.82, .88), .52, .48));
            return background;
        }

        private static Border Glow(string shade, Point origin, double width, double height)
        {
            var brush = new RadialGradientBrush
            {
                Center = origin, GradientOrigin = origin, RadiusX = width, RadiusY = height
            };
            brush.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString(shade), 0));
            brush.GradientStops.Add(new GradientStop(Colors.Transparent, 1));
            brush.Freeze();
            return new Border { Background = brush };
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
