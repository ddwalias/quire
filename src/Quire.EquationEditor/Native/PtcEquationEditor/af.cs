#nullable disable
using System.Globalization;
using System.Xml;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class af
{
    [MirrorVerified("Release IL")]
    public int b() => a("rows");

    [MirrorVerified("Release IL")]
    public void b(int index) => a("rows", index);

    [MirrorVerified("Release IL")]
    public int a() => a("cols");

    [MirrorVerified("Release IL")]
    public void a(int index) => a("cols", index);

    [MirrorVerified("Release IL")]
    public af(XmlElement xmlElement)
    {
        a_ = xmlElement;
    }

    [MirrorVerified("Release IL")]
    private int a(string attributeName) => int.Parse(a_.GetAttribute(attributeName), CultureInfo.InvariantCulture);

    [MirrorVerified("Release IL")]
    private void a(string attributeName, int value) => a_.SetAttribute(attributeName, value.ToString());
}
