#nullable disable
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Documents;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock.Primitives;

internal partial class DockSplitterAdorner
{
    [MirrorVerified("Release IL")]
    public DockSplitterAdorner(DockSplitter adornedElement) : base(adornedElement) { }

    [MirrorVerified("Release IL")]
    private Brush m_PreviewBrush;

    [MirrorVerified("Release IL")]
    public Brush PreviewBrush { get => m_PreviewBrush; set => m_PreviewBrush = value; }

    [MirrorVerified("Release IL")]
    private Rect GetSplitterRect()
    {
        DockSplitter dockSplitter = (DockSplitter)AdornedElement;
        if (dockSplitter.Orientation == Orientation.Horizontal)
        {
            return new Rect(0.0, m_Offset, dockSplitter.ActualWidth, dockSplitter.ActualHeight);
        }
        return new Rect(m_Offset, 0.0, dockSplitter.ActualWidth, dockSplitter.ActualHeight);
    }

    [MirrorVerified("Release IL")]
    public double Offset
    {
        get
        {
            return m_Offset;
        }
        set
        {
            if (m_Offset != value)
            {
                m_Offset = value;
                InvalidateVisual();
            }
        }
    }
}
