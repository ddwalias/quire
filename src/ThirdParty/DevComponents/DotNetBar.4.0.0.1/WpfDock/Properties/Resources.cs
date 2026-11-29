#nullable disable
using System.ComponentModel;
using System.Globalization;
using System.Resources;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock.Properties;

internal partial class Resources
{
    [MirrorVerified("Release IL")]
    internal Resources() { }

    [MirrorVerified("Release IL")]
    private static ResourceManager resourceMan;

    [MirrorVerified("Release IL")]
    private static CultureInfo resourceCulture;

    [MirrorVerified("Release IL")]
    internal static ResourceManager ResourceManager
    {
        get
        {
            if (resourceMan == null)
            {
                resourceMan = new ResourceManager("DevComponents.WpfDock.Properties.Resources", typeof(Resources).Assembly);
            }
            return resourceMan;
        }
    }

    [MirrorVerified("Release IL")]
    internal static CultureInfo Culture { get => resourceCulture; set => resourceCulture = value; }
}
