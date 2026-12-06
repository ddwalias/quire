#pragma once

// The public contracts of iengine.dll. Mathcad's engine takes C++ `long` handles, which MSVC emits as int32 with the
// IsLong modopt; C++/CLI `long` reproduces that, and C# cannot (D19, D20, D32). Declarations only: an interface member
// has no body, so each declaration matches the original's abstract member directly.

#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#include <sdkddkver.h>
#if defined(_M_AMD64) && !defined(_AMD64_)
#define _AMD64_
#endif
#include <windef.h>

namespace Quire
{
    namespace Engine
    {
        [Quire::Mirror::MirrorOfAttribute("Engine.NodeStatus, iengine")]
        public enum class NodeStatus
        {
            NODE_INVALID = 0,
            NODE_COMPUTING = 1,
            NODE_NOT_COMPUTING = 2,
            NODE_READY = 3,
            NODE_TREATED_READY = 4,
        };

        [Quire::Mirror::MirrorOfAttribute("Engine.NodeType, iengine")]
        public enum class NodeType
        {
            AUTO_EVAL_ON = 0,
            AUTO_EVAL_OFF = 1,
        };

        [Quire::Mirror::MirrorOfAttribute("Engine.NodeCallback, iengine")]
        public delegate void NodeCallback(long h, NodeStatus s, int client_cookie, long trigger_handle, int trigger_cookie);

        [Quire::Mirror::MirrorOfAttribute("Engine.BooleanCallback, iengine")]
        public delegate void BooleanCallback([System::Runtime::InteropServices::MarshalAs(System::Runtime::InteropServices::UnmanagedType::U1)] bool A_0);

        [Quire::Mirror::MirrorOfAttribute("Engine.IEngine, iengine")]
        public interface class IEngine : System::IDisposable
        {
            long AddAfter(long h, System::String^ expr, int priority, int client_cookie);
            long AddAfterAndSet(long h, System::String^ expr, int priority, int client_cookie, System::String^ valuespec);
            long AddBefore(long h, System::String^ expr, int priority, int client_cookie);
            long AddBeforeAndSet(long h, System::String^ expr, int priority, int client_cookie, System::String^ valuespec);
            void MoveAfter(long h1, long h2, int client_cookie);
            void MoveBefore(long h1, long h2, int client_cookie);
            void Remove(long h, int client_cookie);
            void Update(long h, System::String^ expr, int priority, int client_cookie);
            void SetPriority(long h, int priority);
            int GetPriority(long h);
            void SetAutoCalc([System::Runtime::InteropServices::MarshalAs(System::Runtime::InteropServices::UnmanagedType::U1)] bool b);
            bool GetAutoCalc();
            void SetSynchronousCallbacks([System::Runtime::InteropServices::MarshalAs(System::Runtime::InteropServices::UnmanagedType::U1)] bool b);
            bool GetSynchronousCallbacks();
            int GetMessageQueueSize();
            System::Collections::IDictionary^ GetValueSync(long h, int client_cookie);
            System::Collections::IDictionary^ GetValueAsync(long h, int client_cookie);
            System::Collections::IDictionary^ GetValueAfter(long h, System::String^ nm);
            System::Collections::IDictionary^ GetValueAfterAsync(long h, System::String^ nm);
            System::Collections::IDictionary^ GetValueAt(long h, System::String^ nm);
            System::Collections::IDictionary^ GetValueAtAsync(long h, System::String^ nm);
            System::Collections::IDictionary^ GetValueBefore(long h, System::String^ nm);
            System::Collections::IDictionary^ GetValueBeforeAsync(long h, System::String^ nm);
            System::Collections::IDictionary^ GetLastAvailable(System::String^ nm);
            System::Collections::IDictionary^ GetLastAvailableAsync(System::String^ nm);
            int IsBoundAt(long h, System::String^ nm);
            void SetValue(long h, System::String^ valuespec);
            void TreatAsReady(long h);
            void ProtectRegionValue(long h);
            bool IsRegionValueProtected(long h);
            long AddRegionAfter(long h, int client_cookie);
            long AddRegionBefore(long h, int client_cookie);
            long AddChild(long h, System::String^ expr, int priority, int client_cookie);
            long AddChildAndSet(long h, System::String^ expr, int priority, int client_cookie, System::String^ valuespec);
            void Adopt(long parent, long child, int client_cookie);
            void Replace(long h, System::String^ expr, int priority, int client_cookie);
            long AddAggregateAfter(long h, System::String^ parent, System::Collections::ICollection^ children, int priority, int client_cookie);
            long AddAggregateAfterAndSet(long h, System::String^ parent, System::Collections::ICollection^ children, int priority, int client_cookie, System::String^ valuespec);
            long AddAggregateBefore(long h, System::String^ parent, System::Collections::ICollection^ children, int priority, int client_cookie);
            long AddAggregateBeforeAndSet(long h, System::String^ parent, System::Collections::ICollection^ children, int priority, int client_cookie, System::String^ valuespec);
            System::Collections::IList^ Children(long h);
            int ChildCount(long h);
            long Child(long h, int index);
            long Parent(long h);
            System::Collections::IList^ GetTopNodes();
            void PermitEventCallbacks(long h, [System::Runtime::InteropServices::MarshalAs(System::Runtime::InteropServices::UnmanagedType::U1)] bool bPermitted);
            bool EventCallbacksPermitted(long h);
            void StopWorkers();
            void StartWorkers();
            void SetNumThreads(int A_0);
            int GetNumThreads();
            System::String^ GetVersion();
            void SetOption(System::String^ A_0, System::Object^ A_1);
            System::Object^ GetOption(System::String^ A_0);
            void SetOptions(array<System::Object^>^ A_0);
            void WaitUpToDate();
            void WaitUpToDateWithTimeout(int timeout);
            void LoadMplFileRec(System::String^ A_0);
            System::String^ GetMplModuleName(System::String^ A_0);
            System::Collections::IList^ GetDefined(long h);
            long GetDefinition(System::String^ nm, long h);
            System::Collections::IList^ GetDependencies(long h);
            System::Collections::IList^ GetDependents(System::String^ nm, long h);
            System::Collections::IDictionary^ PeekValue(long h, int client_cookie, [System::Runtime::InteropServices::MarshalAs(System::Runtime::InteropServices::UnmanagedType::U1)] bool bQuoteForXaml);
            System::Collections::IDictionary^ PeekValue(long h, int client_cookie);
            int RegisterComponent(Quire::Engine::IMathcadComponent^ component, int handle);
            int RegisterComponent(Quire::Engine::IMathcadComponent^ component);
            Quire::Engine::IMathcadComponent^ LookupComponent(int handle);
            Quire::Engine::IMathcadComponent^ UnregisterComponent(int handle);
            void AddNodeCallback(NodeCallback^ A_0);

