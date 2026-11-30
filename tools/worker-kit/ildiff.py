"""Unified diff of one member's Release IL: Mathcad original vs the Quire build in a worktree.

usage: ildiff.py <worktree> <assembly> <MathcadType> <QuireType> <member> [quire-assembly]
e.g.   ildiff.py . Ptc.Controls.Plots Ptc.Controls.Plots.Presenter.PlotPresenter Quire.Controls.Plots.Presenter.PlotPresenter CheckTraceVsPlotType
Build the project in Release first (release_il.py does). Needs ilspycmd on PATH.
"""
import difflib
import glob
import os
import re
import subprocess
import sys

from _ref import reference

wt, asm, mathcad_type, quire_type, member = sys.argv[1:6]
quire_asm = sys.argv[6] if len(sys.argv) > 6 else asm.replace('Ptc.', 'Quire.')
dlls = [p for p in glob.glob(f'{wt}/src/**/obj/Release/**/{quire_asm}.dll', recursive=True)
        if '\\ref\\' not in p and '/ref/' not in p and 'refint' not in p]
dll = max(dlls, key=os.path.getmtime)
quire_il = subprocess.run(['ilspycmd', '-il', '-t', quire_type, dll], capture_output=True, text=True,
                          encoding='utf-8', errors='replace').stdout
mathcad_il = open(reference(mathcad_type, asm, 'il'), encoding='utf-8').read()


def grab(text, name):
    """Lines of the method called name; pick an overload with 'name:param-regex' (e.g. 'a:string,\\s*bool')."""
    name, _, params = name.partition(':')
    lines = text.split('\n')
    for start, line in enumerate(lines):
        if re.match(r"\t\t(instance|static) .* '?" + re.escape(name) + r"'? \(", line):
            header = ' '.join(x.strip() for x in lines[start:start + 12])
            header = header[:header.index(') cil')] if ') cil' in header else header
            if params and not re.search(params, header):
                continue
            out = []
            for later in lines[start:]:
                out.append(later)
                if 'end of method' in later:
                    break
            if len(out) < 6:  # an abstract/interface declaration, not the implementation
                continue
            return out
    return []


def norm(lines):
    out = []
    for line in lines:
        line = re.sub(r'IL_[0-9a-f]+: ', '', line.strip())
        line = re.sub(r'IL_[0-9a-f]+', 'L', line)
        line = re.sub(r'\[[\w.]+\]', '', line)
        if line and not line.startswith('//'):
            out.append(line[:150])
    return out


quire_lines = norm(grab(quire_il, member))
mathcad_lines = norm(grab(mathcad_il, member))
for line in difflib.unified_diff(mathcad_lines, quire_lines, 'mathcad', 'quire', lineterm='', n=3):
    print(line)
print(len(quire_lines), len(mathcad_lines))
