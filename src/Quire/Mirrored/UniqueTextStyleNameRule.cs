#nullable disable

using System.Globalization;
using System.Windows.Controls;
using Quire.Controls.Core;

namespace Quire;

public partial class UniqueTextStyleNameRule
{
    private UniqueTextStyleNameHelper _helper;

    public string StyleNames { get; set; }

    public UniqueTextStyleNameHelper DependencyPropertyHelper
    {
        get
        {
            return _helper;
        }
        set
        {
            _helper = value;
            value?.SetValidator(this);
        }
    }

    public override ValidationResult Validate(object value, CultureInfo cultureInfo)
    {
        string text = (string)value;
        bool isValidText = text != null && text.IndexOfAny("\"~<>.".ToCharArray()) == -1;
        bool isUnique = !_helper.TextStyleNames.Contains("," + text?.Trim() + ",");
        return new ValidationResult(text.IsNotEmpty() & isValidText & isUnique, null);
    }
}
