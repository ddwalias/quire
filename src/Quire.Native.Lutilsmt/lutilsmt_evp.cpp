// LuIntegratedEvp members of lutilsmt.dll that read no other code of the DLL.

#include <Windows.h>

enum NtfTypeT {};

class LuIntegratedEvp {
public:
    virtual ~LuIntegratedEvp();
    virtual bool LocalMessageProcess(MSG);
    virtual NtfTypeT getNtfType();
private:
    virtual unsigned int GetAllowedMsgTypes() const;
    virtual bool MsgProcessingIsActive() const;
    virtual bool MsgProcessingIsPending() const;
    bool hasMessageTypes;
    bool msgProcessingActive;
    bool msgProcessingPending;
};

bool LuIntegratedEvp::LocalMessageProcess(MSG)
{
    return false;
}

NtfTypeT LuIntegratedEvp::getNtfType()
{
    return static_cast<NtfTypeT>(0);
}

unsigned int LuIntegratedEvp::GetAllowedMsgTypes() const
{
    return hasMessageTypes ? 0x4FF : 0;
}

bool LuIntegratedEvp::MsgProcessingIsActive() const
{
    return msgProcessingActive;
}

bool LuIntegratedEvp::MsgProcessingIsPending() const
{
    return msgProcessingPending;
}
