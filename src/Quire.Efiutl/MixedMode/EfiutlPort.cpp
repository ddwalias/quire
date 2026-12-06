#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#include <sdkddkver.h>
#pragma warning(disable: 4100)
// C4702: EFI_THROW_NORETURN makes the original's dead return statements unreachable.
#pragma warning(disable: 4702)
#pragma warning(disable: 4018)
#pragma warning(disable: 4701)
// Fallback throw with no code after it: without __assume(0) MSVC adds GC.KeepAlive(this) at the epilogue
// (IL check). Efi::Throw stays a plain void call, so no new member appears in the global module.
#define EFI_THROW_NORETURN(message, code) do { ::Efi::Throw(message, code); __assume(0); } while (0)

namespace Efi {
    struct ImcAllocator
    {
        struct link
        {
        };

        struct membuf
        {
            __declspec(noinline) membuf(link* next);
            __declspec(noinline) char* buf();
        };
    };

    __declspec(noinline) ImcAllocator::membuf::membuf(ImcAllocator::link* next)
    {
        *reinterpret_cast<unsigned __int64*>(this) = reinterpret_cast<unsigned __int64>(next);
        *(reinterpret_cast<unsigned __int64*>(this) + 1) = 12;
    }

    __declspec(noinline) char* ImcAllocator::membuf::buf()
    {
        return reinterpret_cast<char*>(this) + 16;
    }

    struct array_val
    {
        __declspec(noinline) int anr() const;
        __declspec(noinline) bool has_ptrs() const;
        __declspec(noinline) bool isRealMatrix() const;
    };

    __declspec(noinline) int array_val::anr() const
    {
        return *reinterpret_cast<const int*>(this);
    }

    __declspec(noinline) bool array_val::has_ptrs() const
    {
        const char* bytes = reinterpret_cast<const char*>(this);
        return *reinterpret_cast<const unsigned __int64*>(bytes + 32) != 0;
    }

    __declspec(noinline) bool array_val::isRealMatrix() const
    {
        const char* bytes = reinterpret_cast<const char*>(this);
        return *reinterpret_cast<const unsigned __int64*>(bytes + 24) == 0;
    }

    __declspec(noinline) int __cdecl nonint(double value)
    {
        if (value > 2147483647.0)
        {
            return 2;
        }

        if (value < -2147483648.0)
        {
            return 3;
        }

        if (static_cast<int>(System::Math::Floor(System::Math::Abs(value))) == 0 && value != 0.0)
        {
            return 1;
        }

        if (System::Math::Abs(value - System::Math::Floor(value + 0.1)) > 1E-10)
        {
            return 1;
        }

        return 0;
    }

    __declspec(noinline) void Throw(System::String^ message, unsigned __int64 code);

}

namespace Quire { namespace Efi { namespace User {
    [Quire::Mirror::MirrorOfAttribute("Efi.User.Value, efiutl")]
    public value struct Value {};
}}}

namespace Quire { namespace Efi { namespace User {

