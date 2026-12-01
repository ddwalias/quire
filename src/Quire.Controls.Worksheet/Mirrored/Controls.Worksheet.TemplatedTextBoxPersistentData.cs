using System;
using Quire;

namespace Quire.Controls.Worksheet;

public partial class TemplatedTextBoxPersistentData : RegionPersistentData
{
    public override object Accept(global::Quire.IVisitor visitor)
    {
        IVisitorFuncOfRegionPersistentData visitorFunc = visitor as IVisitorFuncOfRegionPersistentData;
        if (visitorFunc == null)
        {
            throw new global::System.ArgumentException("Unknown visitor type to TemplatedTextBoxPersistentData");
        }
        return visitorFunc.Visit(this);
    }

    public TemplatedTextBoxPersistentData(TemplatedTextBox templatedTextBox)
        : base(templatedTextBox)
    {
    }
}
