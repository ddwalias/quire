#nullable disable
using System.Windows;
using System.Windows.Media;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class WindowBorder
{
    [MirrorVerified("Release IL")]
    static WindowBorder()
    {
        TransparentMarginProperty = DependencyProperty.Register("TransparentMargin", typeof(Thickness), typeof(WindowBorder), new FrameworkPropertyMetadata(default(Thickness), FrameworkPropertyMetadataOptions.AffectsRender));
    }

    [MirrorVerified("Release IL")]
    protected override void OnRender(DrawingContext dc)
    {
        Rect r = new Rect(RenderSize);
        if (!LayoutHelpers.IsEmpty(TransparentMargin))
        {
            r = LayoutHelpers.DeflateRect(r, TransparentMargin);
            dc.PushClip(new RectangleGeometry(r));
            try
            {
                base.OnRender(dc);
                return;
            }
            finally
            {
                dc.Pop();
            }
        }
        base.OnRender(dc);
    }

    [MirrorVerified("Release IL")]
    public WindowBorder() { }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty TransparentMarginProperty;

    [MirrorVerified("Release IL")]
    public Thickness TransparentMargin { get => (Thickness)base.GetValue(TransparentMarginProperty); set => base.SetValue(TransparentMarginProperty, value); }
}
