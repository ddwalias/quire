#nullable disable
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

internal partial class AutoSizeBagFactory
{
    [MirrorVerified("Release IL")]
    public static ElementAutoSizeBag CreateAutoSizeBag(ButtonDropDown item)
    {
        return new ButtonDropDownAutoSizeBag
        {
            Element = item
        };
    }

    [MirrorVerified("Release IL")]
    public AutoSizeBagFactory() { }
}
