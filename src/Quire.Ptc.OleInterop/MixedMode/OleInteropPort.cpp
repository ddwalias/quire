using namespace System;
using namespace System::Runtime::InteropServices;

struct POleSite
{
    void** vtable;
};

struct IOleObject;

namespace Quire::PtcOleInterop
{
    [Quire::Mirror::MirrorOfAttribute("PtcOleInterop.OleEventArgs, Ptc.OleInterop")]
    public ref class OleEventArgs : EventArgs
    {
    public:
        bool Handled;
    };

    [Quire::Mirror::MirrorOfAttribute("PtcOleInterop.POleWrapperEvent, Ptc.OleInterop")]
    public enum class POleWrapperEvent
    {
        POLE_EVENT_EDIT = 0,
        POLE_EVENT_SAVE = 1,
        POLE_EVENT_SHOW = 2,
        POLE_EVENT_HIDE = 3,
        POLE_EVENT_DISP = 4,
        POLE_EVENT_MENU = 5,
        POLE_EVENT_SHOW_MESSAGE = 6,
        POLE_EVENT_MENU_SHOW = 7,
        POLE_EVENT_MENU_HIDE = 8,
        POLE_EVENT_VIEW_CHANGED = 9,
        POLE_EVENT_SITE_DELETED = 10,
        POLE_EVENT_CLOSE = 19,
        POLE_EVENT_DATA_CHANGE = 20,
        POLE_EVENT_RENAME = 21,
        POLE_EVENT_LINK_SRC_CHANGE = 22,
        POLE_EVENT_LAST = 11,
        POLE_EVENT_RESIZE_WINDOW = 12,
        POLE_EVENT_POSITION_WINDOW = 13,
        POLE_RESIZE_WINDOW_EVENT_MOVETO = 14,
        POLE_RESIZE_WINDOW_EVENT_MOVEBY = 15,
        POLE_RESIZE_WINDOW_EVENT_RESIZETO = 16,
        POLE_RESIZE_WINDOW_EVENT_RESIZEBY = 17
    };

    [Quire::Mirror::MirrorOfAttribute("PtcOleInterop.OleEventDelegate, Ptc.OleInterop")]
    public delegate void OleEventDelegate(POleWrapperEvent eventId, OleEventArgs^ eArgs);

    [Quire::Mirror::MirrorOfAttribute("PtcOleInterop.PtcOleInteropHelper, Ptc.OleInterop")]
    ref class PtcOleInteropHelper abstract sealed
    {
    public:
        [Quire::Mirror::MirrorStubAttribute]
        static Object^ GetOleObject(POleSite* site, bool forceRun, bool finalReleaseComObject)
        {
            (void)site;
            (void)forceRun;
            (void)finalReleaseComObject;
            throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"GetOleObject"));
        }
    };

    [Quire::Mirror::MirrorOfAttribute("PtcOleInterop.PSiteDestructor, Ptc.OleInterop")]
    public ref class PSiteDestructor
    {
    private:
        POleSite* _pSite;

    public:
        PSiteDestructor(POleSite* site)
        {
            _pSite = site;
        }

        [Quire::Mirror::MirrorStubAttribute]
        void Release()
        {
            throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"Release"));
        }
    };
}
