#nullable disable
using System.Windows;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

internal partial interface IPopupParentControl
{
    [MirrorVerified("Release IL")]
    bool IsPopupMode { get; set; }

    [MirrorVerified("Release IL")]
    bool QueryMouseCapturePopupClose(DependencyObject sourceObject);
}