    [Quire::Mirror::MirrorOfAttribute("Efi.User.Function, efiutl")]
    public ref class Function
    {
    public:
        System::String^ m_fname;
        System::IntPtr m_fptr;
        int m_ret;
        array<int>^ m_args;
        array<System::String^>^ m_errmsg;
        System::Object^ m_cwd;

        Function(System::String^ fname, System::IntPtr f, int retType, array<int>^ argType, array<System::String^>^ errTbl)
        {
            m_fname = fname;
            m_fptr = f;
            m_ret = retType;
            m_args = argType;
            m_errmsg = errTbl;
            m_cwd = nullptr;
        }

    private:
        __declspec(noinline) static bool InOrOutArgs(array<int>^ argType)
        {
            int num = 0;
            int num2 = argType->Length;
            if (0 < num2)
            {
                do
                {
                    if (argType[num] < 13 || argType[num] > 14)
                    {
                        num++;
                        continue;
                    }

                    return true;
                }
                while (num < num2);
            }

            return false;
        }

    public:
        static System::Object^ Thunk(System::String^ fname, int fptr_high, int fptr_low,
            int retType, array<int>^ argType, array<System::String^>^ errTbl)
        {
            int num = argType->Length;
            int num2 = 0;
            int num3 = argType->Length;
            unsigned char hasOutArgs;
            if (0 >= num3)
            {
                goto NoOutArgs;
            }
            while (argType[num2] < 13 || argType[num2] > 14)
            {
                num2++;
                if (num2 < num3)
                {
                    continue;
                }
                goto NoOutArgs;
            }
            hasOutArgs = true;
            goto OutArgsChecked;
        NoOutArgs:
            hasOutArgs = false;
        OutArgsChecked:
            long long num4 = static_cast<long long>((fptr_low < 0) ? (fptr_low + -1) : fptr_low);
            long long value = static_cast<long long>((fptr_high < 0) ? (fptr_high + -1) : fptr_high) << 32
                | (num4 & 0xFFFFFFFFLL);
            switch (num)
            {
            case 1:
            {
                Function^ function2 = gcnew Function(fname, System::IntPtr(value), retType, argType, errTbl);
                if (hasOutArgs)
                {
                    auto f = gcnew Quire::Mpl::Run::F<System::Object^, System::Object^, System::Object^>(function2, &Function::Hidden1);
                    return Quire::Mpl::Run::DelegateFunction::make(f, 2);
                }
                auto f = gcnew Quire::Mpl::Run::F<System::Object^, System::Object^>(function2, &Function::Invoke1);
                return Quire::Mpl::Run::DelegateFunction::make(f, 1);
            }
            case 2:
            {
                Function^ function8 = gcnew Function(fname, System::IntPtr(value), retType, argType, errTbl);
                if (hasOutArgs)
                {
                    auto f = gcnew Quire::Mpl::Run::F<System::Object^, System::Object^, System::Object^, System::Object^>(function8, &Function::Hidden2);
                    return Quire::Mpl::Run::DelegateFunction::make(f, 3);
                }
                auto f = gcnew Quire::Mpl::Run::F<System::Object^, System::Object^, System::Object^>(function8, &Function::Invoke2);
                return Quire::Mpl::Run::DelegateFunction::make(f, 2);
            }
            case 3:
            {
                Function^ function3 = gcnew Function(fname, System::IntPtr(value), retType, argType, errTbl);
                if (hasOutArgs)
                {
                    auto f = gcnew Quire::Mpl::Run::F<System::Object^, System::Object^, System::Object^, System::Object^, System::Object^>(function3, &Function::Hidden3);
                    return Quire::Mpl::Run::DelegateFunction::make(f, 4);
                }
                auto f = gcnew Quire::Mpl::Run::F<System::Object^, System::Object^, System::Object^, System::Object^>(function3, &Function::Invoke3);
                return Quire::Mpl::Run::DelegateFunction::make(f, 3);
            }
            case 4:
            {
                Function^ function6 = gcnew Function(fname, System::IntPtr(value), retType, argType, errTbl);
                if (hasOutArgs)
                {
                    auto f = gcnew Quire::Mpl::Run::F<System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^>(function6, &Function::Hidden4);
                    return Quire::Mpl::Run::DelegateFunction::make(f, 5);
                }
                auto f = gcnew Quire::Mpl::Run::F<System::Object^, System::Object^, System::Object^, System::Object^, System::Object^>(function6, &Function::Invoke4);
                return Quire::Mpl::Run::DelegateFunction::make(f, 4);
            }
            case 5:
            {
                Function^ function9 = gcnew Function(fname, System::IntPtr(value), retType, argType, errTbl);
                if (hasOutArgs)
                {
                    auto f = gcnew Quire::Mpl::Run::F<System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^>(function9, &Function::Hidden5);
                    return Quire::Mpl::Run::DelegateFunction::make(f, 6);
                }
                auto f = gcnew Quire::Mpl::Run::F<System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^>(function9, &Function::Invoke5);
                return Quire::Mpl::Run::DelegateFunction::make(f, 5);
            }
            case 6:
            {
                Function^ function5 = gcnew Function(fname, System::IntPtr(value), retType, argType, errTbl);
                if (hasOutArgs)
                {
                    auto f = gcnew Quire::Mpl::Run::F<System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^>(function5, &Function::Hidden6);
                    return Quire::Mpl::Run::DelegateFunction::make(f, 7);
                }
                auto f = gcnew Quire::Mpl::Run::F<System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^>(function5, &Function::Invoke6);
                return Quire::Mpl::Run::DelegateFunction::make(f, 6);
            }
            case 7:
            {
                Function^ function10 = gcnew Function(fname, System::IntPtr(value), retType, argType, errTbl);
                if (hasOutArgs)
                {
                    auto f = gcnew Quire::Mpl::Run::F<System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^>(function10, &Function::Hidden7);
                    return Quire::Mpl::Run::DelegateFunction::make(f, 8);
                }
                auto f = gcnew Quire::Mpl::Run::F<System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^>(function10, &Function::Invoke7);
                return Quire::Mpl::Run::DelegateFunction::make(f, 7);
            }
            case 8:
            {
                Function^ function7 = gcnew Function(fname, System::IntPtr(value), retType, argType, errTbl);
                if (hasOutArgs)
                {
                    auto f = gcnew Quire::Mpl::Run::F<System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^>(function7, &Function::Hidden8);
                    return Quire::Mpl::Run::DelegateFunction::make(f, 9);
                }
                auto f = gcnew Quire::Mpl::Run::F<System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^>(function7, &Function::Invoke8);
                return Quire::Mpl::Run::DelegateFunction::make(f, 8);
            }
            case 9:
            {
                Function^ function4 = gcnew Function(fname, System::IntPtr(value), retType, argType, errTbl);
                if (hasOutArgs)
                {
                    auto f = gcnew Quire::Mpl::Run::F<System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^>(function4, &Function::Hidden9);
                    return Quire::Mpl::Run::DelegateFunction::make(f, 10);
                }
                auto f = gcnew Quire::Mpl::Run::F<System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^>(function4, &Function::Invoke9);
                return Quire::Mpl::Run::DelegateFunction::make(f, 9);
            }
            case 10:
            {
                Function^ function = gcnew Function(fname, System::IntPtr(value), retType, argType, errTbl);
                if (hasOutArgs)
                {
                    auto f = gcnew Quire::Mpl::Run::F<System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^>(function, &Function::Hidden10);
                    return Quire::Mpl::Run::DelegateFunction::make(f, 11);
                }
                auto f = gcnew Quire::Mpl::Run::F<System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^, System::Object^>(function, &Function::Invoke10);
                return Quire::Mpl::Run::DelegateFunction::make(f, 10);
            }
            default:
            {
                Function^ function = gcnew Function(fname, System::IntPtr(value), retType, argType, errTbl);
                auto f = gcnew Quire::Mpl::Run::F<System::Object^, System::Object^>(function, &Function::TooManyArgs);
                return Quire::Mpl::Run::DelegateFunction::make(f, 1);
            }
            }
        }

    public:
        static System::Object^ function_registry(int n)
        {
            return Quire::Mcd::MatVal::reserve(n);
        }

        static System::Object^ function_register(System::String^ fname, System::String^ dllname,
            Quire::Mpl::Run::Function^ f, Quire::Mcd::MatVal^ reg)
        {
            System::String^ name = System::String::Format("[{0}]{1}", dllname, fname);
            f->Name = name;
            int rows = reg->Rows;
            reg->extend_2(rows, 2);
            reg->set_ptrs_2(rows, 0, gcnew Quire::Mcd::StrVal(dllname));
            reg->set_ptrs_2(rows, 1, gcnew Quire::Mcd::StrVal(fname));
            reg->set_ptrs_2(rows, 2, f);
            return f;
        }

        void CheckError(unsigned int errcode)
        {
            unsigned int num2;
            unsigned int num;
            if (errcode != 0)
            {
                num = errcode >> 16;
                num2 = errcode & 0xFFFF;
                if (m_errmsg != nullptr && static_cast<unsigned int>(num2 - 1) < m_errmsg->Length)
                {
                    ::Efi::Throw(m_errmsg[num2 - 1], num);
                }

                ::Efi::Throw("unknown error", num);
            }

            System::GC::KeepAlive(this);
        }

        __declspec(noinline) System::Object^ TooManyArgs(System::Object^ arg1)
        {
            EFI_THROW_NORETURN("maximum 10 arguments", static_cast<unsigned __int64>(-1));
            return nullptr;
        }

        [Quire::Mirror::MirrorStubAttribute]
        __declspec(noinline) System::Object^ Invoke1(System::Object^ arg1) { throw Quire::Mirror::MirrorStub::NotImplemented(); }
        [Quire::Mirror::MirrorStubAttribute]
        __declspec(noinline) System::Object^ Invoke2(System::Object^ arg1, System::Object^ arg2) { throw Quire::Mirror::MirrorStub::NotImplemented(); }
        [Quire::Mirror::MirrorStubAttribute]
        __declspec(noinline) System::Object^ Invoke3(System::Object^ arg1, System::Object^ arg2, System::Object^ arg3) { throw Quire::Mirror::MirrorStub::NotImplemented(); }
        [Quire::Mirror::MirrorStubAttribute]
        __declspec(noinline) System::Object^ Invoke4(System::Object^ arg1, System::Object^ arg2, System::Object^ arg3, System::Object^ arg4) { throw Quire::Mirror::MirrorStub::NotImplemented(); }
        [Quire::Mirror::MirrorStubAttribute]
        __declspec(noinline) System::Object^ Invoke5(System::Object^ arg1, System::Object^ arg2, System::Object^ arg3, System::Object^ arg4, System::Object^ arg5) { throw Quire::Mirror::MirrorStub::NotImplemented(); }
        [Quire::Mirror::MirrorStubAttribute]
        __declspec(noinline) System::Object^ Invoke6(System::Object^ arg1, System::Object^ arg2, System::Object^ arg3, System::Object^ arg4, System::Object^ arg5, System::Object^ arg6) { throw Quire::Mirror::MirrorStub::NotImplemented(); }
        [Quire::Mirror::MirrorStubAttribute]
        __declspec(noinline) System::Object^ Invoke7(System::Object^ arg1, System::Object^ arg2, System::Object^ arg3, System::Object^ arg4, System::Object^ arg5, System::Object^ arg6, System::Object^ arg7) { throw Quire::Mirror::MirrorStub::NotImplemented(); }
        [Quire::Mirror::MirrorStubAttribute]
        __declspec(noinline) System::Object^ Invoke8(System::Object^ arg1, System::Object^ arg2, System::Object^ arg3, System::Object^ arg4, System::Object^ arg5, System::Object^ arg6, System::Object^ arg7, System::Object^ arg8) { throw Quire::Mirror::MirrorStub::NotImplemented(); }
        [Quire::Mirror::MirrorStubAttribute]
        __declspec(noinline) System::Object^ Invoke9(System::Object^ arg1, System::Object^ arg2, System::Object^ arg3, System::Object^ arg4, System::Object^ arg5, System::Object^ arg6, System::Object^ arg7, System::Object^ arg8, System::Object^ arg9) { throw Quire::Mirror::MirrorStub::NotImplemented(); }
        [Quire::Mirror::MirrorStubAttribute]
        __declspec(noinline) System::Object^ Invoke10(System::Object^ arg1, System::Object^ arg2, System::Object^ arg3, System::Object^ arg4, System::Object^ arg5, System::Object^ arg6, System::Object^ arg7, System::Object^ arg8, System::Object^ arg9, System::Object^ arg10) { throw Quire::Mirror::MirrorStub::NotImplemented(); }

        __declspec(noinline) System::Object^ Hidden1(System::Object^ cwd, System::Object^ arg1)
        {
            m_cwd = cwd;
            return Invoke1(arg1);
        }
        __declspec(noinline) System::Object^ Hidden2(System::Object^ cwd, System::Object^ arg1, System::Object^ arg2)
        {
            m_cwd = cwd;
            return Invoke2(arg1, arg2);
        }
        __declspec(noinline) System::Object^ Hidden3(System::Object^ cwd, System::Object^ arg1, System::Object^ arg2, System::Object^ arg3)
        {
            m_cwd = cwd;
            return Invoke3(arg1, arg2, arg3);
        }
        __declspec(noinline) System::Object^ Hidden4(System::Object^ cwd, System::Object^ arg1, System::Object^ arg2, System::Object^ arg3, System::Object^ arg4)
        {
            m_cwd = cwd;
            return Invoke4(arg1, arg2, arg3, arg4);
        }
        __declspec(noinline) System::Object^ Hidden5(System::Object^ cwd, System::Object^ arg1, System::Object^ arg2, System::Object^ arg3, System::Object^ arg4, System::Object^ arg5)
        {
            m_cwd = cwd;
            return Invoke5(arg1, arg2, arg3, arg4, arg5);
        }
        __declspec(noinline) System::Object^ Hidden6(System::Object^ cwd, System::Object^ arg1, System::Object^ arg2, System::Object^ arg3, System::Object^ arg4, System::Object^ arg5, System::Object^ arg6)
        {
            m_cwd = cwd;
            return Invoke6(arg1, arg2, arg3, arg4, arg5, arg6);
        }
        __declspec(noinline) System::Object^ Hidden7(System::Object^ cwd, System::Object^ arg1, System::Object^ arg2, System::Object^ arg3, System::Object^ arg4, System::Object^ arg5, System::Object^ arg6, System::Object^ arg7)
        {
            m_cwd = cwd;
            return Invoke7(arg1, arg2, arg3, arg4, arg5, arg6, arg7);
        }
        __declspec(noinline) System::Object^ Hidden8(System::Object^ cwd, System::Object^ arg1, System::Object^ arg2, System::Object^ arg3, System::Object^ arg4, System::Object^ arg5, System::Object^ arg6, System::Object^ arg7, System::Object^ arg8)
        {
            m_cwd = cwd;
            return Invoke8(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
        }
        __declspec(noinline) System::Object^ Hidden9(System::Object^ cwd, System::Object^ arg1, System::Object^ arg2, System::Object^ arg3, System::Object^ arg4, System::Object^ arg5, System::Object^ arg6, System::Object^ arg7, System::Object^ arg8, System::Object^ arg9)
        {
            m_cwd = cwd;
            return Invoke9(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);
        }
        __declspec(noinline) System::Object^ Hidden10(System::Object^ cwd, System::Object^ arg1, System::Object^ arg2, System::Object^ arg3, System::Object^ arg4, System::Object^ arg5, System::Object^ arg6, System::Object^ arg7, System::Object^ arg8, System::Object^ arg9, System::Object^ arg10)
        {
            m_cwd = cwd;
            return Invoke10(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);
        }

        [Quire::Mirror::MirrorStubAttribute]
        __declspec(noinline)
        void* MarshalArg(Quire::Efi::User::Value* loc, int n, System::Object^ arg)
        {
            throw Quire::Mirror::MirrorStub::NotImplemented();
        }
    };

}}}

namespace Efi {
    __declspec(noinline) void Throw(System::String^ message, unsigned __int64 code)
    {
        Quire::Mpl::Run::AppException::Raise(message, static_cast<unsigned int>(code));
    }

