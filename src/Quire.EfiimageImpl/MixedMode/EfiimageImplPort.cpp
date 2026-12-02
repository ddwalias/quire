#include <vcclr.h>

#pragma warning(disable: 4100)

namespace Efi
{
    __declspec(noinline) void Throw(System::String^ message, unsigned __int64 code)
    {
        Quire::Mpl::Run::AppException::Raise(message, static_cast<unsigned int>(code));
    }
}

namespace Quire::Mcd
{
    [Quire::Mirror::MirrorOfAttribute("Mcd.EnforceOrder, efiimage_")]
    value struct EnforceOrder
    {
    public:
        Dim^ m_d;

        EnforceOrder(Dim^ d)
        {
            m_d = d;
        }

        DimVal^ dv(Object^ value)
        {
            // The original call omits castclass on its DimVal receiver.
            return static_cast<DimVal^>(value)->dv(m_d);
        }
    };
}

namespace Quire::Efi
{
    [Quire::Mirror::MirrorOfAttribute("Efi.Image, efiimage_")]
    public value struct Image
    {
        // Preserve the wrapper call shape; MSVC otherwise inlines the stub throw.
        [Quire::Mirror::MirrorStubAttribute]
        __declspec(noinline)
        static Object^ convolve_correlate(Object^ S_, Object^ K_, Object^ Bc_, Object^ Ov_, bool method)
        {
            throw Quire::Mirror::MirrorStub::NotImplemented();
        }

        static Object^ correlate(Object^ S_, Object^ K_, Object^ Bc_, Object^ Ov_)
        {
            return convolve_correlate(S_, K_, Bc_, Ov_, false);
        }

        static Object^ convolve(Object^ S_, Object^ K_, Object^ Bc_, Object^ Ov_)
        {
            return convolve_correlate(S_, K_, Bc_, Ov_, true);
        }

        [Quire::Mirror::MirrorStubAttribute]
        __declspec(noinline)
        static Object^ dct_(Object^ S_, bool ifInverse)
        {
            throw Quire::Mirror::MirrorStub::NotImplemented();
        }

        static Object^ dct(Object^ S_)
        {
            return dct_(S_, false);
        }

        static Object^ idct(Object^ S_)
        {
            return dct_(S_, true);
        }

        [Quire::Mirror::MirrorStubAttribute]
        __declspec(noinline)
        static Object^ binarize_auto(Object^ V_)
        {
            throw Quire::Mirror::MirrorStub::NotImplemented();
        }

        [Quire::Mirror::MirrorStubAttribute]
        __declspec(noinline)
        static Object^ binarize1(Object^ V_, Object^ X_)
        {
            throw Quire::Mirror::MirrorStub::NotImplemented();
        }

        [Quire::Mirror::MirrorStubAttribute]
        __declspec(noinline)
        static Object^ binarize2(Object^ V_, Object^ X_, Object^ Y_, Object^ Z_, Object^ W_)
        {
            throw Quire::Mirror::MirrorStub::NotImplemented();
        }

        static Object^ binarize(Object^ V_, Object^ X_, Object^ Y_, Object^ Z_, Object^ W_)
        {
            if (X_ == nullptr)
            {
                if (Y_ == nullptr && Z_ == nullptr && W_ == nullptr)
                {
                    return binarize_auto(V_);
                }
            }
            else if (Y_ == nullptr && Z_ == nullptr && W_ == nullptr)
            {
                return binarize1(V_, X_);
            }

            if (X_ != nullptr && Y_ != nullptr && Z_ != nullptr && W_ != nullptr)
            {
                return binarize2(V_, X_, Y_, Z_, W_);
            }

            ::Efi::Throw("Wrong number of Arguments", static_cast<unsigned __int64>(-1));
            return nullptr;
        }
    };
}
