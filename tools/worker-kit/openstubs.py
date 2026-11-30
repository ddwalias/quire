import glob, re, os, sys
# usage: openstubs.py <project dir, e.g. src/Quire> [file-name-regex]
root = sys.argv[1]
mine = re.compile(sys.argv[2] if len(sys.argv) > 2 else '.')
for f in sorted(glob.glob(root + '/Generated/Mirror/*.g.cs') + glob.glob(root + '/Mirrored/*.cs')):
    n = os.path.basename(f)
    if not mine.match(n):
        continue
    L = open(f, encoding='utf-8').read().split('\n')
    for i, l in enumerate(L):
        if 'MirrorStub' in l and 'MirrorStub.NotImplemented' not in l:
            blk = 'MirrorBlocked' in l or 'MirrorBlocked' in L[i + 1]
            if not blk:
                print(n, '|', L[i + 1].strip()[:140])
        elif 'MirrorStub.NotImplemented' in l and 'MirrorStub' not in L[i - 1] and 'MirrorBlocked' not in L[i - 1] and 'MirrorBlocked' not in l:
            print(n, '| (no attr)', l.strip()[:140])