    __declspec(noinline) void Throw(char const* message, unsigned __int64 code)
    {
        Throw(gcnew System::String(const_cast<char*>(message)), code);
    }

    namespace Error {
        template<typename T>
        struct nothing
        {
        };

        template<template<typename> class T>
        __declspec(noinline) double as_real(System::Object^ value, unsigned int param, System::String^ message,
            T<double>& test)
        {
            double result;
            if (value != nullptr && static_cast<Quire::Mcd::DimVal^>(value)->IsReal != 0)
            {
                result = static_cast<Quire::Mcd::DimVal^>(value)->asReal();
            }
            else
            {
                Throw(message, param);
            }

            return result;
        }

        template<template<typename> class T>
        __declspec(noinline) bool as_bool(System::Object^ value, unsigned int param, System::String^ message,
            T<bool>& test)
        {
            bool result;
            unsigned char isInteger = false;
            int integer;
            if (value != nullptr)
            {
                isInteger = static_cast<Quire::Mcd::DimVal^>(value)->isInt(&integer);
            }

            if (isInteger)
            {
                result = integer != 0;
            }
            else
            {
                Throw(message, param);
            }

            return result;
        }

        __declspec(noinline)
        bool is_string(System::Object^ value, System::String^% result)
        {
            if (value == nullptr)
            {
                return false;
            }

            System::String^ valueString = dynamic_cast<System::String^>(value);
            if (valueString == nullptr)
            {
                valueString = static_cast<Quire::Mcd::DimVal^>(value)->IsString;
            }

            if (valueString != nullptr)
            {
                result = valueString;
                return true;
            }

            return false;
        }

