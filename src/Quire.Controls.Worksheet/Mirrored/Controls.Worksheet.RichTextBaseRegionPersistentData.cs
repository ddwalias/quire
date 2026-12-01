using Quire.Controls.Core;
using Quire.Controls.Text;

namespace Quire.Controls.Worksheet;

public partial class RichTextBaseRegionPersistentData : RegionPersistentData
{
    public override object Accept(global::Quire.IVisitor visitor)
    {
        IVisitorFuncOfRegionPersistentData visitorFunc = visitor as IVisitorFuncOfRegionPersistentData;
        if (visitorFunc == null)
        {
            throw new global::System.ArgumentException("Unknown visitor type to RichTextBaseRegionPersistentData");
        }
        return visitorFunc.Visit(this);
    }

    private readonly IRichTextWithEmbeddedItem _text;

    public RichTextBaseRegionPersistentData(RichTextWithEmbeddedItem text)
        : base(text)
    {
        _text = text;
    }

    protected override void Deserialize()
    {
        base.Deserialize();
        if (!(_text is Paragraph))
        {
            DeserializeWidth();
        }
    }
}
