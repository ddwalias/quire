// btkCommEndpoint members of asyncoremt.dll that read or set only its capability bits.

class btkCommEndpoint {
public:
    virtual ~btkCommEndpoint();
    bool IsInProcess() const;
    bool IsOnLAN() const;
    bool IsOnLocalMachine() const;
    bool IsOnWAN() const;
    bool IsSecure() const;
protected:
    void SetCapsBits(unsigned int bits);
private:
    char reserved[0x8];
    unsigned int capsBits;
};

bool btkCommEndpoint::IsInProcess() const
{
    return false;
}

bool btkCommEndpoint::IsOnLAN() const
{
    return (capsBits >> 1) & 1;
}

bool btkCommEndpoint::IsOnLocalMachine() const
{
    return capsBits & 1;
}

bool btkCommEndpoint::IsOnWAN() const
{
    return (capsBits & 3) != 0;
}

bool btkCommEndpoint::IsSecure() const
{
    return (capsBits >> 2) & 1;
}

void btkCommEndpoint::SetCapsBits(unsigned int bits)
{
    capsBits = bits;
}
