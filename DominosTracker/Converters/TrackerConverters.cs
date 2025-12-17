using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace DominosTracker.Converters;

/// <summary>
/// Converts boolean IsCompleted/IsActive to appropriate background brush.
/// </summary>
public class StepStateToBrushConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length < 4) return Brushes.Transparent;

        bool isCompleted = values[0] is bool c && c;
        bool isActive = values[1] is bool a && a;
        Brush completedBrush = values[2] as Brush ?? Brushes.LightBlue;
        Brush activeBrush = values[3] as Brush ?? Brushes.Red;
        Brush pendingBrush = values.Length > 4 ? values[4] as Brush ?? Brushes.DarkSlateBlue : Brushes.DarkSlateBlue;

        if (isActive) return activeBrush;
        if (isCompleted) return completedBrush;
        return pendingBrush;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Converts boolean to text color (white for active/completed, dimmed for pending).
/// </summary>
public class StepStateToForegroundConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length < 2) return Brushes.White;

        bool isCompleted = values[0] is bool c && c;
        bool isActive = values[1] is bool a && a;

        if (isActive || isCompleted)
            return Brushes.White;

        return new SolidColorBrush(Color.FromArgb(180, 255, 255, 255));
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Converts step index to appropriate corner radius for pill shape.
/// </summary>
public class IndexToCornerRadiusConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length < 3) return new CornerRadius(0);

        int index = values[0] is int i ? i : 0;
        int totalCount = values[1] is int t ? t : 1;
        double cornerRadius = values[2] is double r ? r : 25;

        bool isFirst = index == 0;
        bool isLast = index == totalCount - 1;

        return new CornerRadius(
            isFirst ? cornerRadius : 0,  // Top-left
            isLast ? cornerRadius : 0,   // Top-right
            isLast ? cornerRadius : 0,   // Bottom-right
            isFirst ? cornerRadius : 0   // Bottom-left
        );
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Converts boolean IsActive to FontWeight.
/// </summary>
public class BoolToFontWeightConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value is bool b && b ? FontWeights.Bold : FontWeights.Normal;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Returns Visibility.Visible if value is true, otherwise Collapsed.
/// </summary>
public class BoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value is bool b && b ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
