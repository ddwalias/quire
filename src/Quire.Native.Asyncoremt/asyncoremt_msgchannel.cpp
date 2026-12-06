// btkMsgChannel members of asyncoremt.dll that report a fixed result.

enum BtkErrorT {};

class btkMsgChannel {
public:
    virtual BtkErrorT EnableTunneling();
};

BtkErrorT btkMsgChannel::EnableTunneling()
{
    return static_cast<BtkErrorT>(0x22);
}
