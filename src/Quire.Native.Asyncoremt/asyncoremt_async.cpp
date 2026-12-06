// btkAsyncDoneQueue members of asyncoremt.dll that read only the done state.

class btkAsyncDoneQueue {
public:
    bool IsPending() const;
private:
    virtual void OnSignalHandler(void*);
    char reserved[0x20];
    int doneState;
};

bool btkAsyncDoneQueue::IsPending() const
{
    return doneState == 0;
}
