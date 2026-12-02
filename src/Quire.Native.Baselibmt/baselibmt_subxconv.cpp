class BtkSubXConv {
public:
    int rc;

    BtkSubXConv();
    void Cleanup() const;
    bool Is2BIG() const;
    bool IsRawOp() const;
    bool Prepare() const;
    void Set2BIG();
    bool Succeeded() const;
};

BtkSubXConv::BtkSubXConv() : rc(0) {}

void BtkSubXConv::Cleanup() const {}

bool BtkSubXConv::IsRawOp() const {
    return false;
}

bool BtkSubXConv::Is2BIG() const {
    return rc == -7;
}

bool BtkSubXConv::Prepare() const {
    return true;
}

void BtkSubXConv::Set2BIG() {
    rc = -7;
}

bool BtkSubXConv::Succeeded() const {
    return rc >= 0;
}
