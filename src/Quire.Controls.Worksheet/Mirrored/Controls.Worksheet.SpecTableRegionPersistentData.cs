using Quire.Controls;

namespace Quire.Controls.Worksheet;

public partial class SpecTableRegionPersistentData : RegionPersistentData
{
    public override object Accept(global::Quire.IVisitor visitor)
    {
        IVisitorFuncOfRegionPersistentData visitorFunc = visitor as IVisitorFuncOfRegionPersistentData;
        if (visitorFunc == null)
        {
            throw new global::System.ArgumentException("Unknown visitor type to SpecTableRegionPersistentData");
        }
        return visitorFunc.Visit(this);
    }

    public SpecTableRegionPersistentData(SpecTableControl tbl)
        : base(tbl)
    {
    }

    protected override void Deserialize()
    {
        HideFromCalculationContext = true;
        base.Deserialize();
    }
}
