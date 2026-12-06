// btkInterface and btkIntfFactory members of dlmmgrmt.dll that read no other code of the DLL.

class btkInterface {
private:
    bool operator==(btkInterface const&);
};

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
