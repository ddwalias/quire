namespace Quire.Calculation;

public partial class EngineBuilder
{
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("IEngine calls take an int handle that Mathcad emits with the IsLong modopt (C++/CLI-originated); C# cannot emit that modopt")]
    public global::Quire.Engine.IEngine CreateEngine(string importRequest, out int importRequestHandle, out int initialHandle) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
}
