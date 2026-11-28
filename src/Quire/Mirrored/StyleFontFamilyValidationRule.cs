using System;
using System.Globalization;
using System.Linq;
using System.Windows.Controls;

namespace Quire;

public partial class StyleFontFamilyValidationRule
{
    public override ValidationResult Validate(object value, CultureInfo cultureInfo)
    {
        if (value == null || value.ToString() == string.Empty || LocalizedFontNameConverter.Instance.FontNames.FirstOrDefault((FontDataObject fontDataObject) => fontDataObject.ToString() == value.ToString()) == null)
        {
            return new ValidationResult(isValid: false, null);
        }

        return ValidationResult.ValidResult;
    }

    public StyleFontFamilyValidationRule() { }
}
