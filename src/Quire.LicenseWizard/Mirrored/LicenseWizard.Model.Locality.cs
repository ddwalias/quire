#nullable disable
#pragma warning disable

using System.Windows;

namespace Quire.LicenseWizard.Model;

internal partial class Locality
{
    [Localizability(LocalizationCategory.Text, Modifiability = Modifiability.Unmodifiable, Readability = Readability.Unreadable)]
    public string Code { get; set; }

    [Localizability(LocalizationCategory.Text, Modifiability = Modifiability.Modifiable, Readability = Readability.Readable)]
    public string Name { get; set; }

    public override string ToString()
    {
        // Release IL calls String.Format: the original was compiled without the interpolated-string handler.
        return string.Format("{0} ({1})", Name, Code);
    }
}
