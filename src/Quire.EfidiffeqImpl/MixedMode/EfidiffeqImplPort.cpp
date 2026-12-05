#include <vcclr.h>

#pragma warning(disable: 4100)
#pragma warning(disable: 4701)
// C4702: EFI_THROW_NORETURN makes the original's dead return statements unreachable.
#pragma warning(disable: 4702)
// Fallback throw with no code after it: without __assume(0) MSVC adds GC.KeepAlive(this) at the epilogue
// (IL check). Efi::Throw stays a plain void call.
#define EFI_THROW_NORETURN(message, code) do { ::Efi::Throw(message, code); __assume(0); } while (0)

namespace Efi
{
    __declspec(noinline) void Throw(System::String^ message, unsigned __int64 code)
    {
        Quire::Mpl::Run::AppException::Raise(message, static_cast<unsigned int>(code));
    }

    namespace Error
    {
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
                EFI_THROW_NORETURN(message, param);
            }

            return result;
        }
    }
}

__declspec(noinline) Quire::Mcd::NumVal^ is_num(System::Object^ value)
{
    Quire::Mcd::NumVal^ number = dynamic_cast<Quire::Mcd::NumVal^>(value);
    if (number != nullptr && number->Data.ip == 0.0)
    {
        return number;
    }

    System::String^ isString = static_cast<Quire::Mcd::DimVal^>(value)->IsString;
    if (isString && isString->Equals("NA"))
    {
        return nullptr;
    }

    Efi::Throw("invalid bc_func matrix", 9);
    return nullptr;
}

