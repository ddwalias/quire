"""Remove ICU's automatic dllexport directives outside the selected native .def batch."""

import re
import struct
import sys
import xml.etree.ElementTree as ET
from pathlib import Path


EXPORT = re.compile(rb'(?i)(?<!\S)/EXPORT:("(?:[^"]|"")*"|[^\s]+)(?:,[^\s]*)?')
NS = {'m': 'http://schemas.microsoft.com/developer/msbuild/2003'}


def selected_exports(definition):
    names = set()
    in_exports = False
    for line in Path(definition).read_text(encoding='utf-8-sig').splitlines():
        line = line.strip()
        if line.upper() == 'EXPORTS':
            in_exports = True
            continue
        if not in_exports or not line or line.startswith(';'):
            continue
        names.add(line.split()[0])
    return names


def source_objects(project):
    root = ET.parse(project).getroot()
    return {Path(node.attrib['Include'].replace('\\', '/')).stem.lower()
            for node in root.findall('.//m:ClCompile', NS) if 'Include' in node.attrib}


def strip_directives(path, selected):
    data = bytearray(path.read_bytes())
    if len(data) < 20:
        return 0
    if data[:4] == b'\x00\x00\xff\xff':
        raise RuntimeError(f'{path}: unexpected LTCG/anonymous COFF object; export filtering requires machine code')
    sections = struct.unpack_from('<H', data, 2)[0]
    section_offset = 20 + struct.unpack_from('<H', data, 16)[0]
    removed = 0
    for i in range(sections):
        header = section_offset + i * 40
        name = bytes(data[header:header + 8]).split(b'\0', 1)[0]
        if name != b'.drectve':
            continue
        size, raw = struct.unpack_from('<II', data, header + 16)
        if not size or not raw or raw + size > len(data):
            raise RuntimeError(f'{path}: malformed .drectve section')
        section = data[raw:raw + size]
        for match in reversed(list(EXPORT.finditer(section))):
            directive = match.group(1)
            symbol = directive.strip(b'"').split(b',', 1)[0].replace(b'""', b'"').decode('ascii')
            if symbol not in selected:
                start, end = raw + match.start(), raw + match.end()
                data[start:end] = b' ' * (end - start)
                removed += 1
    if removed:
        path.write_bytes(data)
    return removed


def main():
    if len(sys.argv) != 4:
        raise SystemExit('usage: filter_icu_exports.py <object-dir> <common.vcxproj> <project.def>')
    object_dir, project, definition = map(Path, sys.argv[1:])
    selected = selected_exports(definition)
    stems = source_objects(project)
    removed = sum(strip_directives(path, selected) for path in object_dir.glob('*.obj')
                  if path.stem.lower() in stems)
    print(f'Filtered {removed} automatic ICU export directives; {len(selected)} exports remain in the .def.')


if __name__ == '__main__':
    main()
