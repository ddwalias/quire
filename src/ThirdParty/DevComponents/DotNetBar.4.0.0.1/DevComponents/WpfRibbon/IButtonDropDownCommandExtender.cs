#nullable disable
using System.Windows.Media;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial interface IButtonDropDownCommandExtender
{
    [MirrorVerified("Release IL")]
    ImageSource ImageSource { get; set; }

    [MirrorVerified("Release IL")]
    ImageSource ImageSmallSource { get; set; }

    [MirrorVerified("Release IL")]
    string Header { get; set; }

    [MirrorVerified("Release IL")]
    bool SyncHeader { get; set; }

    [MirrorVerified("Release IL")]
    bool SyncImageSource { get; set; }

    [MirrorVerified("Release IL")]
    bool SyncImageSmallSource { get; set; }
}
