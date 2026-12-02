#include <vcclr.h>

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
