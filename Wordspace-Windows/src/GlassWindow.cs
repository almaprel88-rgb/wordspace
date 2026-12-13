using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shell;
using Shapes = System.Windows.Shapes;

namespace Wordspace
{
    internal sealed partial class MainWindow
    {
        private const double TitleBarHeight = 62;
        private const double WindowResizeEdge = 6;

        private void ConfigureWindowChrome()
        {
            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.CanResize;
            WindowChrome.SetWindowChrome(this, new WindowChrome
            {
                CaptionHeight = TitleBarHeight - WindowResizeEdge,
                ResizeBorderThickness = new Thickness(WindowResizeEdge),
                GlassFrameThickness = new Thickness(0),
                CornerRadius = new CornerRadius(12),
                UseAeroCaptionButtons = false
            });
        }

        private static Grid GlassBackdrop(AppTheme palette)
        {
            var background = new Grid { IsHitTestVisible = false };
            background.Children.Add(Glow(palette.Glow1, new Point(.07, .02), .58, .68));
            background.Children.Add(Glow(palette.Glow2, new Point(.94, .11), .56, .64));
            background.Children.Add(Glow(palette.Glow3, new Point(.18, .92), .48, .44));
            background.Children.Add(Glow(palette.Glow4, new Point(.82, .88), .52, .46));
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
                CornerRadius = new CornerRadius(13), Padding = new Thickness(1), Child = Row(minimize, maximize, close)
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
                Stroke = Theme("Ink"), Data = Geometry.Parse(icon), StrokeThickness = 1.2,
                StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round, StrokeLineJoin = PenLineJoin.Round
            });
            return canvas;
        }
    }
}
