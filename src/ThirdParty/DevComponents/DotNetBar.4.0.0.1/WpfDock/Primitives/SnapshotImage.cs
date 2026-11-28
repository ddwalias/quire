#nullable disable
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock.Primitives;

internal partial class SnapshotImage
{
    [MirrorVerified("Release IL")]
    public SnapshotImage() { }

    [MirrorVerified("Release IL")]
    public void TakeSnapshot(UIElement elem)
    {
        RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap((int)elem.RenderSize.Width, (int)elem.RenderSize.Height, 96.0, 96.0, PixelFormats.Default);
        renderTargetBitmap.Render(elem);
        Source = renderTargetBitmap;
    }

    [MirrorVerified("Release IL")]
    public void RemoveOnAnimationCompleted(object sender, EventArgs e)
    {
        if (Parent is AutoHideAdorner)
        {
            (Parent as AutoHideAdorner).Children.Remove(this);
        }
        else if (Parent is Panel)
        {
            (Parent as Panel).Children.Remove(this);
        }
    }
}