        __declspec(noinline)
        Quire::Mcd::MatVal^ as_matrix(System::Object^ value, unsigned int param, System::String^ message)
        {
            Quire::Mcd::MatVal^ matrix = dynamic_cast<Quire::Mcd::MatVal^>(value);
            if (matrix == nullptr)
            {
                Throw(message, param);
            }

            return matrix;
        }

        __declspec(noinline)
        Quire::Mcd::NumVal^ as_scalar(System::Object^ value, unsigned int param, System::String^ message)
        {
            Quire::Mcd::NumVal^ number = dynamic_cast<Quire::Mcd::NumVal^>(value);
            if (number == nullptr)
            {
                Throw(message, param);
            }

            return number;
        }

        __declspec(noinline)
        int as_int(System::Object^ value, unsigned int param, System::String^ message)
        {
            int result;
            unsigned char isInteger = false;
            if (value != nullptr)
            {
                isInteger = static_cast<Quire::Mcd::DimVal^>(value)->isInt(&result);
            }

            if (!isInteger)
            {
                Throw(message, param);
            }

            return result;
        }
    }
}

namespace Quire::Efi
{
    [Quire::Mirror::MirrorOfAttribute("Efi.Utl, efiutl")]
    public value struct Utl
    {
    public:
        [Quire::Mirror::MirrorOfAttribute("Efi.Utl+predicate_scalar, efiutl")]
        delegate bool predicate_scalar(Quire::Mcd::NumVal^ value);

        [Quire::Mirror::MirrorOfAttribute("Efi.Utl+predicate_int, efiutl")]
        delegate bool predicate_int(int value);

        [Quire::Mirror::MirrorOfAttribute("Efi.Utl+predicate_real, efiutl")]
        delegate bool predicate_real(double value);

        [Quire::Mirror::MirrorOfAttribute("Efi.Utl+predicate_bool, efiutl")]
        delegate bool predicate_bool(bool value);

        [Quire::Mirror::MirrorOfAttribute("Efi.Utl+predicate_string, efiutl")]
        delegate bool predicate_string(System::String^ value);

        [Quire::Mirror::MirrorOfAttribute("Efi.Utl+predicate_matrix, efiutl")]
        delegate bool predicate_matrix(Quire::Mcd::MatVal^ value);

        [Quire::Mirror::MirrorOfAttribute("Efi.Utl+predicate_wchar, efiutl")]
        delegate bool predicate_wchar(System::Char value);

        static bool is_scalar(System::Object^ value, predicate_scalar^ predicate,
            Quire::Mcd::NumVal^% result)
        {
            int matched;
            Quire::Mcd::NumVal^ scalar = dynamic_cast<Quire::Mcd::NumVal^>(value);
            if (scalar != nullptr)
            {
                result = scalar;
                if (predicate(scalar))
                {
                    matched = 1;
                }
                else
                {
                    matched = 0;
                }
            }
            else
            {
                matched = 0;
            }

            return matched != 0;
        }

        static bool is_matrix(System::Object^ value, predicate_matrix^ predicate, Quire::Mcd::MatVal^% result)
        {
            int matched;
            Quire::Mcd::MatVal^ matrix = dynamic_cast<Quire::Mcd::MatVal^>(value);
            if (matrix != nullptr)
            {
                result = matrix;
                if (predicate(matrix))
                {
                    matched = 1;
                }
                else
                {
                    matched = 0;
                }
            }
            else
            {
                matched = 0;
            }

            return matched != 0;
        }

        static bool is_real(System::Object^ value, predicate_real^ predicate, double* ret)
        {
            int matched;
            if (value != nullptr && static_cast<Quire::Mcd::DimVal^>(value)->IsReal != 0)
            {
                if (ret != nullptr)
                {
                    *ret = static_cast<Quire::Mcd::DimVal^>(value)->asReal();
                }

                if (predicate(*ret))
                {
                    matched = 1;
                }
                else
                {
                    matched = 0;
                }
            }
            else
            {
                matched = 0;
            }

            return matched != 0;
        }

        static bool is_string(System::Object^ value, predicate_string^ predicate, System::String^% result)
        {
            int matched = (::Efi::Error::is_string(value, result) && predicate(result)) ? 1 : 0;
            return matched != 0;
        }

        static bool is_string(System::Object^ value, System::String^% result)
        {
            return ::Efi::Error::is_string(value, result);
        }

        static bool is_string(System::Object^ value)
        {
            System::String^ result = nullptr;
            return ::Efi::Error::is_string(value, result);
        }

        static bool is_wchar(System::Object^ value, predicate_wchar^ predicate, System::Char* result)
        {
            int matched = 0;
            System::String^ valueString = nullptr;
            if (::Efi::Error::is_string(value, valueString) && valueString->Length == 1)
            {
                if (result != nullptr)
                {
                    *result = valueString[0];
                }

                if (predicate(*result))
                {
                    matched = 1;
                }
            }

            return matched != 0;
        }

        static System::Char as_wchar(System::Object^ value, unsigned int param, System::String^ message,
            predicate_wchar^ predicate)
        {
            System::String^ valueString = nullptr;
            if (::Efi::Error::is_string(value, valueString) && valueString->Length == 1)
            {
                System::Char character = valueString[0];
                if (predicate(character))
                {
                    return character;
                }
            }

            ::Efi::Throw(message, param);
            return 0;
        }

        static System::String^ as_string(System::Object^ value, unsigned int param, System::String^ message,
            predicate_string^ predicate)
        {
            System::String^ result = nullptr;
            if (::Efi::Error::is_string(value, result) && predicate(result))
            {
                return result;
            }

            ::Efi::Throw(message, param);
            return nullptr;
        }

        static Quire::Mcd::MatVal^ as_matrix(System::Object^ value, unsigned int param, System::String^ message)
        {
            return ::Efi::Error::as_matrix(value, param, message);
        }

        static Quire::Mcd::MatVal^ as_matrix(System::Object^ value, unsigned int param, System::String^ message,
            predicate_matrix^ predicate)
        {
            Quire::Mcd::MatVal^ matrix = dynamic_cast<Quire::Mcd::MatVal^>(value);
            if (matrix != nullptr && predicate(matrix))
            {
                return matrix;
            }

            ::Efi::Throw(message, param);
            return nullptr;
        }

        static Quire::Mcd::MatVal^ as_matrix(System::Object^ value, unsigned int param)
        {
            return ::Efi::Error::as_matrix(value, param, "must be matrix");
        }

        static Quire::Mcd::MatVal^ as_matrix(System::Object^ value)
        {
            return ::Efi::Error::as_matrix(value, static_cast<unsigned int>(-1), "must be matrix");
        }

        static Quire::Mcd::NumVal^ as_scalar(System::Object^ value, unsigned int param,
            System::String^ message, predicate_scalar^ predicate)
        {
            Quire::Mcd::NumVal^ number = dynamic_cast<Quire::Mcd::NumVal^>(value);
            if (number != nullptr && predicate(number))
            {
                return number;
            }

            ::Efi::Throw(message, param);
            return nullptr;
        }

        static Quire::Mcd::NumVal^ as_scalar(System::Object^ value, unsigned int param,
            System::String^ message)
        {
            return ::Efi::Error::as_scalar(value, param, message);
        }

        static Quire::Mcd::NumVal^ as_scalar(System::Object^ value, unsigned int param)
        {
            return ::Efi::Error::as_scalar(value, param, "must be scalar");
        }

        static Quire::Mcd::NumVal^ as_scalar(System::Object^ value)
        {
            return ::Efi::Error::as_scalar(value, static_cast<unsigned int>(-1), "must be scalar");
        }

        static double as_real(System::Object^ value, unsigned int param, System::String^ message,
            predicate_real^ predicate)
        {
            if (value != nullptr && static_cast<Quire::Mcd::DimVal^>(value)->IsReal != 0)
            {
                double result = static_cast<Quire::Mcd::DimVal^>(value)->asReal();
                if (predicate(result))
                {
                    return result;
                }
            }

            ::Efi::Throw(message, param);
            return 0.0;
        }

        static double as_real(System::Object^ value, unsigned int param, System::String^ message)
        {
            ::Efi::Error::nothing<double> test;
            return ::Efi::Error::as_real(value, param, message, test);
        }

        static double as_real(System::Object^ value, unsigned int param)
        {
            System::String^ message = "must be real";
            ::Efi::Error::nothing<double> test;
            return ::Efi::Error::as_real(value, param, message, test);
        }

        static double as_real(System::Object^ value)
        {
            System::String^ message = "must be real";
            ::Efi::Error::nothing<double> test;
            return ::Efi::Error::as_real(value, static_cast<unsigned int>(-1), message, test);
        }

        static int as_int(System::Object^ value, unsigned int param, System::String^ message)
        {
            return ::Efi::Error::as_int(value, param, message);
        }

        static int as_int(System::Object^ value, unsigned int param, System::String^ message,
            predicate_int^ predicate)
        {
            int result;
            unsigned char isInteger = false;
            if (value != nullptr)
            {
                isInteger = static_cast<Quire::Mcd::DimVal^>(value)->isInt(&result);
            }

            if (isInteger && predicate(result))
            {
                return result;
            }

            ::Efi::Throw(message, param);
            return 0;
        }

        static int as_int(System::Object^ value, unsigned int param)
        {
            return ::Efi::Error::as_int(value, param, "must be integer");
        }

        static int as_int(System::Object^ value)
        {
            return ::Efi::Error::as_int(value, static_cast<unsigned int>(-1), "must be integer");
        }

        static bool as_bool(System::Object^ value, unsigned int param, System::String^ message,
            predicate_bool^ predicate)
        {
            int integer;
            unsigned char isInteger = false;
            if (value != nullptr)
            {
                isInteger = static_cast<Quire::Mcd::DimVal^>(value)->isInt(&integer);
            }

            if (isInteger)
            {
                bool result = integer != 0;
                if (predicate(result))
                {
                    return result;
                }
            }

            ::Efi::Throw(message, param);
            return false;
        }

        static bool as_bool(System::Object^ value, unsigned int param, System::String^ message)
        {
            ::Efi::Error::nothing<bool> test;
            return ::Efi::Error::as_bool(value, param, message, test);
        }

        static bool as_bool(System::Object^ value, unsigned int param)
        {
            System::String^ message = "must be integer";
            ::Efi::Error::nothing<bool> test;
            return ::Efi::Error::as_bool(value, param, message, test);
        }

        static bool as_bool(System::Object^ value)
        {
            System::String^ message = "must be integer";
            ::Efi::Error::nothing<bool> test;
            return ::Efi::Error::as_bool(value, static_cast<unsigned int>(-1), message, test);
        }
    };

