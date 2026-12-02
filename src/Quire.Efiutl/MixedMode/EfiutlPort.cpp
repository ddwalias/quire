#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#include <sdkddkver.h>

#pragma warning(disable: 4100)
#pragma warning(disable: 4018)

namespace Efi {
    __declspec(noinline) void Throw(System::String^ message, unsigned __int64 code);
}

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
    };

}}}

namespace Efi {
    __declspec(noinline) void Throw(System::String^ message, unsigned __int64 code)
    {
        Quire::Mpl::Run::AppException::Raise(message, static_cast<unsigned int>(code));
    }
}
