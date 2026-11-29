using namespace System;

namespace Quire::PtcOleInterop
{
    [Quire::Mirror::MirrorOfAttribute("PtcOleInterop.OleEventArgs, Ptc.OleInterop")]
    public ref class OleEventArgs : EventArgs
    {
    public:
        bool Handled;
    };
}
