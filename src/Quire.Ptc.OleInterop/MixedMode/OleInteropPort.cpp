using namespace System;
using namespace System::Collections::Generic;
using namespace System::Runtime::InteropServices;

struct POleSite
{
    void** vtable;
};

struct IOleObject;
struct pole_event_data;
struct POleBitmapHND_st;
struct HDC__;
struct HBITMAP__;
struct _GUID;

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

    [Quire::Mirror::MirrorOfAttribute("PtcOleInterop.OleSite, Ptc.OleInterop")]
    public ref class OleSite : Quire::OLE::IOleSiteManager
    {
    private:
        [Runtime::InteropServices::UnmanagedFunctionPointer(Runtime::InteropServices::CallingConvention::Cdecl)]
        delegate int POleEventDelegate(pole_event_data* eventData, void* data1, void* data2);

        static List<WeakReference^>^ _instances = gcnew List<WeakReference^>();
        static int _flags = 7;
        static int NextId = 0;
        int _id;
        bool _isEditing;
        POleSite* _pSite;
        POleBitmapHND_st* _pole_img_hnd;
        System::Windows::Threading::Dispatcher^ _dispatcher;
        PSiteDestructor^ _pSiteDestructor;
        POleEventDelegate^ _OnPOleEventCB;
        OleEventDelegate^ _onOleEvent;
        Action^ _shown;
        Action^ _hidden;
        Action^ _saved;
        Action^ _viewChanged;
        Action^ _closed;
        Action^ _dataChanged;
        Action^ _editingStarted;
        Action^ _editingEnded;

        [Quire::Mirror::MirrorStubAttribute] void ReleaseResources() { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"ReleaseResources")); }
        [Quire::Mirror::MirrorStubAttribute] int OnPOleEvent(pole_event_data* eventData, void* data1, void* data2) { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"OnPOleEvent")); }
        [Quire::Mirror::MirrorStubAttribute] void Initialize() { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"Initialize")); }
        [Quire::Mirror::MirrorStubAttribute] HBITMAP__* CreateHBitmapForDC(System::Windows::Int32Rect newRect, HDC__* hdc) { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"CreateHBitmapForDC")); }
        [Quire::Mirror::MirrorStubAttribute] Quire::OLE::OleResult ConvertOleResult(int hr) { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"ConvertOleResult")); }
        [Quire::Mirror::MirrorStubAttribute] void PrepareArrayOfStrings(array<String^>^ values, int count, char**% strings, array<IntPtr>^% pointers) { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"PrepareArrayOfStrings")); }
        [Quire::Mirror::MirrorStubAttribute] void GuidToClsId(Guid% guid, _GUID% clsId) { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"GuidToClsId")); }

    public:
        OleSite() : _id(NextId++), _isEditing(false), _pSite(nullptr), _pole_img_hnd(nullptr) {}

        [Quire::Mirror::MirrorStubAttribute]
        static void DisposeInstances()
        {
            throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"DisposeInstances"));
        }

        [Quire::Mirror::MirrorStubAttribute]
        virtual property bool IsEditing
        {
            bool get() { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"IsEditing.get")); }
            void set(bool value) { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"IsEditing.set")); }
        }

        [Quire::Mirror::MirrorStubAttribute]
        virtual property bool IsOutOfPlaceActive
        {
            bool get() { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"IsOutOfPlaceActive.get")); }
        }

        [Quire::Mirror::MirrorStubAttribute]
        virtual property bool IsInPlaceActive
        {
            bool get() { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"IsInPlaceActive.get")); }
        }

        [Quire::Mirror::MirrorStubAttribute]
        virtual property bool IsRunning
        {
            bool get() { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"IsRunning.get")); }
        }

        virtual property bool SiteCreated
        {
            bool get() { return _pSite != nullptr; }
        }

        [Quire::Mirror::MirrorStubAttribute] virtual property String^ ProgId
        {
            String^ get() { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"ProgId.get")); }
        }

        [Quire::Mirror::MirrorStubAttribute] virtual event Action^ EditingEnded;
        [Quire::Mirror::MirrorStubAttribute] virtual event Action^ EditingStarted;
        [Quire::Mirror::MirrorStubAttribute] virtual event Action^ DataChanged;
        [Quire::Mirror::MirrorStubAttribute] virtual event Action^ Closed;
        [Quire::Mirror::MirrorStubAttribute] virtual event Action^ ViewChanged;
        [Quire::Mirror::MirrorStubAttribute] virtual event Action^ Saved;
        [Quire::Mirror::MirrorStubAttribute] virtual event Action^ Hidden;
        [Quire::Mirror::MirrorStubAttribute] virtual event Action^ Shown;
        [Quire::Mirror::MirrorStubAttribute] event OleEventDelegate^ OleEvent;

        [Quire::Mirror::MirrorStubAttribute] virtual bool CreateSiteWithDialog(IntPtr hwndPtr, String^ dlgTitle, String^ oleContainerPath, [Runtime::InteropServices::Out] bool% isNew, [Runtime::InteropServices::Out] bool% isLink, [Runtime::InteropServices::Out] bool% isCancelled) { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"CreateSiteWithDialog")); }
        [Quire::Mirror::MirrorStubAttribute] virtual bool CreateSiteFromFile(String^ filePath, bool link, String^ oleContainerPath) { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"CreateSiteFromFile")); }
        [Quire::Mirror::MirrorStubAttribute] virtual bool CreateSiteFromProgID(String^ progID, String^ oleContainerPath) { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"CreateSiteFromProgID")); }
        [Quire::Mirror::MirrorStubAttribute] virtual bool Save(String^ filename, array<String^>^ excludeElementsNames) { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"Save")); }
        [Quire::Mirror::MirrorStubAttribute] virtual bool UpdateStorage() { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"UpdateStorage")); }
        [Quire::Mirror::MirrorStubAttribute] virtual bool Load(String^ filename, Dictionary<Guid, Guid>^ guidsConversionDict) { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"Load")); }
        [Quire::Mirror::MirrorStubAttribute] virtual void SetHostNames(String^ appName, String^ objName) { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"SetHostNames")); }
        [Quire::Mirror::MirrorStubAttribute] virtual bool SetExtent(int width, int height) { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"SetExtent")); }
        [Quire::Mirror::MirrorStubAttribute] virtual void GetExtent([Runtime::InteropServices::Out] int% width, [Runtime::InteropServices::Out] int% height) { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"GetExtent")); }
        [Quire::Mirror::MirrorStubAttribute] virtual bool ActivateInPlace() { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"ActivateInPlace")); }
        [Quire::Mirror::MirrorStubAttribute] virtual bool ActivateOutOfPlace() { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"ActivateOutOfPlace")); }
        [Quire::Mirror::MirrorStubAttribute] virtual bool ActivatePrimary() { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"ActivatePrimary")); }
        [Quire::Mirror::MirrorStubAttribute] virtual void Deactivate() { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"Deactivate")); }
        [Quire::Mirror::MirrorStubAttribute] virtual Quire::OLE::OleResult Run() { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"Run")); }
        [Quire::Mirror::MirrorStubAttribute] virtual IntPtr CreateHBitmap(System::Windows::Int32Rect newRect, IntPtr hwndPtr) { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"CreateHBitmap")); }
        virtual Object^ GetOleObject(bool forceRun)
        {
            Object^ oleObject = PtcOleInteropHelper::GetOleObject(_pSite, forceRun, false);
            GC::KeepAlive(this);
            return oleObject;
        }
        [Quire::Mirror::MirrorStubAttribute] virtual Quire::OLE::OleResult UpdateLink() { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"UpdateLink")); }
        virtual void SetOleContainerPath(String^ containerPath)
        {
            IntPtr path = Marshal::StringToHGlobalUni(containerPath);
            if (_pSite != nullptr)
            {
                reinterpret_cast<void(__cdecl*)(POleSite*, wchar_t*)>(_pSite->vtable[50])(_pSite, static_cast<wchar_t*>(path.ToPointer()));
            }
            Marshal::FreeHGlobal(path);
            GC::KeepAlive(this);
        }

        [Quire::Mirror::MirrorStubAttribute]
        !OleSite()
        {
        }

        [Quire::Mirror::MirrorStubAttribute]
        ~OleSite()
        {
        }
    };
}
