using System.Drawing;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace PL;
/// <summary>
/// Makes the add button visible and the update button collapsed
/// </summary>
public class ConvertAddToVisible : IValueConverter
{
   
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return (string)value == "Add" ? Visibility.Collapsed : Visibility.Visible;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Makes the add button collapsed and the update button visible
/// </summary>
public class ConvertUpdateToUnEnabled : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return (string)value == "Update" ? false : true;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// make the small window that pops up when the user tries to log in visible or collapsed
/// </summary>
public class ConvertLoginAndAboutUsToVisible : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return (bool)value == false ? Visibility.Collapsed : Visibility.Visible;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}


/// <summary>
/// gives the options for the filter combobox according to the selected filter
/// </summary>
public class ConvertFilterToOptionsList : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        switch ((BO.CallInListProp)value)
        {
            case BO.CallInListProp.CallType:
                return Application.Current.Resources["CallTypeCollectionKey"];
            case BO.CallInListProp.CallStatus:
                return Application.Current.Resources["CallStatusCollectionKey"] ;
            default:
                return new List<string> { "None" };
        }
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// if the filter is none the combobox is not enabled
/// </summary>
public class ConvertFilterToEnable : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return (BO.CallInListProp)value == BO.CallInListProp.None ? false : true;

    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// put the garbage icon if the call can be deleted
/// </summary>
public class ConvertDeleteToVisible : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return ((BO.CallStatus)value != BO.CallStatus.Open) && ((BO.CallStatus)value != BO.CallStatus.OpenAtRisk) ? Visibility.Hidden : Visibility.Visible;

    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// put the cancel icon if the call can be canceled
/// </summary>
public class ConvertCancelToVisible : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return ((BO.CallStatus)value != BO.CallStatus.InHandling) && ((BO.CallStatus)value != BO.CallStatus.InHandlingAtRisk) ? Visibility.Hidden : Visibility.Visible;

    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// control the eye icon if the user wants to see the password
/// </summary>
public class ConvertEyeWithLine : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return (bool)value ? TextDecorations.Underline : TextDecorations.Strikethrough;

    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// make the eye icon black or gray according to the user's choice
/// </summary>
public class ConvertEyeColor : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        //return (bool)value ? new SolidColorBrush(Colors.Black) : new SolidColorBrush(Colors.Gray);
        return (bool)value ? Brushes.Black : Brushes.Gray;

    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// show the password when the user wants to see it - hide the password box and the text box with the password will be visible
/// </summary>
public class ShowPassword : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return (bool)value ? Visibility.Visible : Visibility.Hidden;

    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// put the password box up above the text box
/// </summary>
public class HidePasswordDots : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return (bool)value ? Visibility.Hidden : Visibility.Visible ;

    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// convert the call status progress bar value
/// </summary>
public class ConvertProgressBarValue : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        switch ((BO.CallStatus)value)
        {
            case BO.CallStatus.Open:
                return 0;
            case BO.CallStatus.InHandling:
                return 30;
            case BO.CallStatus.Closed:
                return 120;
            case BO.CallStatus.Expired:
                return 120;
            case BO.CallStatus.OpenAtRisk:
                return 90;
            case BO.CallStatus.InHandlingAtRisk:
                return 60;
            default:
                return 0;
        }

    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// convert the call status progress bar color
/// </summary>
public class ConvertProgressBarColor : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        switch ((BO.CallStatus)value)
        {
            case BO.CallStatus.Open:
                return Brushes.White;
            case BO.CallStatus.InHandling:
                return Brushes.Yellow;
            case BO.CallStatus.Closed:
                return Brushes.Green;
            case BO.CallStatus.Expired:
                return Brushes.Red;
            case BO.CallStatus.OpenAtRisk:
                return Brushes.OrangeRed;
            case BO.CallStatus.InHandlingAtRisk:
                return Brushes.Orange;
            default:
                return Brushes.White;
        }

    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// convert the call type to an icon
