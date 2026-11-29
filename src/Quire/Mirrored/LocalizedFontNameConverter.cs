#nullable disable

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Markup;
using Quire.Controls.Core;
using Quire.Controls.Text;
using System.Windows.Media;

namespace Quire;

public partial class LocalizedFontNameConverter
{
    private static LocalizedFontNameConverter _instance;

    private readonly Dictionary<string, FontDataObject> _collectedFontsDict = new Dictionary<string, FontDataObject>();

    private readonly Dictionary<string, FontDataObject> _missingFontsDict = new Dictionary<string, FontDataObject>();

    private readonly List<FontDataObject> _collectedFonts;

    private readonly XmlLanguage _lang;

    public static LocalizedFontNameConverter Instance => _instance ?? (_instance = new LocalizedFontNameConverter());

    public IEnumerable<FontDataObject> FontNames => _collectedFonts;

    [global::Quire.Mirror.MirrorStub, global::Quire.Mirror.MirrorBlocked("Mathcad emits one AppendLiteral per literal piece of the FailAssertion message (\",\" and \" were defined...\" separately); Roslyn merges adjacent literals")]
    private LocalizedFontNameConverter() { }

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        string text = (value as string) ?? (value as FontFamily)?.Source;
        if (text != null && text.Contains(FontConstants.EmbedFontDelimiter))
        {
            text = text.Substring(text.IndexOf(FontConstants.EmbedFontDelimiter, StringComparison.Ordinal) + 1);
        }
        if (text == null)
        {
            return DependencyProperty.UnsetValue;
        }
        if (!_collectedFontsDict.TryGetValue(text, out var _) && text.Equals("Mathcad UniMath"))
        {
            text = "Mathcad UniMath Prime";
        }
        if (_collectedFontsDict.TryGetValue(text, out var fontData) || _missingFontsDict.TryGetValue(text, out fontData))
        {
            return fontData;
        }
        fontData = new FontDataObject((value as FontFamily) ?? new FontFamily(text), _lang);
        _missingFontsDict.Add(text, fontData);
        return fontData;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (!(value is FontDataObject fontDataObject))
        {
            return DependencyProperty.UnsetValue;
        }

        if (targetType == typeof(FontFamily))
        {
            return fontDataObject.FontFamily;
        }

        return fontDataObject.FontFamily.Source;
    }

    public static bool IsUniMathFontExist()
    {
        return Instance.FontNames.Any(UniMathFontExist);

        static bool UniMathFontExist(FontDataObject fontDataObject)
        {
            return fontDataObject.LocalizedName == "Mathcad UniMath";
        }
    }

    public static bool DoesFontFamilyExist(FontFamily fontFamily)
    {
        return Instance.FontNames.Any(FontExists);

        bool FontExists(FontDataObject fontDataObject)
        {
            return fontDataObject.FontFamily.Source == fontFamily.Source;
        }
    }
}
