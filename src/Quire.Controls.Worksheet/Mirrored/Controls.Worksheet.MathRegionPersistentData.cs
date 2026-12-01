namespace Quire.Controls.Worksheet;

public partial class MathRegionPersistentData : RegionPersistentData
{
    public override object Accept(global::Quire.IVisitor visitor)
    {
        IVisitorFuncOfRegionPersistentData visitorFunc = visitor as IVisitorFuncOfRegionPersistentData;
        if (visitorFunc == null)
        {
            throw new global::System.ArgumentException("Unknown visitor type to MathRegionPersistentData");
        }
        return visitorFunc.Visit(this);
    }

    private readonly EquationControl _equationControl;

    public MathRegionPersistentData(EquationControl equationControl)
        : base(equationControl)
    {
        _equationControl = equationControl;
    }

    public override void DeserializeEpilog()
    {
        _equationControl.Commit();
    }

    protected override void Deserialize()
    {
        base.Deserialize();
        if (!RegionData.ConvertedFromMC14)
        {
            DeserializeWidth();
        }
    }
}
