#nullable disable
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock;

public partial class SplitPanelCollection
{
    [MirrorVerified("Release IL")]
    public SplitPanelCollection() { }

    [MirrorVerified("Release IL")]
    private DockSite m_Parent;

    [MirrorVerified("Release IL")]
    public SplitPanelCollection(DockSite parent)
    {
        m_Parent = parent;
    }

    protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Add || e.Action == NotifyCollectionChangedAction.Remove)
        {
            if (e.NewItems != null)
            {
                foreach (SplitPanel newItem in e.NewItems)
                {
                    m_Parent.AddSplitPanel(newItem);
                }
            }
            if (e.OldItems != null)
            {
                foreach (SplitPanel oldItem in e.OldItems)
                {
                    m_Parent.RemoveSplitPanel(oldItem);
                }
            }
        }
        base.OnCollectionChanged(e);
    }
}
