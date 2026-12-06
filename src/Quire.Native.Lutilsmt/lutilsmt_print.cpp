// LuPrintTraceback members of lutilsmt.dll that read or write only their own fields.

typedef void (*LuUserCallback)(void*);

class LuPrintTraceback {
public:
    virtual ~LuPrintTraceback();
    int GetCalls() const;
    void SetWait(int seconds);
    void SetUserCB(LuUserCallback callback, void* argument);
private:
    char reserved[0x58];
    int calls;
    int wait;
    char reserved2[0x8];
    LuUserCallback userCallback;
    void* userArgument;
};

int LuPrintTraceback::GetCalls() const
{
    return calls;
}

void LuPrintTraceback::SetWait(int seconds)
{
    if (seconds > 0) {
        wait = seconds;
    }
}

void LuPrintTraceback::SetUserCB(LuUserCallback callback, void* argument)
{
    if (callback) {
        userCallback = callback;
        userArgument = argument;
    }
}
