// Copy assignments of srvcmgrmt.dll's message and parameter records. Each copies the record's data members and
// returns the target; the vtable pointer at +0x0 (where the record is polymorphic) is not part of the copy.

#include <cstdint>

struct Block16 {
    std::uint64_t low;
    std::uint64_t high;
};

struct PsClientIdT {
    char reserved[8];
    Block16 id;
    std::uint64_t serial;

    PsClientIdT& operator=(const PsClientIdT& other);
};

struct SvcMsgExposeServiceT {
    char reserved[8];
    std::uint64_t service;
    Block16 exposure;

    SvcMsgExposeServiceT& operator=(const SvcMsgExposeServiceT& other);
};

struct SvcMsgSpawnedProcessInfoT {
    char reserved[8];
    unsigned int processId;
    std::uint64_t startTime;

    SvcMsgSpawnedProcessInfoT& operator=(const SvcMsgSpawnedProcessInfoT& other);
};

struct SvcMsgClientSelfIdT {
    char reserved[0x10];
    Block16 id;
    std::uint64_t clientPeer;

    SvcMsgClientSelfIdT& operator=(const SvcMsgClientSelfIdT& other);
};

struct SvcMsgWorkInfoT {
    char reserved[8];
    Block16 id;
    char unusedAfterId[8];
    std::uint64_t params;
    bool hasParams;

    SvcMsgWorkInfoT& operator=(const SvcMsgWorkInfoT& other);
};

struct SvcMsgWorkProgressT {
    char reserved[8];
    Block16 id;
    std::uint64_t progress;
    bool done;

    SvcMsgWorkProgressT& operator=(const SvcMsgWorkProgressT& other);
};

struct WrkParamsT {
    Block16 first;
    Block16 second;
    Block16 third;

    WrkParamsT& operator=(const WrkParamsT& other);
};

struct SvcMsgSetupParamsT {
    char reserved[8];
    std::uint64_t params;
    int count;
    bool flag;

    SvcMsgSetupParamsT& operator=(const SvcMsgSetupParamsT& other);
};

struct SvcMsgErrorInfoT {
    char reserved[8];
    int errorCode;
    int errorSubcode;
    std::uint64_t message;
    bool flag;

    SvcMsgErrorInfoT& operator=(const SvcMsgErrorInfoT& other);
};

struct SvcWrkParamsT {
    char reserved[8];
    std::uint64_t params;
    bool flag;

    SvcWrkParamsT& operator=(const SvcWrkParamsT& other);
};

struct SvcMsgWorkerFailedT {
    char reserved[8];
    unsigned int status;
    std::uint64_t message;
    bool flag;

    SvcMsgWorkerFailedT& operator=(const SvcMsgWorkerFailedT& other);
};

struct SvcMsgDatasetInfoT {
    char reserved[0x10];
    std::uint64_t datasetInfo;
    bool flag;

    SvcMsgDatasetInfoT& operator=(const SvcMsgDatasetInfoT& other);
};

struct SvcMsgPairInfoDataT {
    char reserved[0x10];
    std::uint64_t peer;
    int count;
    bool flag;
    std::uint64_t data;

    SvcMsgPairInfoDataT& operator=(const SvcMsgPairInfoDataT& other);
};

struct SvcMsgWorkDoneT {
    char reserved[8];
    Block16 id;
    int error;
    std::uint64_t message;
    bool flag;

    SvcMsgWorkDoneT& operator=(const SvcMsgWorkDoneT& other);
};

PsClientIdT& PsClientIdT::operator=(const PsClientIdT& other)
{
    id = other.id;
    serial = other.serial;
    return *this;
}

SvcMsgExposeServiceT& SvcMsgExposeServiceT::operator=(const SvcMsgExposeServiceT& other)
{
    service = other.service;
    exposure = other.exposure;
    return *this;
}

SvcMsgSpawnedProcessInfoT& SvcMsgSpawnedProcessInfoT::operator=(const SvcMsgSpawnedProcessInfoT& other)
{
    processId = other.processId;
    startTime = other.startTime;
    return *this;
}

SvcMsgClientSelfIdT& SvcMsgClientSelfIdT::operator=(const SvcMsgClientSelfIdT& other)
{
    id = other.id;
    clientPeer = other.clientPeer;
    return *this;
}

SvcMsgWorkInfoT& SvcMsgWorkInfoT::operator=(const SvcMsgWorkInfoT& other)
{
    id = other.id;
    params = other.params;
    hasParams = other.hasParams;
    return *this;
}

SvcMsgWorkProgressT& SvcMsgWorkProgressT::operator=(const SvcMsgWorkProgressT& other)
{
    id = other.id;
    progress = other.progress;
    done = other.done;
    return *this;
}

WrkParamsT& WrkParamsT::operator=(const WrkParamsT& other)
{
    first = other.first;
    second = other.second;
    third = other.third;
    return *this;
}

SvcMsgSetupParamsT& SvcMsgSetupParamsT::operator=(const SvcMsgSetupParamsT& other)
{
    params = other.params;
    count = other.count;
    flag = other.flag;
    return *this;
}

SvcMsgErrorInfoT& SvcMsgErrorInfoT::operator=(const SvcMsgErrorInfoT& other)
{
    errorCode = other.errorCode;
    errorSubcode = other.errorSubcode;
    message = other.message;
    flag = other.flag;
    return *this;
}

SvcWrkParamsT& SvcWrkParamsT::operator=(const SvcWrkParamsT& other)
{
    params = other.params;
    flag = other.flag;
    return *this;
}

SvcMsgWorkerFailedT& SvcMsgWorkerFailedT::operator=(const SvcMsgWorkerFailedT& other)
{
    status = other.status;
    message = other.message;
    flag = other.flag;
    return *this;
}

SvcMsgDatasetInfoT& SvcMsgDatasetInfoT::operator=(const SvcMsgDatasetInfoT& other)
{
    datasetInfo = other.datasetInfo;
    flag = other.flag;
    return *this;
}

SvcMsgPairInfoDataT& SvcMsgPairInfoDataT::operator=(const SvcMsgPairInfoDataT& other)
{
    peer = other.peer;
    count = other.count;
    flag = other.flag;
    data = other.data;
    return *this;
}

SvcMsgWorkDoneT& SvcMsgWorkDoneT::operator=(const SvcMsgWorkDoneT& other)
{
    id = other.id;
    error = other.error;
    message = other.message;
    flag = other.flag;
    return *this;
}