            property bool IsBusy
            {
                bool get();
            }

            event BooleanCallback^ OnBusy
            {
                [System::Runtime::CompilerServices::MethodImpl(System::Runtime::CompilerServices::MethodImplOptions::Synchronized)]
                void add(BooleanCallback^ value);
                [System::Runtime::CompilerServices::MethodImpl(System::Runtime::CompilerServices::MethodImplOptions::Synchronized)]
                void remove(BooleanCallback^ value);
            }

            property bool IsUpToDate
            {
                bool get();
            }

            event BooleanCallback^ OnUpToDate
            {
                [System::Runtime::CompilerServices::MethodImpl(System::Runtime::CompilerServices::MethodImplOptions::Synchronized)]
                void add(BooleanCallback^ value);
                [System::Runtime::CompilerServices::MethodImpl(System::Runtime::CompilerServices::MethodImplOptions::Synchronized)]
                void remove(BooleanCallback^ value);
            }

            void RecalculateAll();
            void CalculateNow(long h);
        };

        [Quire::Mirror::MirrorOfAttribute("Engine.IEngineUnstable, iengine")]
        public interface class IEngineUnstable : IEngine
        {
            int GetNodeType(long h);
        };

        [Quire::Mirror::MirrorOfAttribute("Engine.IMCEngine, iengine")]
        public interface class IMCEngine : IEngine
        {
            void AddNotify(HWND__* A_0);
            void RemoveNotify(HWND__* A_0);
            void StartNotify();
        };

        [Quire::Mirror::MirrorOfAttribute("Engine.IBuiltin, iengine")]
        public interface class IBuiltin
        {
            System::Object^ GetVariable(System::String^ A_0);
            void SetVariable(System::String^ A_0, System::Object^ A_1);
            void UnsetVariable(System::String^ A_0);
            System::Collections::IList^ GetBuiltins();
        };

        [Quire::Mirror::MirrorOfAttribute("Engine.IEnginePriv, iengine")]
        public interface class IEnginePriv : IEngine
        {
            void Initialize(System::String^ appData);
        };

        [Quire::Mirror::MirrorOfAttribute("Engine.IFactory, iengine")]
        public interface class IFactory : System::IDisposable
        {
            void Initialize(System::String^ appData);
            bool VerifyIntegrity();

            property int WorkerStackSize
            {
                int get();
                void set(int n);
            }

            IEngine^ NewEngine();
            System::Collections::ICollection^ GetEngines();
        };

        [Quire::Mirror::MirrorOfAttribute("Engine.IFactoryFactory, iengine")]
        public interface class IFactoryFactory
        {
            void AppendPath(System::String^ path);
            IFactory^ NewFactory();
        };
    }
}
