#nullable disable
using System.ComponentModel;
using System.Globalization;
using System.Resources;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon.Properties;

public partial class Resources
{
    [MirrorVerified("Release IL")]
    internal Resources() { }

    [MirrorVerified("Release IL")]
    private static ResourceManager resourceMan;

    [MirrorVerified("Release IL")]
    private static CultureInfo resourceCulture;

    [MirrorVerified("Release IL")]
    [EditorBrowsable(EditorBrowsableState.Advanced)]
    public static ResourceManager ResourceManager
    {
        get
        {
            if (resourceMan == null)
            {
                resourceMan = new ResourceManager("DevComponents.WpfRibbon.Properties.Resources", typeof(Resources).Assembly);
            }
            return resourceMan;
        }
    }

    [MirrorVerified("Release IL")]
    public static CultureInfo Culture { get => resourceCulture; set => resourceCulture = value; }
}
