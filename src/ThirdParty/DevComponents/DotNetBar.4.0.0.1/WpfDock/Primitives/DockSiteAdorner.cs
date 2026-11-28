#nullable disable
using System.Windows;
using System.Windows.Media;
using System;
using System.Windows.Controls;
using System.Windows.Documents;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock.Primitives;

internal partial class DockSiteAdorner
{
    [MirrorVerified("Release IL")]
    protected override Visual GetVisualChild(int index) => Children[index];

    [MirrorVerified("Release IL")]
    private UIElement _RealAdornedElement;

    [MirrorVerified("Release IL")]
    public UIElement RealAdornedElement { get => _RealAdornedElement; set => _RealAdornedElement = value; }

    [MirrorVerified("Release IL")]
    protected override int VisualChildrenCount => Children.Count;

    [MirrorVerified("Release IL")]
    private Rect PrepareRect(Rect rect)
    {
        rect.X = Math.Round(rect.X);
        rect.Y = Math.Round(rect.Y);
        return rect;
    }

    [MirrorVerified("Release IL")]
    private void SetDockHint(UIElement value, ref UIElement dockHintVariable)
    {
        if (dockHintVariable != null)
        {
            Children.Remove(dockHintVariable);
        }
        dockHintVariable = value;
        if (dockHintVariable != null)
        {
            Children.Add(dockHintVariable);
        }
        InvalidateMeasure();
        InvalidateVisual();
    }

    [MirrorVerified("Release IL")]
    internal void AnimationCompleteCleanup(object sender, EventArgs e)
    {
        AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer(AdornedElement);
        if (adornerLayer != null)
        {
            adornerLayer.Remove(this);
        }
    }

    [MirrorVerified("Release IL")]
    public UIElement DockHintBottom
    {
        get
        {
            return m_DockHintBottom;
        }
        set
        {
            SetDockHint(value, ref m_DockHintBottom);
        }
    }

    [MirrorVerified("Release IL")]
    public UIElement DockHintTop
    {
        get
        {
            return m_DockHintTop;
        }
        set
        {
            SetDockHint(value, ref m_DockHintTop);
        }
    }

    [MirrorVerified("Release IL")]
    public UIElement DockHintLeft
    {
        get
        {
            return m_DockHintLeft;
        }
        set
        {
            SetDockHint(value, ref m_DockHintLeft);
        }
    }

    [MirrorVerified("Release IL")]
    public UIElement DockHintRight
    {
        get
        {
            return m_DockHintRight;
        }
        set
        {
            SetDockHint(value, ref m_DockHintRight);
        }
    }

    [MirrorVerified("Release IL")]
    public UIElement DockHintAllSides
    {
        get
        {
            return m_DockHintAllSides;
        }
        set
        {
            SetDockHint(value, ref m_DockHintAllSides);
        }
    }

    [MirrorVerified("Release IL")]
    public Rect AllSidesRect
    {
        get
        {
            return m_AllSidesRect;
        }
        set
        {
            if (m_AllSidesRect != value)
            {
                m_AllSidesRect = value;
                InvalidateArrange();
                InvalidateVisual();
            }
        }
    }

    [MirrorVerified("Release IL")]
    public UIElementCollection Children
    {
        get
        {
            if (m_Children == null)
            {
                m_Children = new UIElementCollection(this, this);
            }

            return m_Children;
        }
    }
}
