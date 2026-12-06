#pragma once

// Plain records of iengine.dll: the mailbox entry and the public info records the engine reports to callers.

#include "EngineContracts.h"

namespace Quire
{
    namespace Engine
    {
        // A queued node notification (Engine.Entry). Placeholder: the constructor is not yet exact.
        [Quire::Mirror::MirrorOfAttribute("Engine.Entry, iengine")]
        private value struct Entry
        {
        public:
            int h;
            NodeStatus s;
            int client_cookie;
            long trigger_handle;
            int trigger_cookie;

            [Quire::Mirror::MirrorStubAttribute]
            Entry(int _h, NodeStatus _s, int _cc, long _th, int _tc)
            {
                throw Quire::Mirror::MirrorStub::NotImplemented();
            }
        };

        [Quire::Mirror::MirrorOfAttribute("Engine.RedefInfo, iengine")]
        [System::Serializable]
        public ref class RedefInfo sealed
        {
        private:
            System::String^ m_name;
            System::String^ m_oldtype;
            System::String^ m_oldlocation;
            System::String^ m_newtype;

        public:
            property System::String^ Name
            {
                System::String^ get() { return m_name; }
                void set(System::String^ s) { m_name = s; }
            }

            property System::String^ OldType
            {
                System::String^ get() { return m_oldtype; }
                void set(System::String^ s) { m_oldtype = s; }
            }

            property System::String^ OldLocation
            {
                System::String^ get() { return m_oldlocation; }
                void set(System::String^ s) { m_oldlocation = s; }
            }

            property System::String^ NewType
            {
                System::String^ get() { return m_newtype; }
                void set(System::String^ s) { m_newtype = s; }
            }
        };

        [Quire::Mirror::MirrorOfAttribute("Engine.AlgoInfo, iengine")]
        [System::Serializable]
        public ref class AlgoInfo sealed
        {
        private:
            System::String^ m_name;
            int m_tag;
            int m_region;

        public:
            property System::String^ Name
            {
                System::String^ get() { return m_name; }
                void set(System::String^ s) { m_name = s; }
            }

            property int Tag
            {
                int get() { return m_tag; }
                void set(int s) { m_tag = s; }
            }

            property int Region
            {
                int get() { return m_region; }
                void set(int s) { m_region = s; }
            }
        };
    }
}
