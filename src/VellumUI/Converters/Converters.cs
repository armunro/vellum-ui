using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace VellumUI.Converters
{
    public class BoolToVisibilityConverter : IValueConverter
    {
        public bool Invert { get; set; }
        public bool CollapseWhenFalse { get; set; } = true;

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            bool val = value is true;
            if (Invert) val = !val;

            if (val) return Visibility.Visible;
            return CollapseWhenFalse ? Visibility.Collapsed : Visibility.Hidden;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Visibility v)
            {
                bool val = v == Visibility.Visible;
                return Invert ? !val : val;
            }
            return false;
        }
    }

    public class NullToVisibilityConverter : IValueConverter
    {
        public bool Invert { get; set; }

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            bool isNull = value == null || (value is string s && string.IsNullOrEmpty(s));
            if (Invert) isNull = !isNull;
            return isNull ? Visibility.Collapsed : Visibility.Visible;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }

    public class DoubleToGridLengthConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is double d)
            {
                return new GridLength(d);
            }
            return new GridLength(1, GridUnitType.Star);
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is GridLength gl) return gl.Value;
            return 0.0;
        }
    }

    public class ColorToBrushConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Color color)
            {
                var brush = new SolidColorBrush(color);
                brush.Freeze();
                return brush;
            }
            return Brushes.Transparent;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is SolidColorBrush brush)
            {
                return brush.Color;
            }
            return Colors.Transparent;
        }
    }

    public class ColorToHexConverter : IValueConverter
    {
        public bool IncludeAlpha { get; set; } = true;

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Color c)
            {
                if (IncludeAlpha && c.A < 255)
                    return $"#{c.A:X2}{c.R:X2}{c.G:X2}{c.B:X2}";
                return $"#{c.R:X2}{c.G:X2}{c.B:X2}";
            }
            return "#000000";
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string s && !string.IsNullOrWhiteSpace(s))
            {
                try
                {
                    s = s.Trim();
                    if (!s.StartsWith("#")) s = "#" + s;
                    var parsed = ColorConverter.ConvertFromString(s);
                    if (parsed is Color color) return color;
                }
                catch { }
            }
            return Colors.Black;
        }
    }
    public class LogLevelToBrushConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Controls.VellumLogLevel level)
            {
                var app = Application.Current;
                if (app != null)
                {
                    string key = level switch
                    {
                        Controls.VellumLogLevel.Trace => "Vellum.Brush.Foreground.Muted",
                        Controls.VellumLogLevel.Debug => "Vellum.Brush.Foreground.Emerald",
                        Controls.VellumLogLevel.Info => "Vellum.Brush.Foreground.VibrantCyan",
                        Controls.VellumLogLevel.Warning => "Vellum.Brush.Foreground.Amber",
                        Controls.VellumLogLevel.Error => "Vellum.Brush.Foreground.Rose",
                        Controls.VellumLogLevel.Fatal => "Vellum.Brush.Foreground.Purple",
                        _ => "Vellum.Brush.Foreground.Primary"
                    };
                    if (app.TryFindResource(key) is Brush brush) return brush;
                }

                return level switch
                {
                    Controls.VellumLogLevel.Trace => new SolidColorBrush(Color.FromRgb(100, 116, 139)),
                    Controls.VellumLogLevel.Debug => new SolidColorBrush(Color.FromRgb(74, 222, 128)),
                    Controls.VellumLogLevel.Info => new SolidColorBrush(Color.FromRgb(56, 189, 248)),
                    Controls.VellumLogLevel.Warning => new SolidColorBrush(Color.FromRgb(253, 224, 71)),
                    Controls.VellumLogLevel.Error => new SolidColorBrush(Color.FromRgb(251, 113, 133)),
                    Controls.VellumLogLevel.Fatal => new SolidColorBrush(Color.FromRgb(192, 132, 252)),
                    _ => Brushes.White
                };
            }
            return Brushes.White;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
