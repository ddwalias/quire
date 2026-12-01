using System;
using System.Windows;
using Quire;
using Quire.Controls.Core;

namespace Quire.Controls.Worksheet;

public partial class WorksheetPageBreakPersistentData : RegionPersistentData
{
    public override object Accept(global::Quire.IVisitor visitor)
    {
        IVisitorFuncOfRegionPersistentData visitorFunc = visitor as IVisitorFuncOfRegionPersistentData;
        if (visitorFunc == null)
        {
            throw new global::System.ArgumentException("Unknown visitor type to WorksheetPageBreakPersistentData");
        }
        return visitorFunc.Visit(this);
    }

    public WorksheetPageBreakPersistentData(IWorksheetPageBreak pageBreak)
        : base(pageBreak as FrameworkElement)
    {
    }
}
