using Quire.Controls.Plots.View;

namespace Quire.Controls.Worksheet;

public partial class PlotRegionPersistentData : RegionPersistentData
{
    public override object Accept(global::Quire.IVisitor visitor)
    {
        IVisitorFuncOfRegionPersistentData visitorFunc = visitor as IVisitorFuncOfRegionPersistentData;
        if (visitorFunc == null)
        {
            throw new global::System.ArgumentException("Unknown visitor type to PlotRegionPersistentData");
        }
        return visitorFunc.Visit(this);
    }

    public PlotRegionPersistentData(PlotControlBase element)
        : base(element)
    {
    }

    protected override void Deserialize()
    {
        HideFromCalculationContext = true;
        DeserializeDimensions();
        base.Deserialize();
    }

    public override void DeserializeEpilog()
    {
        base.DeserializeEpilog();
        ((PlotControlBase)Control).DeserializeEpilog();
    }
}
