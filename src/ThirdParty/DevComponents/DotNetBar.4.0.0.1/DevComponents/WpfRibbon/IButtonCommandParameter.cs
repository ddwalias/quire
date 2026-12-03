#nullable disable
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial interface IButtonCommandParameter
{
    [MirrorVerified("Release IL")]
    bool IsChecked { get; set; }

    [MirrorVerified("Release IL")]
    object Tag { get; set; }

    [MirrorVerified("Release IL")]
    bool ValueChanged { get; set; }
}
