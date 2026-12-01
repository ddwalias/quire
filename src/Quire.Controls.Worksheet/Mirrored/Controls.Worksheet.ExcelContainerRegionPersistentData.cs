using Quire.Controls.ExcelComponent;

namespace Quire.Controls.Worksheet;

public partial class ExcelContainerRegionPersistentData : RegionPersistentData
{
    public override object Accept(global::Quire.IVisitor visitor)
    {
        IVisitorFuncOfRegionPersistentData visitorFunc = visitor as IVisitorFuncOfRegionPersistentData;
        if (visitorFunc == null)
        {
            throw new global::System.ArgumentException("Unknown visitor type to ExcelContainerRegionPersistentData");
        }
        return visitorFunc.Visit(this);
    }

    public ExcelContainerRegionPersistentData(ExcelContainer excelContainer)
        : base(excelContainer)
    {
    }

    protected override void Deserialize()
    {
        base.Deserialize();
        DeserializeHeight();
    }
}
