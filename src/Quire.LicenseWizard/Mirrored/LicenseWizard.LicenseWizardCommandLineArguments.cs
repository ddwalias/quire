#nullable disable
#pragma warning disable

using Quire.ThirdParty;

namespace Quire.LicenseWizard;

public partial class LicenseWizardCommandLineArguments
{
    [Argument(ArgumentType.AtMostOnce, ShortName = "c", LongName = "culture", HelpText = "The culture to use for localization purposes.")]
    public string Culture;

    [Argument(ArgumentType.AtMostOnce, ShortName = "h", LongName = "hostId", HelpText = "The preferred host ID.")]
    public string HostId;

    [Argument(ArgumentType.AtMostOnce, ShortName = "l", LongName = "licenseType", HelpText = "Default license option ('trial' or 'purchased').", DefaultValue = "purchased")]
    public string DefaultLicenseType;

    [Argument(ArgumentType.AtMostOnce, ShortName = "p", LongName = "productCode", HelpText = "Product code to prepopulate. Use with /l:purchased")]
    public string ProductCode;

    [Argument(ArgumentType.AtMostOnce, ShortName = "n", LongName = "includeNoLicenseOption", HelpText = "Include no license option to exit.", DefaultValue = false)]
    public bool IncludeNoLicenseOption;

    [Argument(ArgumentType.AtMostOnce, ShortName = "t", LongName = "includeTrialLicenseOption", HelpText = "Include trial license option.", DefaultValue = true)]
    public bool IncludeTrialLicenseOption;
}
