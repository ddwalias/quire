// Thread environment and context flags of rtlcoremt.dll. Each class declares only the words its accessors
// touch; the other bytes of the layout are reserved padding. Flag bits are set and cleared with single
// read-modify-write instructions, as the original does.

class btkThrEnv {
public:
    void Setup();
    void SetForeignThread();
    void ClearForeignThread();
    void SetHasNREvCtx();
    void ClearHasNREvCtx();
    void SetInsideEvDispatch();
    void ClearInsideEvDispatch();
    void SetInsideEvPump();
    void ClearInsideEvPump();
    void SetInsideNREvCtx();
    void ClearInsideNREvCtx();
    bool HasNREvCtx() const;
    bool IsForeignThread() const;
    bool IsInsideEvDispatch() const;
    bool IsInsideEvPump() const;
    bool IsInsideNREvCtx() const;

private:
    unsigned char reserved[0x1c];
    int flags;
};

class btkThrCtx {
public:
    void SetThrTsdHooked();
    void ClearThrTsdHooked();
    void SetTjpBound();
    void ClearTjpBound();
    void SetTjpWokeUp();
    void ClearTjpWokeUp();
    bool IsThrTsdHooked() const;
    bool IsTjpBound() const;
    bool IsTjpWokeUp() const;
    bool IsTjpThread() const;

private:
    unsigned char reserved0[0x04];
    int refCount;
    unsigned char reserved1[0x08];
    int flags;
    unsigned char reserved2[0xe0 - 0x14];
    int tjpEarlier;
    unsigned char reserved3[0x100 - 0xe4];
    int tjpLater;
};

void btkThrEnv::Setup()
{
}

void btkThrEnv::SetForeignThread()
{
    flags |= 0x20;
}

void btkThrEnv::ClearForeignThread()
{
    flags &= ~0x20;
}

void btkThrEnv::SetHasNREvCtx()
{
    flags |= 0x02;
}

void btkThrEnv::ClearHasNREvCtx()
{
    flags &= ~0x02;
}

void btkThrEnv::SetInsideEvDispatch()
{
    flags |= 0x10;
}

void btkThrEnv::ClearInsideEvDispatch()
{
    flags &= ~0x10;
}

void btkThrEnv::SetInsideEvPump()
{
    flags |= 0x08;
}

void btkThrEnv::ClearInsideEvPump()
{
    flags &= ~0x08;
}

void btkThrEnv::SetInsideNREvCtx()
{
    flags |= 0x04;
}

void btkThrEnv::ClearInsideNREvCtx()
{
    flags &= ~0x04;
}

bool btkThrEnv::HasNREvCtx() const
{
    return (flags & 0x02) != 0;
}

bool btkThrEnv::IsForeignThread() const
{
    return (flags & 0x20) != 0;
}

bool btkThrEnv::IsInsideEvDispatch() const
{
    return (flags & 0x10) != 0;
}

bool btkThrEnv::IsInsideEvPump() const
{
    return (flags & 0x08) != 0;
}

bool btkThrEnv::IsInsideNREvCtx() const
{
    return (flags & 0x04) != 0;
}

void btkThrCtx::SetThrTsdHooked()
{
    flags |= 0x04;
}

void btkThrCtx::ClearThrTsdHooked()
{
    flags &= ~0x04;
}

void btkThrCtx::SetTjpBound()
{
    flags |= 0x02;
}

void btkThrCtx::ClearTjpBound()
{
    flags &= ~0x02;
}

void btkThrCtx::SetTjpWokeUp()
{
    flags |= 0x08;
}

void btkThrCtx::ClearTjpWokeUp()
{
    flags &= ~0x08;
}

bool btkThrCtx::IsThrTsdHooked() const
{
    return (flags & 0x04) != 0;
}

bool btkThrCtx::IsTjpBound() const
{
    return (flags & 0x02) != 0;
}

bool btkThrCtx::IsTjpWokeUp() const
{
    return (flags & 0x08) != 0;
}

bool btkThrCtx::IsTjpThread() const
{
    return tjpEarlier < tjpLater;
}
