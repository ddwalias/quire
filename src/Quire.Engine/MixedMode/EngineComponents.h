#pragma once

// ComponentHelpers and Factory of iengine.dll. Placeholder bodies until each member is exact (see the checkpoint).
// Factory.NewFactory and CreateFactory load "mceng" through AppDomain.CreateInstanceAndUnwrap, which .NET 10 does not
// support, so no body can match Mathcad's here.

#include "EngineContracts.h"

namespace Quire
{
    namespace Engine
    {
        [Quire::Mirror::MirrorOfAttribute("Engine.ComponentHelpers, iengine")]
        public value class ComponentHelpers
        {
        public:
            [Quire::Mirror::MirrorStubAttribute]
            static int Lock(Quire::Engine::IMathcadComponent2^ c)
            {
                throw Quire::Mirror::MirrorStub::NotImplemented();
            }

            [Quire::Mirror::MirrorStubAttribute]
            static int Unlock(Quire::Engine::IMathcadComponent2^ c)
            {
                throw Quire::Mirror::MirrorStub::NotImplemented();
            }

            [Quire::Mirror::MirrorStubAttribute]
            static int SetValue(Quire::Engine::IMathcadComponent2^ c, unsigned int tag1, unsigned int tag2, System::String^ place, System::Object^ v)
            {
                throw Quire::Mirror::MirrorStub::NotImplemented();
            }

            [Quire::Mirror::MirrorStubAttribute]
            static System::Object^ GetValue(Quire::Engine::IMathcadComponent2^ c, System::String^ place)
            {
                throw Quire::Mirror::MirrorStub::NotImplemented();
            }
        };

        [Quire::Mirror::MirrorOfAttribute("Engine.Factory, iengine")]
        public ref class Factory sealed : IFactoryFactory
        {
        private:
            int m_worker_stack_size;

        public:
            [Quire::Mirror::MirrorStubAttribute]
            Factory()
            {
                throw Quire::Mirror::MirrorStub::NotImplemented();
            }

            [Quire::Mirror::MirrorStubAttribute]
            virtual void AppendPath(System::String^ path)
            {
                throw Quire::Mirror::MirrorStub::NotImplemented();
            }

            [Quire::Mirror::MirrorStubAttribute]
            virtual IFactory^ NewFactory()
            {
                throw Quire::Mirror::MirrorStub::NotImplemented();
            }

        private:
            [Quire::Mirror::MirrorStubAttribute]
            static IFactory^ CreateFactory()
            {
                throw Quire::Mirror::MirrorStub::NotImplemented();
            }
        };
    }
}
