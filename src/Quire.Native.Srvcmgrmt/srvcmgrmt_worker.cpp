// Worker lifecycle predicates of srvcmgrmt.dll (btkWorkerBase). The state word is at +0x18; the members before it are
// not modelled here.

enum btkWorkerState : int {
    btkWorkerStateNew = 0,
    btkWorkerStateStarted = 1,
    btkWorkerStateWaitingForData = 2,
    btkWorkerStateLoadingData = 3,
    btkWorkerStateWaitingForInput = 4,
    btkWorkerStateGettingInput = 5,
    btkWorkerStateProcessing = 6,
    btkWorkerStateDoneWorking = 7,
    btkWorkerStateStopping = 8,
    btkWorkerStateIdle = 9,
    btkWorkerStateFinished = 10,
    btkWorkerStateFailed = -1,
};

class btkWorkerBase {
    char reserved[0x18];
    btkWorkerState state;

private:
    bool IsDoneWorking() const;
    bool IsEnded() const;
    bool IsFailed() const;
    bool IsFinished() const;
    bool IsGettingInput() const;
    bool IsIdle() const;
    bool IsLoadingData() const;
    bool IsNew() const;
    bool IsProcessing() const;
    bool IsStarted() const;
    bool IsStopping() const;
    bool IsWaitingForData() const;
    bool IsWaitingForInput() const;
};

bool btkWorkerBase::IsDoneWorking() const { return state == btkWorkerStateDoneWorking; }
bool btkWorkerBase::IsEnded() const { return state == btkWorkerStateFinished || state == btkWorkerStateFailed; }
bool btkWorkerBase::IsFailed() const { return state == btkWorkerStateFailed; }
bool btkWorkerBase::IsFinished() const { return state == btkWorkerStateFinished; }
bool btkWorkerBase::IsGettingInput() const { return state == btkWorkerStateGettingInput; }
bool btkWorkerBase::IsIdle() const { return state == btkWorkerStateIdle; }
bool btkWorkerBase::IsLoadingData() const { return state == btkWorkerStateLoadingData; }
bool btkWorkerBase::IsNew() const { return state == btkWorkerStateNew; }
bool btkWorkerBase::IsProcessing() const { return state == btkWorkerStateProcessing; }
bool btkWorkerBase::IsStarted() const { return state == btkWorkerStateStarted; }
bool btkWorkerBase::IsStopping() const { return state == btkWorkerStateStopping; }
bool btkWorkerBase::IsWaitingForData() const { return state == btkWorkerStateWaitingForData; }
bool btkWorkerBase::IsWaitingForInput() const { return state == btkWorkerStateWaitingForInput; }
