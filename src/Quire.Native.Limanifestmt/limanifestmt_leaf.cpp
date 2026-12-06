// Leaf exports of limanifestmt.dll: a null-returning factory, copy assignments that return *this, constructors that
// only clear their own fields, and the repository singleton accessor.

#include <cstdint>

struct Block16 {
    std::uint64_t low;
    std::uint64_t high;
};

class liMfBuilder {
public:
    static liMfBuilder* CreateNew(const char*);
};

class liMfStmParser {
public:
    liMfStmParser& operator=(const liMfStmParser&);
};

struct MfSvcResolveT {
    char reserved[0x60];
    bool flag;

    MfSvcResolveT();
};

struct MfSWDBPkgBlobT {
    Block16 bytes;
    std::uint64_t length;

    MfSWDBPkgBlobT();
};

liMfBuilder* liMfBuilder::CreateNew(const char*) { return nullptr; }

liMfStmParser& liMfStmParser::operator=(const liMfStmParser&) { return *this; }

MfSvcResolveT::MfSvcResolveT() : flag(false) {}

MfSWDBPkgBlobT::MfSWDBPkgBlobT() : bytes{0, 0}, length(0) {}
