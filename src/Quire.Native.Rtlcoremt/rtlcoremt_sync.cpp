// Synchronization wrappers of rtlcoremt.dll. Each keeps a state byte at offset 0; the bits set in 0xa0
// name the kind of primitive the object owns. Every wrapper has placement operators that return the
// address they are given and do nothing on delete.

class btkCondVariable {
public:
    static void* operator new(unsigned __int64 size, void* where);
    static void operator delete(void* pointer, void* where);
    bool DoesOwnCV() const;

private:
    bool operator==(btkCondVariable const& other);
    unsigned char state;
};

class btkReRWLock {
public:
    static void* operator new(unsigned __int64 size, void* where);
    static void operator delete(void* pointer, void* where);

private:
    bool operator==(btkReRWLock const& other);
    unsigned char state;
};

class btkSRWLock {
public:
    static void* operator new(unsigned __int64 size, void* where);
    static void operator delete(void* pointer, void* where);
    bool DoesOwnRWLock() const;

private:
    bool operator==(btkSRWLock const& other);
    unsigned char state;
};

class btkThrMutex {
public:
    static void* operator new(unsigned __int64 size, void* where);
    static void operator delete(void* pointer, void* where);
    bool DoesOwnMutex() const;

private:
    bool operator==(btkThrMutex const& other);
    unsigned char state;
};

class btkTlsKey {
public:
    static void* operator new(unsigned __int64 size, void* where);
    static void operator delete(void* pointer, void* where);
    bool DoesOwnKey() const;

private:
    bool operator==(btkTlsKey const& other);
    unsigned char state;
};

class btkCbStack {
public:
    void Clear();

private:
    int count;
};

void* btkCondVariable::operator new(unsigned __int64 size, void* where)
{
    (void)size;
    return where;
}

void btkCondVariable::operator delete(void* pointer, void* where)
{
    (void)pointer;
    (void)where;
}

void* btkReRWLock::operator new(unsigned __int64 size, void* where)
{
    (void)size;
    return where;
}

void btkReRWLock::operator delete(void* pointer, void* where)
{
    (void)pointer;
    (void)where;
}

void* btkSRWLock::operator new(unsigned __int64 size, void* where)
{
    (void)size;
    return where;
}

void btkSRWLock::operator delete(void* pointer, void* where)
{
    (void)pointer;
    (void)where;
}

void* btkThrMutex::operator new(unsigned __int64 size, void* where)
{
    (void)size;
    return where;
}

void btkThrMutex::operator delete(void* pointer, void* where)
{
    (void)pointer;
    (void)where;
}

void* btkTlsKey::operator new(unsigned __int64 size, void* where)
{
    (void)size;
    return where;
}

void btkTlsKey::operator delete(void* pointer, void* where)
{
    (void)pointer;
    (void)where;
}

bool btkCondVariable::DoesOwnCV() const
{
    return (state & 0xa0) == 0xa0;
}

bool btkTlsKey::DoesOwnKey() const
{
    return (state & 0xa0) == 0xa0;
}

bool btkThrMutex::DoesOwnMutex() const
{
    return (state & 0xa0) == 0xa0;
}

bool btkSRWLock::DoesOwnRWLock() const
{
    return (state & 0xa0) == 0xa0;
}

void btkCbStack::Clear()
{
    count = 0;
}
bool btkCondVariable::operator==(btkCondVariable const& other)
{
    (void)other;
    return false;
}

bool btkReRWLock::operator==(btkReRWLock const& other)
{
    (void)other;
    return false;
}

bool btkSRWLock::operator==(btkSRWLock const& other)
{
    (void)other;
    return false;
}

bool btkThrMutex::operator==(btkThrMutex const& other)
{
    (void)other;
    return false;
}

bool btkTlsKey::operator==(btkTlsKey const& other)
{
    (void)other;
    return false;
}
