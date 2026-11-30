import re
import sys


def park_method(path, header_regex, reason):
    """Replace the whole method whose header line matches header_regex with a blocked stub."""
    raw = open(path, encoding='utf-8', newline='').read()
    crlf = '\r\n' in raw
    t = raw.replace('\r\n', '\n')
    lines = t.split('\n')
    idx = [i for i, l in enumerate(lines) if re.search(header_regex, l) and l.startswith('    ') and not l.startswith('     ')]
    assert len(idx) == 1, (header_regex, idx)
    i = idx[0]
    depth = 0
    j = i
    started = False
    while True:
        depth += lines[j].count('{') - lines[j].count('}')
        if '{' in lines[j]:
            started = True
        if started and depth == 0:
            break
        j += 1
    header = lines[i].strip().rstrip('{').strip()
    stub = [
        '    [global::Quire.Mirror.MirrorStub]',
        '    [global::Quire.Mirror.MirrorBlocked("%s")]' % reason,
        '    ' + header + ' => throw global::Quire.Mirror.MirrorStub.NotImplemented();',
    ]
    lines[i:j + 1] = stub
    t = '\n'.join(lines)
    open(path, 'w', encoding='utf-8', newline='').write(t.replace('\n', '\r\n') if crlf else t)


if __name__ == '__main__':
    # usage: park.py <file.cs> <header-regex> <reason>
    park_method(sys.argv[1], sys.argv[2], sys.argv[3])
