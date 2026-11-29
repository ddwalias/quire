#nullable disable
using System.Windows;
using System.Windows.Input;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class CollapsedRibbonBarButton
{
    [MirrorVerified("Release IL")]
    public CollapsedRibbonBarButton() { }

    [MirrorVerified("Release IL")]
    protected override bool HasVisibleItems => AttachedRibbonBar != null;

    [MirrorVerified("Release IL")]
    internal CollapsedRibbonBarPanel CollapsedRibbonBarPanel => base.GetTemplateChild("PART_CollapsedRibbonBarPanel") as CollapsedRibbonBarPanel;

    [MirrorVerified("Release IL")]
    private RibbonBar m_AttachedRibbonBar;

    [MirrorVerified("Release IL")]
    protected override void HandleMouseDown(MouseButtonEventArgs e)
    {
        Rect bounds = new Rect(default(Point), RenderSize);
        if (bounds.Contains(e.GetPosition(this)) && e.ChangedButton == MouseButton.Left && AttachedRibbonBar != null)
        {
            ClickHeader();
        }
        e.Handled = true;
    }

    [MirrorVerified("Release IL")]
    internal RibbonBar AttachedRibbonBar
    {
        get
        {
            return m_AttachedRibbonBar;
        }
        set
        {
            if (m_AttachedRibbonBar != null)
            {
                RemoveLogicalChild(m_AttachedRibbonBar);
            }
            m_AttachedRibbonBar = value;
            if (m_AttachedRibbonBar != null)
            {
                AddLogicalChild(m_AttachedRibbonBar);
            }
        }
    }

    [MirrorVerified("Release IL")]
    static CollapsedRibbonBarButton()
    {
        FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(CollapsedRibbonBarButton), new FrameworkPropertyMetadata((object)typeof(CollapsedRibbonBarButton)));
    }
}
