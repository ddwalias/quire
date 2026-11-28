#nullable disable
using System.Windows;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock;

public partial class DockHint
{
    [MirrorVerified("Release IL")]
    public DockHint() { }

    [MirrorVerified("Release IL")]
    internal DockHint(eDockHintSide dh)
    {
        DockHintSide = dh;
    }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty DockHintSideProperty;

    [MirrorVerified("Release IL")]
    public eDockHintSide DockHintSide { get => (eDockHintSide)base.GetValue(DockHintSideProperty); set => base.SetValue(DockHintSideProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty PartHitTestSizeProperty;

    [MirrorVerified("Release IL")]
    public Size PartHitTestSize { get => (Size)base.GetValue(PartHitTestSizeProperty); set => base.SetValue(PartHitTestSizeProperty, value); }

    [MirrorVerified("Release IL")]
    public eDockHintHitTest HitTest(Point p)
    {
        eDockHintHitTest result = eDockHintHitTest.None;
        Rect bounds = new Rect(RenderSize);
        if (!bounds.Contains(p))
        {
            return result;
        }

        Size partHitTestSize = PartHitTestSize;
        if (DockHintSide == eDockHintSide.AllSides || DockHintSide == eDockHintSide.AllSidesAndCenter)
        {
            Rect part = new Rect(bounds.X + (bounds.Width - PartHitTestSize.Width) / 2.0, 0.0, partHitTestSize.Width, partHitTestSize.Height);
            if (part.Contains(p))
            {
                result = eDockHintHitTest.Top;
            }

            part = new Rect(bounds.X + (bounds.Width - PartHitTestSize.Width) / 2.0, bounds.Bottom - partHitTestSize.Height, partHitTestSize.Width, partHitTestSize.Height);
            if (part.Contains(p))
            {
                result = eDockHintHitTest.Bottom;
            }

            part = new Rect(0.0, bounds.Y + (bounds.Height - PartHitTestSize.Height) / 2.0, partHitTestSize.Width, partHitTestSize.Height);
            if (part.Contains(p))
            {
                result = eDockHintHitTest.Left;
            }

            part = new Rect(bounds.Right - partHitTestSize.Width, bounds.Y + (bounds.Height - PartHitTestSize.Height) / 2.0, partHitTestSize.Width, partHitTestSize.Height);
            if (part.Contains(p))
            {
                result = eDockHintHitTest.Right;
            }

            if (DockHintSide == eDockHintSide.AllSidesAndCenter)
            {
                part = new Rect(bounds.X + (bounds.Width - PartHitTestSize.Width) / 2.0, bounds.Y + (bounds.Height - PartHitTestSize.Height) / 2.0, partHitTestSize.Width, partHitTestSize.Height);
                if (part.Contains(p))
                {
                    result = eDockHintHitTest.Tab;
                }
            }
        }
        else if (DockHintSide == eDockHintSide.Top)
        {
            result = eDockHintHitTest.Top;
        }
        else if (DockHintSide == eDockHintSide.Bottom)
        {
            result = eDockHintHitTest.Bottom;
        }
        else if (DockHintSide == eDockHintSide.Left)
        {
            result = eDockHintHitTest.Left;
        }
        else if (DockHintSide == eDockHintSide.Right)
        {
            result = eDockHintHitTest.Right;
        }

        return result;
    }
}
