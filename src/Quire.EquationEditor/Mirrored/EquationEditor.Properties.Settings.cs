using System.Configuration;
using System.Diagnostics;
using Quire.Mirror;

namespace Quire.EquationEditor.Properties;

internal sealed partial class Settings : global::Quire.ApplicationSettingsSafe
{
    private static Settings a = (Settings)global::System.Configuration.SettingsBase.Synchronized(new Settings());

    public Settings()
    {
    }

    public static Settings Default => a;

    [UserScopedSetting]
    [DebuggerNonUserCode]
    [DefaultSettingValue("True")]
    public bool AutoLabelIds
    {
        get => (bool?)this["AutoLabelIds"] == true;
        set => this["AutoLabelIds"] = value;
    }
}
