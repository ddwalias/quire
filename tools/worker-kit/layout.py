"""Rewrite a mirrored partial class in Mathcad member order with ordinal-calibrated field placement.

usage: layout.py <mirrored.cs> <generated.g.cs> <members.tsv> <anchors.json> [--dry]
anchors.json: {"MethodKey": ordinal, ...} (MethodKey = tsv name; first occurrence)
"""
import re, sys, json

mir, gen, tsv, anchors_path = sys.argv[1:5]
dry = '--dry' in sys.argv
# the type's short name, used to recognise its constructors
tname = re.search(r'partial\s+(?:class|struct|record)\s+(\w+)', open(mir, encoding='utf-8').read()).group(1)

rows = [l.rstrip('\n').split('\t') for l in open(tsv, encoding='utf-8') if not l.startswith('#')]
names = [r[2].split('`')[0] for r in rows]
sigs = [r[2] for r in rows]
anchors = json.load(open(anchors_path))
first_synth = next((i for i, n in enumerate(names) if n.startswith('<')), len(names))
# real members end where compiler-generated names begin (first '<...>' member)
real = first_synth
print('real members', real)


def simple(tn):
    tn = tn.strip()
    tn = re.sub(r'^global::', '', tn)
    tn = re.sub(r'<.*$', '', tn)
    tn = tn.split('.')[-1]
    tn = re.sub(r'`.*$', '', tn)
    return tn


def sig_params(sig):
    inner = sig[sig.index('(') + 1: sig.rindex(')->')]
    out, depth, cur = [], 0, ''
    for ch in inner:
        if ch in '<[(':
            depth += 1
        if ch in '>])':
            depth -= 1
        if ch == ',' and depth == 0:
            out.append(cur)
            cur = ''
        else:
            cur += ch
    if cur:
        out.append(cur)
    res = []
    for p in out:
        p = re.sub(r'^\[[^\]]*\]', '', p)
        # System.Nullable`1<[asm]T> is source 'T?': compare as T
        p = re.sub(r'^(?:System\.)?Nullable`1<(?:\[[^\]]*\])?(.*)>$', r'\g<1>', p)
        p = re.sub(r'`\d+<.*>', '', p)
        p = p.split('.')[-1]
        res.append(re.sub(r'[^\w]', '', p))
    return res


def src_params(head):
    # the parameter list is the first balanced (...); a ': this(...)' or ': base(...)' initializer must not be read as it
    start = head.find('(')
    if start < 0:
        return []
    depth = 0
    end = -1
    for pos in range(start, len(head)):
        if head[pos] == '(':
            depth += 1
        elif head[pos] == ')':
            depth -= 1
            if depth == 0:
                end = pos
                break
    if end < 0:
        return []
    inner = head[start + 1:end]
    out, depth, cur = [], 0, ''
    for ch in inner:
        if ch in '<[(':
            depth += 1
        if ch in '>])':
            depth -= 1
        if ch == ',' and depth == 0:
            out.append(cur)
            cur = ''
        else:
            cur += ch
    if cur.strip():
        out.append(cur)
    res = []
    for p in out:
        p = p.strip()
        p = re.sub(r'=.*$', '', p).strip()
        p = re.sub(r'^(this |params |ref |out |in )', '', p)
        parts = p.rsplit(' ', 1)
        ty = parts[0] if len(parts) == 2 else p
        ty = re.sub(r'^(?:global::)?(?:System\.)?Nullable<(.*)>$', r'\g<1>', ty.strip())
        ty = re.sub(r'<.*>', '', ty).replace('?', '')
        ty = ty.split('.')[-1]
        res.append(re.sub(r'[^\w]', '', ty))
    return res


def read(path):
    raw = open(path, encoding='utf-8', newline='').read()
    return raw.replace('\r\n', '\n'), '\r\n' in raw


mt, crlf = read(mir)
gt, gcrlf = read(gen)


def split_blocks(text, begin_pred=None):
    lines = text.split('\n')
    blocks = []
    cur = []
    depth = 0
    for l in lines:
        if not l.strip():
            if cur and depth == 0 and not cur[-1].strip().startswith('['):
                pass
            continue
        cur.append(l)
        depth += l.count('{') - l.count('}')
        if depth == 0 and not l.strip().startswith('[') and (l.rstrip().endswith(';') or l.rstrip().endswith('}')):
            blocks.append(cur)
            cur = []
    if cur:
        blocks.append(cur)
    return blocks