/// </summary>
public class ConvertTypeToIcon : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        switch ((BO.CallType)value)
            {
            case BO.CallType.Cleaning:
                return new BitmapImage(new Uri("pack://application:,,,/Images/cleaning.png", UriKind.Absolute));
            case BO.CallType.Cooking:
                return new BitmapImage(new Uri("pack://application:,,,/Images/cooking.png", UriKind.Absolute));
            case BO.CallType.Transportation:
                return new BitmapImage(new Uri("pack://application:,,,/Images/vehicles.png", UriKind.Absolute));
            case BO.CallType.Babysitting:
                return new BitmapImage(new Uri("pack://application:,,,/Images/milk.png", UriKind.Absolute));
            case BO.CallType.Ironing:
                return new BitmapImage(new Uri("pack://application:,,,/Images/iron.png", UriKind.Absolute));
            case BO.CallType.GroceryShopping:
                return new BitmapImage(new Uri("pack://application:,,,/Images/shopping-bag.png", UriKind.Absolute));
            case BO.CallType.Laundry:
                return new BitmapImage(new Uri("pack://application:,,,/Images/washing.png", UriKind.Absolute));
            default:
                return "";
        }

    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// if the call in progress is null it won't be visible - volunteer window
/// </summary>
public class ConvertNullToCollapsed : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return (BO.Call?)value is null ? Visibility.Collapsed : Visibility.Visible;

    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// if the call in progress is null it won't be visible - manager window
/// </summary>
public class ConvertNullToCollapsed2 : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return (BO.CallInProgress?)value is null ? Visibility.Collapsed : Visibility.Visible;

    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
/// <summary>
/// make the button of choosing a new call visible if there is no call in progress
/// </summary>
public class ConvertNullToVisible : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return (BO.Call?)value is not null ? Visibility.Collapsed : Visibility.Visible;

    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
/// <summary>
/// if the volunteer is active he can choose a call
/// </summary>
public class ConvertIsActiveToEnable : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return (bool)value;

    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
/// <summary>
/// if there is a call in progress the button of choosing a new call won't be enabled
/// </summary>
public class ConvertNullToEnable : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return (BO.Call?)value is null ? true : false;

    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// check if the phone number is valid
/// </summary>
public class ValidityOfPhone : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        // show the current value as text
        return value?.ToString() ?? string.Empty;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {

        // try to convert to int
        if (int.TryParse((string)value, out int result))
        {
            return (string)value;
        }

        // Identifies if there is an error
        return DependencyProperty.UnsetValue;
    }
}

/// <summary>
/// check if the id is valid
/// </summary>
public class StringToIntWithFallbackConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        // show the current value as text
        return value?.ToString() ?? string.Empty;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {

        // try to convert to int
        if (int.TryParse((string)value, out int result))
        {
            return result;
        }

        // Identifies if there is an error
        return DependencyProperty.UnsetValue;
    }
}

/// <summary>
/// check if max distance is valid
/// </summary>
public class StringToDoubleWithFallbackConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        // show the current value as text
        return value?.ToString() ?? string.Empty;
    }

    public object? ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var input = (string)value;
        if (string.IsNullOrWhiteSpace((string)value)) // the max distance can be empty
        {
            return null;
        }
        if (input.EndsWith(".") || input.EndsWith(",")) // allow only one decimal point
        {
            return DependencyProperty.UnsetValue;
        }
        // try to convert to double
        if (double.TryParse((string)value, out double result))
        {
            return result;
        }

        // Identifies if there is an error
        return DependencyProperty.UnsetValue;
    }
}

/// <summary>
/// show the state of the calculation of the coordinates
/// </summary>
public class ConvertCoordinatesToolTip : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        switch ((double)value)
        {
            case 91:
                return "Invalid address";
            case 0:
                return "Coordinate calculator...";
            default:
                return "Correct address!";
        }

    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// show the border of the coordinates text box in red if the address is invalid
/// </summary>
public class ConvertCoordinatesRedBorder : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        switch ((double)value)
        {
            case 91:
                return Brushes.Red;
            default:
                return Brushes.Black;
        }

    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
/// <summary>
/// show the state of the calculation of the coordinates by a little text under the text box
/// </summary>
public class ConvertCoordinatesMassage : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        switch ((double)value)
        {
            case 91:
                return "Invalid address";
            case 0:
                return "Coordinate calculator...";
            default:
                return "";
        }

    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
/// <summary>
/// change the content of the button according to the state of the simulation
/// </summary>
public class ConvertIsSimulatingButton : IValueConverter
{

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return (bool)value ? "Stop" : "Start";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
/// <summary>
/// block some buttons if the simulation is running
/// </summary>
public class ConvertSimulatingToEnable : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return (bool)value ? false : true;

    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

