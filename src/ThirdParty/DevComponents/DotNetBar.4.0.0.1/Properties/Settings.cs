#nullable disable
using System.Configuration;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon.Properties;

internal partial class Settings
{
    [MirrorVerified("Release IL")]
    public Settings() { }

    [MirrorVerified("Release IL")]
    private static Settings defaultInstance = (Settings)SettingsBase.Synchronized(new Settings());

    [MirrorVerified("Release IL")]
    public static Settings Default => defaultInstance;
}
