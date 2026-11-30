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

struct pole_event_data;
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
    virtual long Activate(int mode) = 0;
    virtual long ActivatePrimary() = 0;
    virtual void slot20() = 0;
    virtual void slot21() = 0;
    virtual bool SetExtent(int* extent) = 0;
    virtual void slot23() = 0;
    virtual void slot24() = 0;
    virtual void slot25() = 0;
    virtual void slot26() = 0;
    virtual void slot27() = 0;
    virtual void GetExtent(int* extent) = 0;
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
    virtual void slot41() = 0;
    virtual void SetEventCallback(POleEventCallback callback, void* data1, void* data2) = 0;
    virtual void slot43() = 0;
    virtual void slot44() = 0;
    virtual void slot45() = 0;
    virtual void slot46() = 0;
    virtual bool UpdateStorage() = 0;
    virtual long Run() = 0;
    virtual bool Save(wchar_t* filename, wchar_t** excludeElementsNames, unsigned __int64 count) = 0;
    virtual void SetOleContainerPath(wchar_t const* containerPath) = 0;
};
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
        static Object^ GetOleObject(POleSite* site, bool forceRun, bool finalReleaseComObject)
        {
            Object^ oleObject = nullptr;
            if (site != nullptr)
            {
                if (forceRun)
                {
                    site->Run();
                }
                IOleObject* oleObjectPointer = nullptr;
                if (site->GetOleObject(&oleObjectPointer))
                {
                    oleObject = Marshal::GetObjectForIUnknown(IntPtr(oleObjectPointer));
                    oleObjectPointer->Release();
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
            if (_pSite != nullptr)
            {
                try
                {
                    PtcOleInteropHelper::GetOleObject(_pSite, false, true);
                    _pSite->Destroy();
                    _pSite = nullptr;
                }
                catch (Exception^)
                {
                }
                catch (...)
                {
                }
            }
        }
    };

    [Quire::Mirror::MirrorOfAttribute("PtcOleInterop.OleSite, Ptc.OleInterop")]
    public ref class OleSite : Quire::OLE::IOleSiteManager
    {
    private:
        [Runtime::InteropServices::UnmanagedFunctionPointer(Runtime::InteropServices::CallingConvention::Cdecl)]
        [Quire::Mirror::MirrorOfAttribute("PtcOleInterop.OleSite+POleEventDelegate, Ptc.OleInterop")]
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
        int OnPOleEvent(pole_event_data* eventData, void* data1, void* data2)
        {
            POleWrapperEvent eventId = static_cast<POleWrapperEvent>(*reinterpret_cast<int*>(eventData));
            OleEventArgs^ eventArgs = gcnew OleEventArgs();
            if (_onOleEvent != nullptr)
            {
                _onOleEvent(eventId, eventArgs);
            }
            if (eventArgs->Handled)
            {
                GC::KeepAlive(this);
                return 0;
            }
            switch (eventId)
            {
            case POleWrapperEvent::POLE_EVENT_SAVE:
                if (_saved != nullptr) _saved();
                break;
            case POleWrapperEvent::POLE_EVENT_SHOW:
                IsEditing = true;
                if (_shown != nullptr) _shown();
                break;
            case POleWrapperEvent::POLE_EVENT_HIDE:
                IsEditing = false;
                if (_hidden != nullptr) _hidden();
                break;
            case POleWrapperEvent::POLE_EVENT_VIEW_CHANGED:
                if (_viewChanged != nullptr) _viewChanged();
                break;
            case POleWrapperEvent::POLE_EVENT_CLOSE:
                IsEditing = false;
                if (_closed != nullptr) _closed();
                break;
            case POleWrapperEvent::POLE_EVENT_DATA_CHANGE:
                if (_dataChanged != nullptr) _dataChanged();
                break;
            }
            GC::KeepAlive(this);
            return 0;
        }
        void Initialize()
        {
            if (_pSite != nullptr)
            {
                _OnPOleEventCB = gcnew POleEventDelegate(this, &OleSite::OnPOleEvent);
                IntPtr callback = Marshal::GetFunctionPointerForDelegate(_OnPOleEventCB);
                _pSite->SetEventCallback(static_cast<POleEventCallback>(callback.ToPointer()), nullptr, nullptr);
                _pSiteDestructor = gcnew PSiteDestructor(_pSite);
                _dispatcher = System::Windows::Threading::Dispatcher::CurrentDispatcher;
            }
            GC::KeepAlive(this);
        }
        [Quire::Mirror::MirrorStubAttribute] HBITMAP__* CreateHBitmapForDC(System::Windows::Int32Rect newRect, HDC__* hdc) { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"CreateHBitmapForDC")); }
        Quire::OLE::OleResult ConvertOleResult(long hr)
        {
            if (hr == -2147221014) return Quire::OLE::OleResult::CantOpenFile;
            if (hr == -2147287038) return Quire::OLE::OleResult::MissingData;
            if (hr == -2147221164) return Quire::OLE::OleResult::AppNotRegistered;
            return hr < 0 ? Quire::OLE::OleResult::UnknownFailure : Quire::OLE::OleResult::Success;
        }
        void PrepareArrayOfStrings(array<String^>^ values, int count, wchar_t**% strings, array<IntPtr>^% pointers)
        {
            strings = new wchar_t*[count];
            pointers = gcnew array<IntPtr>(count);
            int i = 0;
            if (0 < count)
            {
                do
                {
                    IntPtr value = Marshal::StringToHGlobalUni(values[i]);
                    pointers[i] = value;
                    strings[i] = static_cast<wchar_t*>(value.ToPointer());
                    i++;
                }
                while (i < count);
            }
            GC::KeepAlive(this);
        }
        [Quire::Mirror::MirrorStubAttribute] void GuidToClsId(Guid% guid, _GUID% clsId) { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"GuidToClsId")); }

    public:
        OleSite()
        {
            _isEditing = false;
            _id = NextId;
            NextId++;
            if (_id % 100 == 0)
            {
                List<WeakReference^>^ aliveInstances = gcnew List<WeakReference^>();
                List<WeakReference^>::Enumerator enumerator = _instances->GetEnumerator();
                if (enumerator.MoveNext())
                {
                    do
                    {
                        WeakReference^ instance = enumerator.Current;
                        if (instance->IsAlive)
                        {
                            aliveInstances->Add(instance);
                        }
                    }
                    while (enumerator.MoveNext());
                }
                _instances->Clear();
                _instances = aliveInstances;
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
                if (_isEditing != value)
                {
                    _isEditing = value;
                    if (value)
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
        }

        virtual property bool IsOutOfPlaceActive
        {
            bool get()
            {
                Run();
                if (IsRunning && _pSite->GetActivationState() > 0)
                {
                    return true;
                }
                return IsEditing;
            }
        }

        virtual property bool IsInPlaceActive
        {
            bool get()
            {
                Run();
                bool active = IsRunning && _pSite->GetActivationState() == -1;
                GC::KeepAlive(this);
                return active;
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
                wchar_t buffer[260];
                String^ value = nullptr;
                POleSite* site = _pSite;
                if (site != nullptr)
                {
                    site->GetProgId(buffer);
                    value = Marshal::PtrToStringUni(IntPtr(buffer));
                }
                String^ result = String::IsNullOrEmpty(value) ? nullptr : value;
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

        [Quire::Mirror::MirrorStubAttribute] virtual bool CreateSiteWithDialog(IntPtr hwndPtr, String^ dlgTitle, String^ oleContainerPath, [Runtime::InteropServices::Out] bool% isNew, [Runtime::InteropServices::Out] bool% isLink, [Runtime::InteropServices::Out] bool% isCancelled) { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"CreateSiteWithDialog")); }
        [Quire::Mirror::MirrorStubAttribute] virtual bool CreateSiteFromFile(String^ filePath, bool link, String^ oleContainerPath) { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"CreateSiteFromFile")); }
        [Quire::Mirror::MirrorStubAttribute] virtual bool CreateSiteFromProgID(String^ progID, String^ oleContainerPath) { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"CreateSiteFromProgID")); }
        virtual bool Save(String^ filename, array<String^>^ excludeElementsNames)
        {
            IntPtr fileName = Marshal::StringToHGlobalUni(filename);
            int count = 0;
            wchar_t** strings = nullptr;
            array<IntPtr>^ pointers = nullptr;
            if (excludeElementsNames != nullptr)
            {
                count = excludeElementsNames->Length;
                if (count > 0)
                {
                    PrepareArrayOfStrings(excludeElementsNames, count, strings, pointers);
                }
            }
            POleSite* site = _pSite;
            bool result = site->Save(static_cast<wchar_t*>(fileName.ToPointer()), strings, count);
            Marshal::FreeHGlobal(fileName);
            if (count > 0)
            {
                int index = 0;
                do
                {
                    Marshal::FreeHGlobal(pointers[index]);
                    index++;
                }
                while (index < pointers->Length);
                delete[] strings;
            }
            GC::KeepAlive(this);
            return result;
        }
        virtual bool UpdateStorage()
        {
            POleSite* site = _pSite;
            bool result = site->UpdateStorage();
            GC::KeepAlive(this);
            return result;
        }
        [Quire::Mirror::MirrorStubAttribute] virtual bool Load(String^ filename, Dictionary<Guid, Guid>^ guidsConversionDict) { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"Load")); }
        virtual void SetHostNames(String^ appName, String^ objName)
        {
            IntPtr applicationName = Marshal::StringToHGlobalUni(appName);
            IntPtr objectName = Marshal::StringToHGlobalUni(objName);
            POleSite* site = _pSite;
            site->SetHostNames(static_cast<wchar_t const*>(applicationName.ToPointer()), static_cast<wchar_t const*>(objectName.ToPointer()));
            Marshal::FreeHGlobal(applicationName);
            Marshal::FreeHGlobal(objectName);
            GC::KeepAlive(this);
        }
        virtual bool SetExtent(int width, int height)
        {
            Run();
            int extent[2] = { width, height };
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
            bool result = site->Activate(1) == 0;
            GC::KeepAlive(this);
            return result;
        }
        virtual bool ActivateOutOfPlace()
        {
            POleSite* site = _pSite;
            bool result = site->Activate(0) == 0;
            if (result)
            {
                IsEditing = true;
            }
            return result;
        }
        virtual bool ActivatePrimary()
        {
            POleSite* site = _pSite;
            bool result = site->ActivatePrimary() == 0;
            GC::KeepAlive(this);
            return result;
        }
        virtual void Deactivate()
        {
            POleSite* site = _pSite;
            site->Deactivate();
            IsEditing = false;
        }
        virtual Quire::OLE::OleResult Run()
        {
            long hr = -2147467259;
            if (_pSite != nullptr)
            {
                if (!IsRunning)
                {
                    POleSite* site = _pSite;
                    hr = site->Run();
                }
                else
                {
                    hr = 0;
                }
            }
            GC::KeepAlive(this);
            return ConvertOleResult(hr);
        }
        [Quire::Mirror::MirrorStubAttribute] virtual IntPtr CreateHBitmap(System::Windows::Int32Rect newRect, IntPtr hwndPtr) { throw Quire::Mirror::MirrorStub::NotImplemented(gcnew String(L"OleInteropPort.cpp"), gcnew String(L"CreateHBitmap")); }
        virtual Object^ GetOleObject(bool forceRun)
        {
            Object^ oleObject = PtcOleInteropHelper::GetOleObject(_pSite, forceRun, false);
            GC::KeepAlive(this);
            return oleObject;
        }
        virtual Quire::OLE::OleResult UpdateLink()
        {
            long hr = -2147467259;
            IOleObject* oleObject = nullptr;
            POleSite* site = _pSite;
            if (site != nullptr && site->GetOleObject(&oleObject))
            {
                hr = oleObject->UpdateLink();
                oleObject->Release();
            }
            GC::KeepAlive(this);
            return ConvertOleResult(hr);
        }
        virtual void SetOleContainerPath(String^ containerPath)
        {
            IntPtr path = Marshal::StringToHGlobalUni(containerPath);
            if (_pSite != nullptr)
            {
                POleSite* site = _pSite;
                site->SetOleContainerPath(static_cast<wchar_t*>(path.ToPointer()));
            }
            Marshal::FreeHGlobal(path);
            GC::KeepAlive(this);
        }

        !OleSite()
        {
            ReleaseResources();
        }

        ~OleSite()
        {
            ReleaseResources();
        }
    };
}
