// btkInterface and btkIntfFactory members of dlmmgrmt.dll that read no other code of the DLL.

struct IntfFactoryEntryT;

class btkInterface {
public:
    void SetFactoryInfo(IntfFactoryEntryT* info);
protected:
    virtual void ReportFinished();
private:
    bool operator==(btkInterface const&);
    char reserved[0x8];
    IntfFactoryEntryT* factoryInfo;
};

void btkInterface::SetFactoryInfo(IntfFactoryEntryT* info)
{
    if (factoryInfo == nullptr) {
        factoryInfo = info;
    }
}

bool btkInterface::operator==(btkInterface const&)
{
    return false;
}

class btkIntfFactory {
private:
    bool operator==(btkIntfFactory const&);
};

bool btkIntfFactory::operator==(btkIntfFactory const&)
{
    return false;
}
