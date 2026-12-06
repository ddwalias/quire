// btkThrJob and btkMemoryBase placement operators, and btkThrJobSet::LimitConcurrency with its C wrapper, of
// asyncoremt.dll. The placement operators return the storage they are given, and LimitConcurrency is ignored once
// the set's concurrency is fixed.

typedef unsigned long long size_t;

struct btkSysAllocatorBase;

template <class T>
class btkMemoryBase {
public:
    static void* operator new(size_t, void* where);
};

template <class T>
void* btkMemoryBase<T>::operator new(size_t, void* where)
{
    return where;
}

template class btkMemoryBase<btkSysAllocatorBase>;

class btkThrJob {
public:
    static void* operator new(size_t, void* where);
};

void* btkThrJob::operator new(size_t, void* where)
{
    return where;
}

class btkThrJobSet {
public:
    void LimitConcurrency(int limit);

private:
    char reserved[0x3F];
    bool concurrencyFixed;
    char reserved2[0x12];
    short concurrencyLimit;
};

void btkThrJobSet::LimitConcurrency(int limit)
{
    if (concurrencyFixed) {
        return;
    }
    if (limit >= -255 && limit <= 255) {
        concurrencyLimit = static_cast<short>(limit);
    }
}

extern "C" int btkThrJobSet_LimitConcurrency(btkThrJobSet* set, int limit)
{
    if (!set) {
        return 0;
    }
    set->LimitConcurrency(limit);
    return 1;
}
