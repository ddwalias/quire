using Quire.Controls.Mathboard;

namespace Quire.Controls.Worksheet;

public partial class ContainerRegionPersistentData : RegionPersistentData
{
    public override object Accept(global::Quire.IVisitor visitor)
    {
        IVisitorFuncOfRegionPersistentData visitorFunc = visitor as IVisitorFuncOfRegionPersistentData;
        if (visitorFunc == null)
        {
            throw new global::System.ArgumentException("Unknown visitor type to ContainerRegionPersistentData");
        }
        return visitorFunc.Visit(this);
    }

    public ContainerRegionPersistentData(MathboardControl mathBoardControl)
        : base(mathBoardControl)
    {
    }

    protected override void Deserialize()
    {
        DeserializeDimensions();
        base.Deserialize();
    }
}
