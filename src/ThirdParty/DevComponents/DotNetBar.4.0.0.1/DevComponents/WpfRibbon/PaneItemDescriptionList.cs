using System.Collections;

namespace Quire.DevComponents.WpfRibbon;

internal partial class PaneItemDescriptionList
{
    public PaneItemDescriptionList(NavigationPane np)
    {
        foreach (object item in (IEnumerable)np.Items)
        {
            if (item is PaneItem paneItem)
            {
                Add(new PaneItemDescription(paneItem));
            }
        }
    }
}
