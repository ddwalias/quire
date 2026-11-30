"""Print Mathcad members (source view) whose header line matches a regex.

usage: getm.py <assembly> <MathcadType> <header-regex>
e.g.   getm.py Ptc.Controls.Plots Ptc.Controls.Plots.PlotLegend "LegendWidth"
"""
import re
import sys

from _ref import reference

asm, ty, pat = sys.argv[1:4]
lines = open(reference(ty, asm, 'cs'), encoding='utf-8').read().split('\n')
i = 0
while i < len(lines):
    line = lines[i]
    if re.search(pat, line) and re.match(r'\t(\w|\[)', line) and not line.strip().startswith('//'):
        first = i
        while first > 0 and lines[first - 1].startswith('\t['):
            first -= 1
        last = i
        if not (line.rstrip().endswith(';') and '(' in line and '=>' not in line):
            depth = 0
            started = False
            while last < len(lines):
                depth += lines[last].count('{') - lines[last].count('}')
                started = started or '{' in lines[last]
                if (started and depth == 0) or (not started and lines[last].rstrip().endswith(';')):
                    break
                last += 1
        print('\n'.join(lines[first:last + 1]))
        print('----')
        i = last
    i += 1
