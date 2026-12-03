namespace Quire.Native.Efiutl;

internal partial class PinnedArrayMemory
{
    [global::Quire.Mirror.MirrorStub]
    public void alloc_handles(int min_handles) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    [global::Quire.Mirror.MirrorStub]
    public unsafe double* pin(double[] values, int offset) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    [global::Quire.Mirror.MirrorStub]
    public void free_handles() => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    [global::Quire.Mirror.MirrorStub]
    public unsafe double[] lookup(double* address) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    public partial struct handle
    {
        [global::Quire.Mirror.MirrorStub]
        public handle(global::System.Runtime.InteropServices.GCHandle value) =>
            throw global::Quire.Mirror.MirrorStub.NotImplemented();
    }
}