def body_of(text):
    lines = text.split('\n')
    start = next(i for i, l in enumerate(lines) if re.match(r'(public|internal)( \w+)* partial class', l)) + 2
    # class header may be multi-line: find the line that is exactly '{' after
    j = start - 1
    while lines[j].strip() != '{':
        j += 1
    start = j + 1
    end = max(i for i, l in enumerate(lines) if l == '}')
    return lines[:start], lines[start:end], lines[end:]


mhead, mbody, mtail = body_of(mt)
ghead, gbody, gtail = body_of(gt)


def header_line(b):
    return next(l for l in b if not l.strip().startswith(('[', '//')))


def classify(b):
    h = header_line(b)
    s = h.strip()
    if re.match(r'(public|internal|protected|private)?\s*(static )?(sealed |abstract )?(partial )?(class|enum|struct|interface) ', s):
        return 'type', simple(re.search(r'(?:class|enum|struct|interface) (\w+)', s).group(1))
    if re.match(r'(public|protected|private|internal)( static| virtual| abstract| override)* event ', s):
        return 'event', re.search(r'event\s+.*?(\w+)\s*(=|;|$|\{)', s).group(1)
    first = s.split('=>')[0]
    before_call = first.split('(')[0]
    if '=' in before_call and '{' not in before_call and s.endswith(';') and '=>' not in before_call:
        return 'field', re.search(r'(\w+)\s*=', before_call).group(1)
    if '(' in first.split('{')[0]:
        # method / ctor / cctor
        m = re.search(r'([\w.]+)\s*(<[^>(]*>)?\s*\(', first)
        # no 'name(' means the '(' belongs to a tuple type (an expression-bodied property): classify it below
        if m:
            name = m.group(1)
            short = tname.split('.')[-1]
            if name == short:
                name = '.cctor' if 'static' in first.split(short)[0] else '.ctor'
            return 'method', (name, src_params(h))
    m = re.search(r'([\w.]+)\s*(\{|=>|$)', first.rstrip())
    if first.rstrip().endswith(';') and '=' not in first and '{' not in first:
        return 'field', re.search(r'(\w+)\s*(=|;)', first).group(1)
    if '=' in first.split('{')[0] and first.rstrip().endswith(';') and '{' not in first:
        return 'field', re.search(r'(\w+)\s*=', first).group(1)
    return 'prop', m.group(1).split('.')[-1]


def is_auto(b):
    t = ' '.join(x.strip() for x in b)
    return bool(re.search(r'\{\s*(get;|set;|private set;|protected set;|internal set;|private get;)(\s*(get;|set;|private set;|protected set;|internal set;|private get;))*\s*\}', t)) and 'abstract' not in t and 'virtual' not in t.split('{')[0] or False


def strip_stub(b):
    return [l for l in b if 'MirrorStub]' not in l.strip() or l.strip() != '[global::Quire.Mirror.MirrorStub]']


mblocks = split_blocks('\n'.join(mbody))
gblocks = split_blocks('\n'.join(gbody))
items = []  # (kind,key,block,source)
nested_m = []  # nested types written in the hand-written partial: they sit first and count one ordinal each
for b in mblocks:
    k, key = classify(b)
    if k == 'type':
        nested_m.append(b)
        continue
    items.append([k, key, b, 'm'])
moved = []
kept_g = []
for b in gblocks:
    k, key = classify(b)
    if k == 'type':
        nb = [l for l in b if l.strip() != '[global::Quire.Mirror.MirrorStub]']
        # hand-write the nested type (consts etc.) so it sits where Mathcad declares it
        nb = [l.replace('static partial class', 'static class') for l in nb]
        items.insert(0, ['field', key, nb, 'g'])
        continue
    nb = [l for l in b if l.strip() != '[global::Quire.Mirror.MirrorStub]']
    if any('MirrorStub.NotImplemented' in l for l in nb) or any('NotImplemented' in l for l in nb):
        kept_g.append(b)  # still a throwing stub: keep generated (placeholder)
        continue
    items.append([k, key, nb, 'g'])

fields = [it for it in items if it[0] == 'field']
events = {it[1]: it for it in items if it[0] == 'event'}
props = {}
meths = {}
for it in items:
    if it[0] == 'prop':
        props[it[1]] = it
    elif it[0] == 'method':
        meths.setdefault(it[1][0], []).append(it)
print('fields', len(fields), 'events', len(events), 'props', len(props), 'methods', sum(len(v) for v in meths.values()))


ALIASES = {'string': 'string', 'boolean': 'bool', 'int32': 'int', 'int64': 'long', 'uint32': 'uint', 'uint64': 'ulong',
           'int16': 'short', 'uint16': 'ushort', 'byte': 'byte', 'sbyte': 'sbyte', 'double': 'double', 'single': 'float',
           'object': 'object', 'char': 'char', 'decimal': 'decimal', 'void': 'void'}