namespace Quire::Mcd
{
    [Quire::Mirror::MirrorOfAttribute("Mcd.EnforceOrder, efidiffeq_")]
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

namespace Quire::Native::EfidiffeqImpl
{
    [Quire::Mirror::MirrorOfAttribute("PdeDims, efidiffeq_")]
    ref class PdeDims
    {
    private:
        int to_int(System::Object^ value)
        {
            Quire::Mcd::NumVal^ number = dynamic_cast<Quire::Mcd::NumVal^>(value);
            if (number != nullptr && number->IsInt != 0)
            {
                int result = static_cast<int>(number->Real);
                System::GC::KeepAlive(this);
                return result;
            }

            EFI_THROW_NORETURN("must be integer", static_cast<unsigned __int64>(-1));
            return 0;
        }

        Quire::Mcd::Dim^ get_dim(System::Object^ value)
        {
            Quire::Mcd::NumVal^ number = dynamic_cast<Quire::Mcd::NumVal^>(value);
            if (number == nullptr)
            {
                ::Efi::Throw("must be real", 0);
            }

            System::GC::KeepAlive(this);
            return number->m_dim;
        }

        Quire::Mcd::MatDim^ get_matdim(System::Object^ value)
        {
            Quire::Mcd::MatVal^ matrix = dynamic_cast<Quire::Mcd::MatVal^>(value);
            if (matrix == nullptr)
            {
                if (Quire::Mcd::NumVal^ number = dynamic_cast<Quire::Mcd::NumVal^>(value))
                {
                    matrix = Quire::Mcd::MatVal::Singleton(number);
                }
                else
                {
                    ::Efi::Throw("function value mismatch", 0);
                }
            }

            Quire::Mcd::MatDim^ result = Quire::Mcd::MatDim::make(matrix);
            System::GC::KeepAlive(this);
            return result;
        }

    public:
        Quire::Mcd::Dim^ m_xdim;
        Quire::Mcd::Dim^ m_tdim;
        Quire::Mcd::MatDim^ m_udim;
        Quire::Mcd::MatDim^ m_uxdim;
        Quire::Mcd::MatDim^ m_uxxdim;
        Quire::Mcd::MatDim^ m_vdim;
        int m_num_pde;
        Quire::Mcd::MatVal^ m_boundary_cond;

        PdeDims(System::Object^ left, System::Object^ right, System::Object^ start_time,
            System::Object^ end_time, Quire::Mpl::Run::Function^ pinit_func, System::Object^ oinit_vec,
            int num_pde, System::Object^ boundary_cond)
            : m_num_pde(num_pde), m_boundary_cond(dynamic_cast<Quire::Mcd::MatVal^>(boundary_cond))
        {
            Quire::Efi::Core::sub(right, left);
            Quire::Efi::Core::sub(end_time, start_time);
            Quire::Mcd::NumVal^ leftNumber = dynamic_cast<Quire::Mcd::NumVal^>(left);
            if (leftNumber == nullptr)
            {
                EFI_THROW_NORETURN("must be real", 0);
            }
            System::GC::KeepAlive(this);
            m_xdim = leftNumber->m_dim;
            Quire::Mcd::NumVal^ startNumber = dynamic_cast<Quire::Mcd::NumVal^>(start_time);
            if (startNumber == nullptr)
            {
                EFI_THROW_NORETURN("must be real", 0);
            }
            System::GC::KeepAlive(this);
            m_tdim = startNumber->m_dim;
            System::Object^ obj = pinit_func->DynCall(left);
            m_udim = get_matdim(obj);
            Quire::Mcd::NumVal^ unit = gcnew Quire::Mcd::NumVal(1.0);
            unit->m_dim = m_xdim;
            System::Object^ obj2 = Quire::Efi::Matrix::div(obj, unit);
            m_uxdim = get_matdim(obj2);
            System::Object^ m = Quire::Efi::Matrix::div(obj2, unit);
            m_uxxdim = get_matdim(m);
            if (oinit_vec != nullptr)
            {
                m_vdim = get_matdim(oinit_vec);
            }
        }

        Quire::Mcd::Dim^ GetXDim() { return m_xdim; }
        Quire::Mcd::Dim^ GetTDim() { return m_tdim; }
        Quire::Mcd::MatDim^ GetUDim() { return m_udim; }
        Quire::Mcd::MatDim^ GetUXDim() { return m_uxdim; }
        Quire::Mcd::MatDim^ GetUXXDim() { return m_uxxdim; }
        Quire::Mcd::MatDim^ GetVDim() { return m_vdim; }

        void CheckReturn(Quire::Mcd::MatVal^ matrix)
        {
            Quire::Mcd::NumVal^ unit = gcnew Quire::Mcd::NumVal(1.0);
            unit->m_dim = m_tdim;
            Quire::Mcd::MatDim^ dimensions = get_matdim(Quire::Efi::Matrix::mult(matrix, unit));
            int row = 0;
            if (0 < m_num_pde)
            {
                do
                {
                    Quire::Mcd::Dim^ expected = m_udim->dim(row, 0);
                    Quire::Mcd::Dim^ actual = dimensions->dim(row, 0);
                    Quire::Mcd::Dim::Eq(actual, expected, static_cast<unsigned int>(-1));
                    row++;
                }
                while (row < m_num_pde);
            }

            System::GC::KeepAlive(this);
        }

        void CheckDirichlet(Quire::Mcd::MatVal^ matrix, int col)
        {
            int index = 0;
            Quire::Mcd::MatDim^ dimensions = get_matdim(matrix);
            int row = 0;
            if (0 < m_boundary_cond->Rows)
            {
                do
                {
                    Quire::Mcd::MatVal^ boundaryCondition = m_boundary_cond;
                    int condition = to_int(boundaryCondition->mcd_get_2(row, col));
                    if (condition == 2 || condition == 4)
                    {
                        Quire::Mcd::Dim^ expected = m_udim->dim(row, 0);
                        int current = index;
                        index++;
                        Quire::Mcd::Dim^ actual = dimensions->dim(current, 0);
                        Quire::Mcd::Dim::Eq(expected, actual, static_cast<unsigned int>(-1));
                    }

                    row++;
                }
                while (row < m_boundary_cond->Rows);
            }

            System::GC::KeepAlive(this);
        }

        void CheckNeumann(Quire::Mcd::MatVal^ matrix, int col)
        {
            int index = 0;
            Quire::Mcd::NumVal^ unit = gcnew Quire::Mcd::NumVal(1.0);
            unit->m_dim = m_xdim;
            Quire::Mcd::MatDim^ dimensions = get_matdim(Quire::Efi::Matrix::mult(matrix, unit));
            int row = 0;
            if (0 < m_boundary_cond->Rows)
            {
                do
                {
                    Quire::Mcd::MatVal^ boundaryCondition = m_boundary_cond;
                    int condition = to_int(boundaryCondition->mcd_get_2(row, col));
                    if (condition == 3 || condition == 4)
                    {
                        Quire::Mcd::Dim^ expected = m_udim->dim(row, 0);
                        int current = index;
                        index++;
                        Quire::Mcd::Dim^ actual = dimensions->dim(current, 0);
                        Quire::Mcd::Dim::Eq(expected, actual, static_cast<unsigned int>(-1));
                    }

                    row++;
                }
                while (row < m_boundary_cond->Rows);
            }

            System::GC::KeepAlive(this);
        }
    };
}

namespace Quire::Efi
{
    [Quire::Mirror::MirrorOfAttribute("Efi.DiffEq, efidiffeq_")]
    public value struct DiffEq
    {
    public:
        [Quire::Mirror::MirrorStubAttribute]
        __declspec(noinline)
        static System::Object^ radau5(System::Object^ A_0, System::Object^ A_1, System::Object^ A_2,
            System::Object^ A_3, Quire::Mpl::Run::Function^ A_4, System::Object^ opt1,
            System::Object^ opt2, System::Object^ opt3)
        {
            throw Quire::Mirror::MirrorStub::NotImplemented();
        }

        static System::Object^ radau5_SB(System::Object^ A_0, System::Object^ A_1,
            System::Object^ A_2, System::Object^ A_3, System::Object^ A_4,
            Quire::Mpl::Run::Function^ A_5, System::Object^ A_6, System::Object^ A_7)
        {
            int num = ::Efi::Error::as_int(A_4, static_cast<unsigned int>(-1), "must be integer");
            int num2 = 1;
            if (Quire::Mcd::MatVal^ matrix = dynamic_cast<Quire::Mcd::MatVal^>(A_0))
            {
                num2 = matrix->Rows;
            }

            Quire::Mcd::MatVal^ matVal2 = nullptr;
            if (num != 0)
            {
                int num3 = num2;
                matVal2 = gcnew Quire::Mcd::MatVal(num3, num3);
                int num4 = 0;
                if (0 < num2)
                {
                    do
                    {
                        int num5 = 0;
                        do
                        {
                            if (num4 == num5 && num4 < num2 - num)
                            {
                                matVal2->mcd_set_2(num4, num5, gcnew Quire::Mcd::NumVal(1));
                            }
                            else
                            {
                                matVal2->mcd_set_2(num4, num5, gcnew Quire::Mcd::NumVal());
                            }

                            num5++;
                        }
                        while (num5 < num2);

                        num4++;
                    }
                    while (num4 < num2);
                }
            }

            array<System::Object^>^ arguments = gcnew array<System::Object^>(2);
            arguments[0] = matVal2;
            arguments[1] = A_6;
            return radau5(A_0, A_1, A_2, A_7, A_5, matVal2, A_6, nullptr);
        }

        static Quire::Mcd::MatVal^ numol_help2(int column, System::String^ kind, System::Object^ value)
        {
            Quire::Mcd::MatVal^ matrix = ::Efi::Error::as_matrix(value, 9, "invalid bc_func matrix");
            if (matrix->Cols < 3)
            {
                ::Efi::Throw("invalid bc_func matrix", 9);
            }

            auto values = gcnew array<double>(matrix->Rows);
            int count = 0;
            int row = 0;
            Quire::Mcd::NumVal^ number = nullptr;
            System::String^ isString = nullptr;
            if (0 < matrix->Rows)
            {
                while (true)
                {
                    isString = static_cast<Quire::Mcd::DimVal^>(matrix->get_2(row, 2))->IsString;
                    if (isString)
                    {
                        number = ::is_num(matrix->get_2(row, column));
                        if (isString->Equals(kind) && number != nullptr)
                        {
                            values[count] = number->Data.rp;
                            count++;
                        }

                        row++;
                        if (row < matrix->Rows)
                        {
                            continue;
                        }

                        if (count == 0)
                        {
                            break;
                        }

                        return gcnew Quire::Mcd::MatVal(values, nullptr, count, 1, matrix->Rows);
                    }

                    ::Efi::Throw("invalid bc_func matrix", 9);
                    break;
                }
            }

            return gcnew Quire::Mcd::MatVal();
        }
    };
}