    namespace Managed
    {
        struct mcComplex
        {
            double alignment;
            double padding;
        };
    }

    [Quire::Mirror::MirrorOfAttribute("Efi.delegate_dbl_to_obj, efiutl")]
    public delegate System::Object^ delegate_dbl_to_obj(double x);
    [Quire::Mirror::MirrorOfAttribute("Efi.delegate_dbl_to_dbl, efiutl")]
    public delegate double delegate_dbl_to_dbl(double x);
    [Quire::Mirror::MirrorOfAttribute("Efi.delegate_dbl_to_cplx, efiutl")]
    public delegate void delegate_dbl_to_cplx(Managed::mcComplex& result, double value);
    [Quire::Mirror::MirrorOfAttribute("Efi.delegate_cplx_to_cplx, efiutl")]
    public delegate void delegate_cplx_to_cplx(Managed::mcComplex& result, const Managed::mcComplex& value);

    [Quire::Mirror::MirrorOfAttribute("Efi.Fdelegate, efiutl")]
    public ref class Fdelegate
    {
    private:
        Quire::Mpl::Run::F<System::Object^, System::Object^>^ m_f;
        Quire::Mcd::NumVal^ m_arg;

        Fdelegate(Quire::Mpl::Run::Function^ f, Quire::Mcd::Dim^ d)
            : m_f(f->AsDelegate_1()), m_arg(gcnew Quire::Mcd::NumVal(0.0, 0.0, d))
        {
        }

        Fdelegate(Quire::Mpl::Run::Function^ f)
            : m_f(f->AsDelegate_1()), m_arg(gcnew Quire::Mcd::NumVal())
        {
        }

        System::Object^ invoke_dbl_to_obj(double v)
        {
            m_arg->Data.rp = v;
            System::Object^ result = m_f(m_arg);
            System::GC::KeepAlive(this);
            return result;
        }

        double invoke_dbl_to_dbl(double v)
        {
            m_arg->Data.rp = v;
            if (Quire::Mcd::NumVal^ numVal = dynamic_cast<Quire::Mcd::NumVal^>(m_f(m_arg)))
            {
                System::GC::KeepAlive(this);
                return numVal->Data.rp;
            }
            EFI_THROW_NORETURN("argument function error", 1);
            return 0.0;
        }

        double invoke_dbl_to_dbl_pure(double v)
        {
            m_arg->Data.rp = v;
            if (Quire::Mcd::NumVal^ numVal = dynamic_cast<Quire::Mcd::NumVal^>(m_f(m_arg)))
            {
                if (System::Math::Abs(numVal->Data.ip) > 1E-16)
                {
                    EFI_THROW_NORETURN("argument function error", 1);
                }
                System::GC::KeepAlive(this);
                return numVal->Data.rp;
            }
            EFI_THROW_NORETURN("argument function error", 1);
            return 0.0;
        }

        double invoke_dbl_to_dbl_img(double v)
        {
            m_arg->Data.rp = v;
            if (Quire::Mcd::NumVal^ numVal = dynamic_cast<Quire::Mcd::NumVal^>(m_f(m_arg)))
            {
                System::GC::KeepAlive(this);
                return numVal->Data.ip;
            }
            EFI_THROW_NORETURN("argument function error", 1);
            return 0.0;
        }

        void invoke_dbl_to_cplx(Quire::Efi::Managed::mcComplex& result, double value)
        {
            m_arg->Data.rp = value;
            if (Quire::Mcd::NumVal^ numVal = dynamic_cast<Quire::Mcd::NumVal^>(m_f(m_arg)))
            {
                result.alignment = numVal->Data.rp;
                result.padding = numVal->Data.ip;
                System::GC::KeepAlive(this);
                return;
            }
            EFI_THROW_NORETURN("argument function error", 1);
        }

        void invoke_cplx_to_cplx(Quire::Efi::Managed::mcComplex& result,
            const Quire::Efi::Managed::mcComplex& value)
        {
            m_arg->Data.rp = value.alignment;
            m_arg->Data.ip = value.padding;
            if (Quire::Mcd::NumVal^ numVal = dynamic_cast<Quire::Mcd::NumVal^>(m_f(m_arg)))
            {
                result.alignment = numVal->Data.rp;
                result.padding = numVal->Data.ip;
                System::GC::KeepAlive(this);
                return;
            }
            EFI_THROW_NORETURN("argument function error", 1);
        }

    public:
        static delegate_dbl_to_obj^ dbl_to_obj(Quire::Mpl::Run::Function^ f, Quire::Mcd::Dim^ d)
        {
            Fdelegate^ instance = gcnew Fdelegate(f, d);
            return gcnew delegate_dbl_to_obj(instance, &Fdelegate::invoke_dbl_to_obj);
        }

        static delegate_dbl_to_obj^ dbl_to_obj(Quire::Mpl::Run::Function^ f)
        {
            Fdelegate^ instance = gcnew Fdelegate(f, nullptr);
            return gcnew delegate_dbl_to_obj(instance, &Fdelegate::invoke_dbl_to_obj);
        }

        static delegate_dbl_to_dbl^ dbl_to_dbl_pure(Quire::Mpl::Run::Function^ f, Quire::Mcd::Dim^ d)
        {
            Fdelegate^ instance = gcnew Fdelegate(f, d);
            return gcnew delegate_dbl_to_dbl(instance, &Fdelegate::invoke_dbl_to_dbl_pure);
        }

        static delegate_dbl_to_dbl^ dbl_to_dbl_pure(Quire::Mpl::Run::Function^ f)
        {
            Fdelegate^ instance = gcnew Fdelegate(f, nullptr);
            return gcnew delegate_dbl_to_dbl(instance, &Fdelegate::invoke_dbl_to_dbl_pure);
        }

        static delegate_dbl_to_dbl^ dbl_to_dbl(Quire::Mpl::Run::Function^ f, Quire::Mcd::Dim^ d)
        {
            Fdelegate^ instance = gcnew Fdelegate(f, d);
            return gcnew delegate_dbl_to_dbl(instance, &Fdelegate::invoke_dbl_to_dbl);
        }

        static delegate_dbl_to_dbl^ dbl_to_dbl(Quire::Mpl::Run::Function^ f)
        {
            Fdelegate^ instance = gcnew Fdelegate(f, nullptr);
            return gcnew delegate_dbl_to_dbl(instance, &Fdelegate::invoke_dbl_to_dbl);
        }

        static delegate_dbl_to_dbl^ dbl_to_dbl_img(Quire::Mpl::Run::Function^ f, Quire::Mcd::Dim^ d)
        {
            Fdelegate^ instance = gcnew Fdelegate(f, d);
            return gcnew delegate_dbl_to_dbl(instance, &Fdelegate::invoke_dbl_to_dbl_img);
        }

        static delegate_dbl_to_dbl^ dbl_to_dbl_img(Quire::Mpl::Run::Function^ f)
        {
            Fdelegate^ instance = gcnew Fdelegate(f, nullptr);
            return gcnew delegate_dbl_to_dbl(instance, &Fdelegate::invoke_dbl_to_dbl_img);
        }

        static delegate_dbl_to_cplx^ dbl_to_cplx(Quire::Mpl::Run::Function^ f, Quire::Mcd::Dim^ d)
        {
            Fdelegate^ instance = gcnew Fdelegate(f, d);
            return gcnew delegate_dbl_to_cplx(instance, &Fdelegate::invoke_dbl_to_cplx);
        }

        static delegate_dbl_to_cplx^ dbl_to_cplx(Quire::Mpl::Run::Function^ f)
        {
            Fdelegate^ instance = gcnew Fdelegate(f, nullptr);
            return gcnew delegate_dbl_to_cplx(instance, &Fdelegate::invoke_dbl_to_cplx);
        }

        static delegate_cplx_to_cplx^ cplx_to_cplx(Quire::Mpl::Run::Function^ f, Quire::Mcd::Dim^ d)
        {
            Fdelegate^ instance = gcnew Fdelegate(f, d);
            return gcnew delegate_cplx_to_cplx(instance, &Fdelegate::invoke_cplx_to_cplx);
        }

        static delegate_cplx_to_cplx^ cplx_to_cplx(Quire::Mpl::Run::Function^ f)
        {
            Fdelegate^ instance = gcnew Fdelegate(f, nullptr);
            return gcnew delegate_cplx_to_cplx(instance, &Fdelegate::invoke_cplx_to_cplx);
        }
    };
}

namespace Quire::Native::Efiutl
{
    [Quire::Mirror::MirrorOfAttribute("PinnedArrayMemory, efiutl")]
    ref class PinnedArrayMemory
    {
    public:
        [Quire::Mirror::MirrorOfAttribute("PinnedArrayMemory+handle, efiutl")]
        value struct handle
        {
            void* m_pinnedPtr;
            System::Runtime::InteropServices::GCHandle m_handle;

            handle(System::Runtime::InteropServices::GCHandle value)
            {
                m_pinnedPtr = nullptr;
                m_handle = value;
            }
        };

        array<handle>^ m_handles;
        int m_index = -1;

        PinnedArrayMemory()
        {
        }

        void alloc_handles(int min_handles)
        {
            int count = min_handles + 8;
            array<handle>^ allocated = gcnew array<handle>(count);
            int previousLength = m_handles != nullptr ? m_handles->Length : 0;
            int index = 0;
            if (0 < previousLength)
            {
                do
                {
                    allocated[index] = m_handles[index];
                    index++;
                }
                while (index < previousLength);
            }

            m_handles = allocated;
            int offset = previousLength;
            if (previousLength < count)
            {
                do
                {
                    System::Runtime::InteropServices::GCHandle pinned =
                        System::Runtime::InteropServices::GCHandle::Alloc(nullptr,
                            System::Runtime::InteropServices::GCHandleType::Pinned);
                    m_handles[offset].m_handle = pinned;
                    offset++;
                }
                while (offset < count);
            }
        }

        handle% ensure_handle()
        {
            m_index++;
            if (m_handles == nullptr || m_index >= m_handles->Length)
            {
                alloc_handles(m_index * 2);
            }

            return m_handles[m_index];
        }

        double* pin(array<double>^ values, int offset)
        {
            pin_ptr<double> pinned = &values[offset];
            handle% entry = ensure_handle();
            void* pinnedPointer;
            if (offset == 0)
            {
                pinnedPointer = pinned;
            }
            else
            {
                pinnedPointer = nullptr;
            }
            entry.m_pinnedPtr = pinnedPointer;
            entry.m_handle.Target = values;
            return pinned;
        }

        void free_handles()
        {
            int count = m_handles != nullptr ? m_handles->Length : 0;
            int index = 0;
            if (0 < count)
            {
                do
                {
                    m_handles[index].m_handle.Target = nullptr;
                    m_handles[index].m_handle.Free();
                    index++;
                }
                while (index < count);
            }

            m_handles = nullptr;
        }

        array<double>^ lookup(double* address)
        {
            if (m_handles == nullptr)
            {
                return nullptr;
            }

            int index = m_handles->Length - 1;
            if (index >= 0)
            {
                do
                {
                    if (m_handles[index].m_pinnedPtr != address)
                    {
                        index += -1;
                        continue;
                    }

                    System::Object^ target = m_handles[index].m_handle.Target;
                    System::GC::KeepAlive(this);
                    return static_cast<array<double>^>(target);
                }
                while (index >= 0);
            }

            return nullptr;
        }

    };
}
