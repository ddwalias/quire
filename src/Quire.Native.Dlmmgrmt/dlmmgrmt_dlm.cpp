// btkDlmManager's nested list classes in dlmmgrmt.dll. Their destructors are not implemented yet: the original
// bodies are `ret 0` (C2 00 00), which no source shape tried so far produces (see the checkpoint).

class btkDlmManager {
public:
    class PathList {
    public:
        virtual ~PathList();
    };
    class PropertyList {
    public:
        virtual ~PropertyList();
    };
};
