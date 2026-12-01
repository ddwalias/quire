using namespace System;
using namespace System::Collections::Generic;
using namespace System::Runtime::InteropServices;

struct IOleObject
{
    virtual void slot0() = 0;
    virtual void slot1() = 0;
    virtual unsigned long Release() = 0;
    virtual void slot3() = 0;
    virtual void slot4() = 0;
    virtual void slot5() = 0;
    virtual void slot6() = 0;
    virtual void slot7() = 0;
    virtual void slot8() = 0;
    virtual void slot9() = 0;
    virtual void slot10() = 0;
    virtual void slot11() = 0;
    virtual void slot12() = 0;
    virtual long UpdateLink() = 0;
};

#pragma warning(push)
#pragma warning(disable: 4324) // The Mathcad native record is padded to eight bytes.
struct alignas(8) pole_event_data
{
    int unused;
};
#pragma warning(pop)
using POleEventCallback = int(__cdecl*)(pole_event_data*, void*, void*);

struct POleSite
{
    virtual void slot0() = 0;
    virtual void Destroy() = 0;
    virtual void slot2() = 0;
    virtual void Deactivate() = 0;
    virtual void slot4() = 0;
    virtual void slot5() = 0;
    virtual void slot6() = 0;
    virtual void slot7() = 0;
    virtual bool GetOleObject(IOleObject** oleObject) = 0;
    virtual void slot9() = 0;
    virtual void slot10() = 0;
    virtual int GetActivationState() = 0;
    virtual int IsRunning() = 0;
    virtual void slot13() = 0;
    virtual void slot14() = 0;
    virtual void slot15() = 0;
    virtual void slot16() = 0;
    virtual void slot17() = 0;
    virtual int Activate(int mode) = 0;
    virtual int ActivatePrimary() = 0;
    virtual void slot20() = 0;
    virtual void slot21() = 0;
    virtual bool SetExtent(int* const extent) = 0;
    virtual void slot23() = 0;
    virtual void slot24() = 0;
    virtual void slot25() = 0;
    virtual void slot26() = 0;
    virtual void slot27() = 0;
    virtual void GetExtent(int* const extent) = 0;
    virtual void slot29() = 0;
    virtual void slot30() = 0;
    virtual void slot31() = 0;
    virtual void GetProgId(wchar_t* progId) = 0;
    virtual void slot33() = 0;
    virtual void slot34() = 0;
    virtual void slot35() = 0;
    virtual void slot36() = 0;
    virtual void slot37() = 0;
    virtual void slot38() = 0;
    virtual void SetHostNames(wchar_t const* appName, wchar_t const* objName) = 0;
    virtual void slot40() = 0;
    virtual void SetEventCallback(POleEventCallback callback, void* data1, void* data2) = 0;
    virtual void ClearEventCallback(POleEventCallback callback, void* data1, void* data2) = 0;
    virtual void slot43() = 0;
    virtual void slot44() = 0;
    virtual void slot45() = 0;
    virtual void slot46() = 0;
    virtual bool UpdateStorage() = 0;
    virtual long Run() = 0;
    virtual bool Save(wchar_t const* filename, wchar_t** excludeElementsNames, unsigned __int64 count) = 0;
    virtual void SetOleContainerPath(wchar_t const* containerPath) = 0;
};
struct POleBitmapHND_st
{
};
struct HDC__
{
    int unused;
};
struct HBITMAP__
{
    int unused;
};
struct _GUID
{
    unsigned long Data1;
    unsigned short Data2;
    unsigned short Data3;
    unsigned char Data4[8];
};
struct HWND__;

__declspec(dllimport) POleBitmapHND_st* __cdecl POleBitmapCreateHNDFromSite(HDC__* hdc, POleSite const* site, unsigned int width, unsigned int height, int flags);
__declspec(dllimport) HBITMAP__* __cdecl POleBitmapGetHBitmap(POleBitmapHND_st* bitmap);
extern "C" __declspec(dllimport) void __cdecl POleBitmapDisposeHND(POleBitmapHND_st* bitmap);
__declspec(dllimport) POleSite* __cdecl POleCreateSiteFromOleFileWFlag(wchar_t const* filename, int flags, wchar_t const* containerPath, _GUID* clsIds, _GUID* oleClsIds, unsigned __int64 count);
extern "C" __declspec(dllimport) HDC__* __stdcall GetDC(HWND__* window);
extern "C" __declspec(dllimport) int __stdcall ReleaseDC(HWND__* window, HDC__* dc);

