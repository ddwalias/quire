using Quire.Controls.ExcelComponent.View;

namespace Quire.Controls.Worksheet;

public partial class ChartContainerRegionPersistentData : RegionPersistentData
{
    public override object Accept(global::Quire.IVisitor visitor)
    {
        IVisitorFuncOfRegionPersistentData visitorFunc = visitor as IVisitorFuncOfRegionPersistentData;
        if (visitorFunc == null)
        {
            throw new global::System.ArgumentException("Unknown visitor type to ChartContainerRegionPersistentData");
        }
        return visitorFunc.Visit(this);
    }

    public ChartContainerRegionPersistentData(ChartContainer chartContainer)
        : base(chartContainer)
    {
    }

    protected override void Deserialize()
    {
        base.Deserialize();
        DeserializeHeight();
    }
}
