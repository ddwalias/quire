using System;
using System.Collections;
using System.Globalization;

namespace Quire;

internal partial class CompositSymbolDescriptorCollection
{
    public global::System.Collections.ObjectModel.Collection<global::Quire.Controls.VisualDescriptorTableBase> Collections { get; set; }
    public CompositSymbolDescriptorCollection()
    {
        Collections = new global::System.Collections.ObjectModel.Collection<global::Quire.Controls.VisualDescriptorTableBase>();
    }

    public IEnumerator GetEnumerator()
    {
        foreach (global::Quire.Controls.VisualDescriptorTableBase collection in Collections)
        {
            foreach (object item in collection)
            {
                yield return item;
            }
        }
    }
}