def canon_type(t):
    """A parameter type name as C# spells it, whichever way the original (System.String) or the source (string) wrote it."""
    t = re.sub(r'[^\w]', '', t).lower()
    return ALIASES.get(t, t)


def find_method(name, sig):
    cands = meths.get(name, [])
    if not cands and '.' in name:
        # an explicit interface implementation: the tsv spells it with the interface's namespace
        # (Ptc.X.IFoo.Bar), the source with the interface name only (IFoo.Bar)
        cands = [c for key, group in meths.items() if name.endswith('.' + key) for c in group]
    if len(cands) == 1:
        return cands[0]
    want = sig_params(sig)
    wl = [canon_type(w) for w in want]
    for c in cands:
        if [canon_type(x) for x in c[1][1]] == wl:
            return c
    # fall back: compare counts
    for c in cands:
        if len(c[1][1]) == len(wl):
            return c
    return None


# map accessors
order = []  # list of (kind, item)
seen_prop = set()
missing = []
for i in range(real):
    n = names[i]
    m = re.match(r'(.*?)(get|set|add|remove)_(.+)$', n)
    if m and not n.startswith('<'):
        pname = m.group(1) + m.group(3) if m.group(1) else m.group(3)
        pname = pname.split('.')[-1] if '.' in pname else pname
        if pname in seen_prop:
            continue
        seen_prop.add(pname)
        if pname in events:
            order.append((i, 'event', events[pname]))
        elif pname in props:
            order.append((i, 'prop', props[pname]))
        else:
            missing.append((i, n))
        continue
    it = find_method(n, sigs[i])
    if it is None:
        missing.append((i, n))
        continue
    if any(o[2] is it for o in order):
        continue
    order.append((i, 'method', it))
print('missing', missing)

# required field counts at anchors
idx_of = {}
for i in range(real):
    idx_of.setdefault(names[i], i)
forced_cache = {}


def forced(i):
    seen = set()
    autos = 0
    for j in range(i + 1):
        n = names[j]
        m = re.match(r'(.*?)(get|set|add|remove)_(.+)$', n)
        if m:
            pname = m.group(3)
            if pname not in seen:
                seen.add(pname)
                if pname in props and is_auto(props[pname][2]):
                    autos += 1
    return len(seen) + autos


req = {}
for key, N in anchors.items():
    if key not in idx_of:
        # an explicit interface implementation is spelled Ns.IFoo.Bar in the tsv and Bar in the anchors
        hits = [n for n in idx_of if n.endswith('.' + key)]
        if len(hits) != 1:
            print('anchor not matched to a member, skipped:', key, hits)
            continue
        key = hits[0]
    i = idx_of[key]
    # a nested type of the partial (an enum, say) counts one ordinal like a field, and sits before every anchor
    req[i] = N - i - forced(i) - len(nested_m)
print('required explicit fields before anchors', sorted(req.items()))

out_items = []
placed = 0
pending = list(fields)
last_req = 0
reqs = sorted(req.items())
for i, kind, it in sorted(order, key=lambda o: o[0]):
    need = None
    for ri, rv in reqs:
        if ri <= i:
            need = rv
    # members before the next anchor index inherit the previous anchor's count; the anchor itself needs its count
    for ri, rv in reqs:
        if ri == i:
            need = rv
    if need is not None:
        while placed < need and pending:
            out_items.append(pending.pop(0))
            placed += 1
    out_items.append(it)
for f in pending:
    out_items.append(f)
placed_ids = {id(it) for it in out_items}
unplaced = [it for it in items if id(it) not in placed_ids]
assert not unplaced, [ (u[0],u[1]) for u in unplaced]
print('fields placed before final', placed, 'trailing', len(pending))

# nested types stay in generated file
res = list(mhead)
for b in nested_m:
    res.extend(b)
    res.append('')
for n, it in enumerate(out_items):
    if n:
        res.append('')
    res.extend(it[2])
res.append('')
res.extend(['}'])
mnew = '\n'.join(res) + '\n'
# keep stub blocks that are unplaced (still stubs) in generated

gnew_lines = list(ghead)
for n, b in enumerate(kept_g):
    gnew_lines.extend(b)
gnew_lines.extend(gtail)
gnew = '\n'.join(gnew_lines)
if dry:
    print('dry run')
    sys.exit(0)
open(mir, 'w', encoding='utf-8', newline='').write(mnew.replace('\n', '\r\n') if crlf else mnew)
open(gen, 'w', encoding='utf-8', newline='').write(gnew.replace('\n', '\r\n') if gcrlf else gnew)
