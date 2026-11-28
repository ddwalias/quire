#nullable disable
using System.Globalization;
using System.Windows.Data;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon.Converters;

[ValueConversion(typeof(double), typeof(bool), ParameterType = typeof(double))]
public partial class LessThanConverter
{
    [MirrorVerified("Release IL")]
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => new NotSupportedException("ConvertBack not supported by this converter.");

    [MirrorVerified("Release IL")]
    public LessThanConverter() { }

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        double num = (double)value;
        double result;
        if (parameter is double)
        {
            result = (double)parameter;
        }
        else
        {
            if (!(parameter is string))
            {
                throw new ArgumentException("Unsupported paramter type. Supported are double and string.");
            }
            if (!double.TryParse(parameter.ToString(), out result))
            {
                throw new FormatException("paramter not in supported double format and cannot be parsed.");
            }
        }
        return num < result;
    }
}
