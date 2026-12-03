using System.Globalization;
using System.Resources;

namespace Quire.efiio_csharp.Properties;

internal partial class Resources
{
    private static ResourceManager resourceMan;

    private static CultureInfo resourceCulture;

    internal static ResourceManager ResourceManager
    {
        get
        {
            if (resourceMan == null)
            {
                resourceMan = new ResourceManager("efiio_csharp.Properties.Resources", typeof(Resources).Assembly);
            }
            return resourceMan;
        }
    }

    internal static CultureInfo Culture
    {
        get
        {
            return resourceCulture;
        }
        set
        {
            resourceCulture = value;
        }
    }

    internal static byte[] template => (byte[])ResourceManager.GetObject("template", resourceCulture);

    internal static byte[] template1 => (byte[])ResourceManager.GetObject("template1", resourceCulture);

    internal Resources()
    {
    }
}