namespace Quire
{
namespace PtcOleInterop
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
        static Object^ GetOleObject(POleSite* site, bool forceRun, bool finalReleaseComObject)
        {
            Object^ oleObject = nullptr;
            if (site != nullptr)
            {
                if (forceRun)
                {
                    site->Run();
                }

                IOleObject* nativeOleObject = nullptr;
                if (site->GetOleObject(&nativeOleObject))
                {
                    oleObject = Marshal::GetObjectForIUnknown(IntPtr(nativeOleObject));
                    nativeOleObject->Release();
                    if (finalReleaseComObject && oleObject != nullptr)
                    {
                        Marshal::FinalReleaseComObject(oleObject);
                        oleObject = nullptr;
                    }
                }
            }

            return oleObject;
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

        void Release()
        {
            if (_pSite == nullptr)
            {
                return;
            }

            try
            {
                Object^ oleObject = PtcOleInteropHelper::GetOleObject(_pSite, false, true);
                (void)oleObject;
                POleSite* site = _pSite;
                site->Destroy();
                _pSite = nullptr;
            }
            catch (Exception^)
            {
            }
            catch (...)
            {
            }
        }
    };

    [Quire::Mirror::MirrorOfAttribute("PtcOleInterop.OleSite, Ptc.OleInterop")]
    public ref class OleSite : Quire::OLE::IOleSiteManager
    {
    private:
        static List<WeakReference^>^ _instances;
        static int _flags;
        static int NextId;
        int _id;
        bool _isEditing;
        POleSite* _pSite;
        POleBitmapHND_st* _pole_img_hnd;
        System::Windows::Threading::Dispatcher^ _dispatcher;
        PSiteDestructor^ _pSiteDestructor;
        [Quire::Mirror::MirrorOfAttribute("PtcOleInterop.OleSite+POleEventDelegate, Ptc.OleInterop")]
        delegate int POleEventDelegate(pole_event_data* eventData, void* data1, void* data2);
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

        [Quire::Mirror::MirrorStubAttribute]
        [Quire::Mirror::MirrorBlockedAttribute("Four cctor/field forms tried: declared initializer fields reorder `_flags` first; explicit mutable-field cctor has only the missing IsConst modifier; const initializer plus const_cast adds a duplicate 7 assignment; const_cast without an initializer fails C++/CLI. Reports release-il-e3a6ee95b57e, release-il-oleinterop-9-cctor-explicit, -cctor-constcast, release-il-a60ff81a53ff")]
        static OleSite()
        {
            throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"OleSite::.cctor"));
        }

        __declspec(noinline) HBITMAP__* CreateHBitmapForDC(System::Windows::Int32Rect newRect, HDC__* hdc)
        {
            int width = newRect.Width;
            int height = newRect.Height;
            POleBitmapHND_st* oldBitmap = _pole_img_hnd;
            if (oldBitmap != nullptr)
            {
                POleBitmapDisposeHND(oldBitmap);
                _pole_img_hnd = nullptr;
            }

            POleBitmapHND_st* bitmap = POleBitmapCreateHNDFromSite(hdc, _pSite, static_cast<unsigned int>(width), static_cast<unsigned int>(height), 0);
            _pole_img_hnd = bitmap;
            if (bitmap != nullptr)
            {
                HBITMAP__* handle = POleBitmapGetHBitmap(bitmap);
                GC::KeepAlive(this);
                return handle;
            }

            GC::KeepAlive(this);
            return nullptr;
        }

        [Quire::Mirror::MirrorStubAttribute]
        [Quire::Mirror::MirrorBlockedAttribute("Body matches Mathcad's calli order only with the optimize pragma off (/O2 spills the calli target into an int64 local); the pragma off then zero-initializes the handle local for noArguments at entry, which Mathcad does not do.")]
        __declspec(noinline) void ReleaseResources();
        [Quire::Mirror::MirrorStubAttribute]
        [Quire::Mirror::MirrorBlockedAttribute("OnPOleEvent placeholder kept in Mathcad order so Initialize can bind its delegate.")]
        int OnPOleEvent(pole_event_data* eventData, void* data1, void* data2)
        {
            throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"OnPOleEvent"));
        }
        [Quire::Mirror::MirrorStubAttribute]
        [Quire::Mirror::MirrorBlockedAttribute("Body is the named-local form. Under /O2 C++/CLI spills the vtable target; with the optimize pragma off the spill is gone but the delegate handle local is zero-initialized at entry, which Mathcad does not do.")]
        void Initialize();
        Quire::OLE::OleResult ConvertOleResult(long hr)
        {
            Quire::OLE::OleResult result;
            if (hr == -2147221014)
            {
                result = Quire::OLE::OleResult::CantOpenFile;
            }
            else if (hr == -2147287038)
            {
                result = Quire::OLE::OleResult::MissingData;
            }
            else if (hr == -2147221164)
            {
                result = Quire::OLE::OleResult::AppNotRegistered;
            }
            else
            {
                result = static_cast<Quire::OLE::OleResult>(hr < 0);
            }
            return result;
        }
        [Quire::Mirror::MirrorStubAttribute]
        [Quire::Mirror::MirrorBlockedAttribute("Release IL matches for new wchar_t*[count], but generated <Module>::new[] is 68 bytes versus Mathcad's 60 after source-shape and switch probes")]
        __declspec(noinline) void PrepareArrayOfStrings(array<String^>^ values, int count, wchar_t**% strings, array<IntPtr>^% pointers)
        {
            throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"PrepareArrayOfStrings"));
        }
        void GuidToClsId(Guid% guid, _GUID% clsId)
        {
            array<Byte>^ bytes = guid.ToByteArray();
            pin_ptr<Byte> pinnedData = &bytes[0];
            Byte* data = pinnedData;
            *reinterpret_cast<int*>(&clsId) = *reinterpret_cast<int*>(data);
            data += 4;
            *reinterpret_cast<unsigned short*>(reinterpret_cast<Byte*>(&clsId) + 4) = *reinterpret_cast<unsigned short*>(data);
            data += 2;
            *reinterpret_cast<unsigned short*>(reinterpret_cast<Byte*>(&clsId) + 6) = *reinterpret_cast<unsigned short*>(data);
            data += 2;
            *(reinterpret_cast<Byte*>(&clsId) + 8) = *data;
            *(reinterpret_cast<Byte*>(&clsId) + 9) = *(data + 1);
            *(reinterpret_cast<Byte*>(&clsId) + 10) = *(data + 2);
            *(reinterpret_cast<Byte*>(&clsId) + 11) = *(data + 3);
            *(reinterpret_cast<Byte*>(&clsId) + 12) = *(data + 4);
            *(reinterpret_cast<Byte*>(&clsId) + 13) = *(data + 5);
            *(reinterpret_cast<Byte*>(&clsId) + 14) = *(data + 6);
            *(reinterpret_cast<Byte*>(&clsId) + 15) = *(data + 7);
            GC::KeepAlive(this);
        }

    public:
        OleSite()
        {
            _isEditing = false;
            _id = NextId;
            NextId++;
            if ((_id % 100) == 0)
            {
                List<WeakReference^>^ liveInstances = gcnew List<WeakReference^>();
                List<WeakReference^>::Enumerator enumerator = _instances->GetEnumerator();
                if (enumerator.MoveNext())
                {
                    do
                    {
                        WeakReference^ instance = enumerator.Current;
                        if (instance->IsAlive)
                        {
                            liveInstances->Add(instance);
                        }
                    }
                    while (enumerator.MoveNext());
                }
                _instances->Clear();
                _instances = liveInstances;
            }

            _instances->Add(gcnew WeakReference(this));
            _pSite = nullptr;
            _pole_img_hnd = nullptr;
        }

        static void DisposeInstances()
        {
            int index = 0;
            while (index < _instances->Count)
            {
                OleSite^ instance = safe_cast<OleSite^>(_instances[index]->Target);
                if (instance != nullptr)
                {
                    delete instance;
                }
                index++;
            }
            _instances->Clear();
        }

        virtual property bool IsEditing
        {
            bool get() { return _isEditing; }
            void set(bool value)
            {
                if (_isEditing == value)
                {
                    return;
                }

                _isEditing = value;
                // The explicit comparison preserves Mathcad's ldc.i4.1/bne.un branch shape.
                if (value == true)
                {
                    if (_editingStarted != nullptr)
                    {
                        _editingStarted();
                    }
                }
                else if (_editingEnded != nullptr)
                {
                    _editingEnded();
                }

                GC::KeepAlive(this);
            }
        }

        virtual property bool IsOutOfPlaceActive
        {
            [Quire::Mirror::MirrorStubAttribute]
            [Quire::Mirror::MirrorBlockedAttribute("Named bool-local form with a short-circuit IsRunning/state branch and IsEditing fallback uses ble.s and a callvirt IsEditing where Mathcad uses bgt.s and a 31-entry body; the earlier forms gave 30 and 35 entries.")]
            bool get()
            {
                throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"IsOutOfPlaceActive.get"));
            }
        }

        virtual property bool IsInPlaceActive
        {
            [Quire::Mirror::MirrorStubAttribute]
            [Quire::Mirror::MirrorBlockedAttribute("Named int-local form: the return compiles to a != 0 compare and the local is initialized before Run's IsRunning branch. Bool-local form: ceq/conv.u1 into a bool local. Mathcad uses an int32 local, bne.un branch and a conv.u1 return.")]
            bool get()
            {
                throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"IsInPlaceActive.get"));
            }
        }

        virtual property bool IsRunning
        {
            bool get()
            {
                POleSite* site = _pSite;
                bool running = site != nullptr && site->IsRunning() != 0;
                GC::KeepAlive(this);
                return running;
            }
        }

        virtual property bool SiteCreated
        {
            bool get() { return _pSite != nullptr; }
        }

        virtual property String^ ProgId
        {
            String^ get()
            {
                String^ text = nullptr;
                POleSite* site = _pSite;
                if (site != nullptr)
                {
                    wchar_t progId[260];
                    site->GetProgId(progId);
                    IntPtr pointer(progId);
                    text = Marshal::PtrToStringUni(pointer);
                }

                String^ result = String::IsNullOrEmpty(text) ? nullptr : text;
                GC::KeepAlive(this);
                return result;
            }
        }

        virtual event Action^ EditingEnded
        {
            void add(Action^ value) { _editingEnded = safe_cast<Action^>(Delegate::Combine(_editingEnded, value)); GC::KeepAlive(this); }
            void remove(Action^ value) { _editingEnded = safe_cast<Action^>(Delegate::Remove(_editingEnded, value)); GC::KeepAlive(this); }
        }
        virtual event Action^ EditingStarted
        {
            void add(Action^ value) { _editingStarted = safe_cast<Action^>(Delegate::Combine(_editingStarted, value)); GC::KeepAlive(this); }
            void remove(Action^ value) { _editingStarted = safe_cast<Action^>(Delegate::Remove(_editingStarted, value)); GC::KeepAlive(this); }
        }
        virtual event Action^ DataChanged
        {
            void add(Action^ value) { _dataChanged = safe_cast<Action^>(Delegate::Combine(_dataChanged, value)); GC::KeepAlive(this); }
            void remove(Action^ value) { _dataChanged = safe_cast<Action^>(Delegate::Remove(_dataChanged, value)); GC::KeepAlive(this); }
        }
        virtual event Action^ Closed
        {
            void add(Action^ value) { _closed = safe_cast<Action^>(Delegate::Combine(_closed, value)); GC::KeepAlive(this); }
            void remove(Action^ value) { _closed = safe_cast<Action^>(Delegate::Remove(_closed, value)); GC::KeepAlive(this); }
        }
        virtual event Action^ ViewChanged
        {
            void add(Action^ value) { _viewChanged = safe_cast<Action^>(Delegate::Combine(_viewChanged, value)); GC::KeepAlive(this); }
            void remove(Action^ value) { _viewChanged = safe_cast<Action^>(Delegate::Remove(_viewChanged, value)); GC::KeepAlive(this); }
        }
        virtual event Action^ Saved
        {
            void add(Action^ value) { _saved = safe_cast<Action^>(Delegate::Combine(_saved, value)); GC::KeepAlive(this); }
            void remove(Action^ value) { _saved = safe_cast<Action^>(Delegate::Remove(_saved, value)); GC::KeepAlive(this); }
        }
        virtual event Action^ Hidden
        {
            void add(Action^ value) { _hidden = safe_cast<Action^>(Delegate::Combine(_hidden, value)); GC::KeepAlive(this); }
            void remove(Action^ value) { _hidden = safe_cast<Action^>(Delegate::Remove(_hidden, value)); GC::KeepAlive(this); }
        }
        virtual event Action^ Shown
        {
            void add(Action^ value) { _shown = safe_cast<Action^>(Delegate::Combine(_shown, value)); GC::KeepAlive(this); }
            void remove(Action^ value) { _shown = safe_cast<Action^>(Delegate::Remove(_shown, value)); GC::KeepAlive(this); }
        }
        event OleEventDelegate^ OleEvent
        {
            void add(OleEventDelegate^ value) { _onOleEvent = safe_cast<OleEventDelegate^>(Delegate::Combine(_onOleEvent, value)); GC::KeepAlive(this); }
            void remove(OleEventDelegate^ value) { _onOleEvent = safe_cast<OleEventDelegate^>(Delegate::Remove(_onOleEvent, value)); GC::KeepAlive(this); }
        }

        [Quire::Mirror::MirrorStubAttribute]
        [Quire::Mirror::MirrorBlockedAttribute("Three `_flags` declarations tried: static int loses IsConst, static const inlines 7, and explicit modopt declaration fails C3646; reports release-il-oleinterop-7-create-site-retry, -const, -modopt")]
        virtual bool CreateSiteWithDialog(IntPtr hwndPtr, String^ dlgTitle, String^ oleContainerPath, [Runtime::InteropServices::Out] bool% isNew, [Runtime::InteropServices::Out] bool% isLink, [Runtime::InteropServices::Out] bool% isCancelled) { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"CreateSiteWithDialog")); }
        [Quire::Mirror::MirrorStubAttribute]
        [Quire::Mirror::MirrorBlockedAttribute("Three `_flags` declarations tried: static int loses IsConst, static const inlines 7, and explicit modopt declaration fails C3646; reports release-il-oleinterop-7-create-site-retry, -const, -modopt")]
        virtual bool CreateSiteFromFile(String^ filePath, bool link, String^ oleContainerPath) { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"CreateSiteFromFile")); }
        [Quire::Mirror::MirrorStubAttribute]
        [Quire::Mirror::MirrorBlockedAttribute("Three `_flags` declarations tried: static int loses IsConst, static const inlines 7, and explicit modopt declaration fails C3646; reports release-il-oleinterop-7-create-site-retry, -const, -modopt")]
        virtual bool CreateSiteFromProgID(String^ progID, String^ oleContainerPath) { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"CreateSiteFromProgID")); }
        [Quire::Mirror::MirrorStubAttribute]
        [Quire::Mirror::MirrorBlockedAttribute("Three Save source shapes tried: idiomatic locals (88 vs 84 IL), Mathcad local declaration order (90 vs 84), and inline native vtable call (87 vs 84); call-site local ordering still differs and PrepareArrayOfStrings remains blocked. Reports release-il-oleinterop-9-save-attempt1.json, -attempt2.json, -attempt3.json")]
        virtual bool Save(String^ filename, array<String^>^ excludeElementsNames) { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"Save")); }
        virtual bool UpdateStorage()
        {
            POleSite* site = _pSite;
            bool result = site->UpdateStorage();
            GC::KeepAlive(this);
            return result;
        }
        [Quire::Mirror::MirrorStubAttribute]
        [Quire::Mirror::MirrorBlockedAttribute("Three Load source shapes tried: native new _GUID[count] (generated new[] body 68 vs 60; Load 124 vs 133 IL), explicit operator new[] (same native helper mismatch), and pinned managed Guid arrays (122 vs 133; enumerator moves ahead of allocation). `_flags` IsConst and blocked Initialize remain additional IL differences. Reports release-il-oleinterop-9-load-attempt1c.json, -attempt2.json, and -attempt3.json")]
        virtual bool Load(String^ filename, Dictionary<Guid, Guid>^ guidsConversionDict) { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"Load")); }
        virtual void SetHostNames(String^ appName, String^ objName);
        virtual bool SetExtent(int width, int height)
        {
            Run();
            int extent[2];
            extent[0] = width;
            extent[1] = height;
            POleSite* site = _pSite;
            bool result = site->SetExtent(extent);
            GC::KeepAlive(this);
            return result;
        }
        virtual void GetExtent([Runtime::InteropServices::Out] int% width, [Runtime::InteropServices::Out] int% height)
        {
            Run();
            POleSite* site = _pSite;
            int extent[2];
            site->GetExtent(extent);
            width = extent[0];
            height = extent[1];
            GC::KeepAlive(this);
        }
        virtual bool ActivateInPlace()
        {
            POleSite* site = _pSite;
            bool activated = site->Activate(1) == 0;
            GC::KeepAlive(this);
            return activated;
        }
        virtual bool ActivateOutOfPlace()
        {
            POleSite* site = _pSite;
            bool activated = site->Activate(0) == 0;
            if (activated)
            {
                IsEditing = true;
            }
            return activated;
        }
        virtual bool ActivatePrimary()
        {
            POleSite* site = _pSite;
            bool activated = site->ActivatePrimary() == 0;
            GC::KeepAlive(this);
            return activated;
        }
        virtual void Deactivate()
        {
            POleSite* site = _pSite;
            site->Deactivate();
            IsEditing = false;
        }
        virtual Quire::OLE::OleResult Run()
        {
            long result = -2147467259;
            if (_pSite != nullptr)
            {
                if (!IsRunning)
                {
                    POleSite* site = _pSite;
                    result = site->Run();
                }
                else
                {
                    result = 0;
                }
            }

            GC::KeepAlive(this);

            Quire::OLE::OleResult oleResult;
            if (result == -2147221014)
            {
                oleResult = Quire::OLE::OleResult::CantOpenFile;
            }
            else if (result == -2147287038)
            {
                oleResult = Quire::OLE::OleResult::MissingData;
            }
            else if (result == -2147221164)
            {
                oleResult = Quire::OLE::OleResult::AppNotRegistered;
            }
            else
            {
                oleResult = static_cast<Quire::OLE::OleResult>(result < 0);
            }
            return oleResult;
        }
        virtual IntPtr CreateHBitmap(System::Windows::Int32Rect newRect, IntPtr hwndPtr)
        {
            HWND__* hwnd = static_cast<HWND__*>(hwndPtr.ToPointer());
            HDC__* dc = GetDC(hwnd);
            HBITMAP__* bitmap = CreateHBitmapForDC(newRect, dc);
            ReleaseDC(hwnd, dc);
            IntPtr result = bitmap == nullptr ? IntPtr::Zero : IntPtr(bitmap);
            GC::KeepAlive(this);
            return result;
        }
        virtual Object^ GetOleObject(bool forceRun)
        {
            Object^ oleObject = PtcOleInteropHelper::GetOleObject(_pSite, forceRun, false);
            GC::KeepAlive(this);
            return oleObject;
        }
        virtual Quire::OLE::OleResult UpdateLink()
        {
            long result = -2147467259;
            IOleObject* oleObject = nullptr;
            POleSite* site = _pSite;
            if (site != nullptr && site->GetOleObject(&oleObject))
            {
                IOleObject* updateSite = oleObject;
                result = updateSite->UpdateLink();
                IOleObject* releaseSite = oleObject;
                releaseSite->Release();
            }

            GC::KeepAlive(this);

            Quire::OLE::OleResult oleResult;
            if (result == -2147221014)
            {
                oleResult = Quire::OLE::OleResult::CantOpenFile;
            }
            else if (result == -2147287038)
            {
                oleResult = Quire::OLE::OleResult::MissingData;
            }
            else if (result == -2147221164)
            {
                oleResult = Quire::OLE::OleResult::AppNotRegistered;
            }
            else
            {
                oleResult = static_cast<Quire::OLE::OleResult>(result < 0);
            }
            return oleResult;
        }
        virtual void SetOleContainerPath(String^ containerPath);

        !OleSite()
        {
            ReleaseResources();
        }

        ~OleSite()
        {
            GC::SuppressFinalize(this);
            ReleaseResources();
        }
    };

    #pragma optimize("", off) // Mathcad loads each calli target after its arguments; /O2 spills it into an int64 local.
    void OleSite::ReleaseResources()
    {
        if (_pSite != nullptr)
        {
            IntPtr callbackPointer = Marshal::GetFunctionPointerForDelegate(_OnPOleEventCB);
            POleSite* site = _pSite;
            site->ClearEventCallback(static_cast<POleEventCallback>(callbackPointer.ToPointer()), nullptr, nullptr);
            _pSite = nullptr;
            if (_dispatcher->CheckAccess())
            {
                _pSiteDestructor->Release();
            }
            else
            {
                array<Object^>^ noArguments;
                noArguments = gcnew array<Object^>(0);
                _dispatcher->BeginInvoke(gcnew Action(_pSiteDestructor, &PSiteDestructor::Release), noArguments);
            }
        }

        POleBitmapHND_st* bitmap = _pole_img_hnd;
        if (bitmap != nullptr)
        {
            POleBitmapDisposeHND(bitmap);
            _pole_img_hnd = nullptr;
        }
    }

    void OleSite::Initialize()
    {
        if (_pSite != nullptr)
        {
            POleEventDelegate^ const eventCallback = gcnew POleEventDelegate(this, &OleSite::OnPOleEvent);
            _OnPOleEventCB = eventCallback;
            IntPtr callbackPointer = Marshal::GetFunctionPointerForDelegate(eventCallback);
            POleSite* site = _pSite;
            site->SetEventCallback(static_cast<POleEventCallback>(callbackPointer.ToPointer()), nullptr, nullptr);
            _pSiteDestructor = gcnew PSiteDestructor(_pSite);
            _dispatcher = System::Windows::Threading::Dispatcher::CurrentDispatcher;
        }

        GC::KeepAlive(this);
    }

    void OleSite::SetHostNames(String^ appName, String^ objName)
    {
        IntPtr appNamePointer = Marshal::StringToHGlobalUni(appName);
        IntPtr objNamePointer = Marshal::StringToHGlobalUni(objName);
        POleSite* site = _pSite;
        site->SetHostNames(static_cast<wchar_t const*>(appNamePointer.ToPointer()), static_cast<wchar_t const*>(objNamePointer.ToPointer()));
        Marshal::FreeHGlobal(appNamePointer);
        Marshal::FreeHGlobal(objNamePointer);
        GC::KeepAlive(this);
    }

    void OleSite::SetOleContainerPath(String^ containerPath)
    {
        IntPtr containerPointer = Marshal::StringToHGlobalUni(containerPath);
        if (_pSite != nullptr)
        {
            POleSite* site = _pSite;
            site->SetOleContainerPath(static_cast<wchar_t const*>(containerPointer.ToPointer()));
        }

        Marshal::FreeHGlobal(containerPointer);
        GC::KeepAlive(this);
    }
    #pragma optimize("", on)

}
}
