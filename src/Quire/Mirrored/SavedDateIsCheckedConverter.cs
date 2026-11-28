using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Data;
using Quire.Controls.Worksheet;

namespace Quire;

public partial class SavedDateIsCheckedConverter
{
    private Dictionary<string, string> DateFormatsDictionary = new Dictionary<string, string>
    {
        {
            "mm_dd_yyyy",
            "mm#dd#yyyy".Replace("#", CultureInfo.CurrentUICulture.DateTimeFormat.DateSeparator)
        },
        {
            "mm_dd_yy",
            "mm#dd#yy".Replace("#", CultureInfo.CurrentUICulture.DateTimeFormat.DateSeparator)
        },
        {
            "dd_mm_yyyy",
            "dd#mm#yyyy".Replace("#", CultureInfo.CurrentUICulture.DateTimeFormat.DateSeparator)
        },
        {
            "dd_mm_yy",
            "dd#mm#yy".Replace("#", CultureInfo.CurrentUICulture.DateTimeFormat.DateSeparator)
        },
        { "yyyy_mm_dd", "yyyy-mm-dd" },
        { "System_Short", "System Short Date" },
        { "System_Long", "System Long Date" }
    };

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value as ISavedDateControl != null)
        {
            return DateFormatsDictionary[(value as ISavedDateControl).TemplateFormat];
        }

        return null;
    }
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return parameter;
    }
}
