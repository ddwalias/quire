#nullable disable

using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using Quire.Controls.Core;

namespace Quire;

public partial class TextStyleProperties
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        value = ((TextStylePropertyInfoExt)value).Value;
        if (!(value is FontFamily { Source: var source } fontFamily))
        {
            if (!(value is Thickness thickness))
            {
                if (value is TextDecorationCollection)
                {
                    value = ((TextDecorationCollection)value).Count == 0 ? "None" : string.Join(",", ((TextDecorationCollection)value).CollectAsList((TextDecoration textDecoration) => textDecoration.Location));
                }
            }
            else
            {
                value = new Thickness(thickness.Left.IntRound(), ((Thickness)value).Top.IntRound(), ((Thickness)value).Right.IntRound(), ((Thickness)value).Bottom.IntRound());
            }
        }
        else
        {
            if (source != null && source.Contains(FontConstants.EmbedFontDelimiter))
            {
                value = source.Substring(source.IndexOf(FontConstants.EmbedFontDelimiter, StringComparison.Ordinal) + 1);
            }

            if (value.Equals("Mathcad UniMath"))
            {
                value = LocalizedFontNameConverter.IsUniMathFontExist() ? "Mathcad UniMath" : "Mathcad UniMath Prime";
            }
            else if (value.Equals("Mathcad UniMath Prime"))
            {
                value = "Mathcad UniMath Prime";
            }
            else if (!LocalizedFontNameConverter.DoesFontFamilyExist(fontFamily))
            {
                value = string.Empty;
            }
        }

        return value;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }

    public TextStyleProperties() { }
}
