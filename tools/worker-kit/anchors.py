"""Closure/iterator ordinals the Mathcad type uses, keyed by owning member (for placing members so Roslyn reproduces them).

usage: anchors.py <assembly> <MathcadType>     -> JSON {memberName: ordinal}
Feed the JSON to layout.py.
"""
import json
import re
import sys

from _ref import reference

asm, ty = sys.argv[1:3]
tsv = reference(ty, asm, 'members.tsv')
il = reference(ty, asm, 'il')
rows = [line.rstrip('\n').split('\t') for line in open(tsv, encoding='utf-8') if not line.startswith('#')]
names = [row[2].split('`')[0] for row in rows]
anchors = {}
for name in names:
    m = re.match(r'<(.+?)>(?:b__|g__[^|]+\|)(\d+)_', name) or re.match(r'<(.+?)>d__(\d+)', name)
    if m:
        anchors.setdefault(m.group(1), int(m.group(2)))
current = None
for line in open(il, encoding='utf-8'):
    if re.match(r"\t\t(instance|static) ", line):
        m = re.search(r"(\S+) \(", line)
        if m:
            current = m.group(1).strip("'")
    for ordinal in re.findall(r"(?:<>c__DisplayClass|<[^>]+>d__)(\d+)(?:_\d+)?", line):
        if current and not current.startswith('<') and current not in ('.ctor', '.cctor'):
            anchors.setdefault(current, int(ordinal))
real = {}
# An overloaded name is one key here and in layout.py (first occurrence), so a closure of the second overload would
# anchor the first one and shift every ordinal; leave overloads out and say so.
counts = {}
for name in names:
    counts[name] = counts.get(name, 0) + 1
for key in [k for k in anchors if counts.get(k, 0) > 1]:
    print('overloaded member skipped (anchor it by hand):', key, file=sys.stderr)
    del anchors[key]
for key, ordinal in anchors.items():
    if key in names:
        real[key] = ordinal
    else:
        for name in names:
            if name.endswith('.' + key) or name.endswith(key):
                real[name] = ordinal
                break
print(json.dumps(real))
