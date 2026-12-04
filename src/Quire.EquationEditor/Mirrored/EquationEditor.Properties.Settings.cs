using System.Configuration;
using System.Diagnostics;
using Quire.Mirror;

namespace Quire.EquationEditor.Properties;

internal sealed partial class Settings : global::Quire.ApplicationSettingsSafe
{
    [MirrorName("a")]
    private static Settings a_ = (Settings)global::System.Configuration.SettingsBase.Synchronized(new Settings());

    public Settings()
    {
    }

    public static Settings Default => a_;

    public static Settings b() => a_;

    public bool a()
    {
        bool? autoLabelIds = (bool?)this["AutoLabelIds"];
        return autoLabelIds.GetValueOrDefault();
    }

    public void a(bool value)
    {
        this["AutoLabelIds"] = value;
    }

    [UserScopedSetting]
    [DebuggerNonUserCode]
    [DefaultSettingValue("True")]
    public bool AutoLabelIds
    {
        get => a();
        set => a(value);
    }
}
