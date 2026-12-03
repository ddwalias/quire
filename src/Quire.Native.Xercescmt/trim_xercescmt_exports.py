"""Trim the CMake auto-exports to the exact subset in the checked .def file."""

import re
import struct
import sys
from pathlib import Path


def trim(dll_path, def_path):
    data = bytearray(Path(dll_path).read_bytes())
    exports = {}
    for line in Path(def_path).read_text(encoding="utf-8").splitlines():
        match = re.fullmatch(r"\s+(.+?)\s+@(\d+)(?:\s+DATA)?\s*", line)
        if match:
            name, ordinal = match.group(1), int(match.group(2))
            exports[name] = ordinal

    pe = struct.unpack_from("<I", data, 0x3C)[0]
    section_count = struct.unpack_from("<H", data, pe + 6)[0]
    optional_size = struct.unpack_from("<H", data, pe + 20)[0]
    optional = pe + 24
    if struct.unpack_from("<H", data, optional)[0] != 0x20B:
        raise SystemExit("expected PE32+ candidate DLL")
    directories = optional + 112
    export_rva, export_size = struct.unpack_from("<II", data, directories)
    section_table = optional + optional_size
    sections = []
    for i in range(section_count):
        offset = section_table + 40 * i
        name, virtual_size, virtual_address, raw_size, raw_offset = struct.unpack_from("<8sIIII", data, offset)
        sections.append((name.rstrip(b"\0").decode("ascii", "replace"), virtual_address,
                         max(virtual_size, raw_size), raw_offset, raw_size))

    def file_offset(rva):
        for _, va, span, raw, raw_size in sections:
            if va <= rva < va + span:
                offset = raw + rva - va
                if offset >= raw + raw_size:
                    raise ValueError(f"RVA {rva:#x} has no raw bytes")
                return offset
        raise ValueError(f"RVA {rva:#x} is outside candidate sections")

    directory_offset = file_offset(export_rva)
    fields = struct.unpack_from("<IIHHIIIIIII", data, directory_offset)
    characteristics, timestamp, major, minor, name_rva, ordinal_base, function_count, name_count, \
        functions_rva, names_rva, ordinals_rva = fields
    functions_offset = file_offset(functions_rva)
    names_offset = file_offset(names_rva)
    ordinals_offset = file_offset(ordinals_rva)
    original_functions = list(struct.unpack_from(f"<{function_count}I", data, functions_offset))

    def read_c_string(rva):
        start = file_offset(rva)
        end = data.find(0, start)
        if end < 0:
            raise ValueError(f"unterminated export name at RVA {rva:#x}")
        return bytes(data[start:end]).decode("ascii")

    by_name = {}
    for i in range(name_count):
        name_rva_i = struct.unpack_from("<I", data, names_offset + 4 * i)[0]
        ordinal_index = struct.unpack_from("<H", data, ordinals_offset + 2 * i)[0]
        by_name[read_c_string(name_rva_i)] = (ordinal_base + ordinal_index, original_functions[ordinal_index])

    missing = sorted(set(exports) - by_name.keys())
    if missing:
        raise SystemExit(f"{len(missing)} exact .def exports are absent from the linked DLL: {missing[:8]}")
    for name, ordinal in exports.items():
        if by_name[name][0] != ordinal:
            raise SystemExit(f"ordinal mismatch for {name}: linked {by_name[name][0]}, .def {ordinal}")

    kept_names = sorted(exports)
    new_functions = [0] * function_count
    for name, ordinal in exports.items():
        index = ordinal - ordinal_base
        if not 0 <= index < function_count:
            raise SystemExit(f"ordinal outside linked export table: {name} @{ordinal}")
        new_functions[index] = by_name[name][1]

    dll_name = read_c_string(name_rva)
    header_size = 40
    cursor = header_size
    function_table_offset = cursor
    cursor += 4 * function_count
    cursor = (cursor + 3) & ~3
    name_pointer_offset = cursor
    cursor += 4 * len(kept_names)
    ordinal_table_offset = cursor
    cursor += 2 * len(kept_names)
    cursor = (cursor + 1) & ~1
    strings_offset = cursor
    encoded_names = [name.encode("ascii") + b"\0" for name in kept_names]
    encoded_dll = dll_name.encode("ascii") + b"\0"
    required_size = strings_offset + sum(map(len, encoded_names)) + len(encoded_dll)
    if required_size > export_size:
        raise SystemExit(f"rebuilt export directory needs {required_size} bytes, only {export_size} available")

    new_directory_rva = export_rva
    function_table_rva = new_directory_rva + function_table_offset
    name_pointer_rva = new_directory_rva + name_pointer_offset
    ordinal_table_rva = new_directory_rva + ordinal_table_offset
    new_data = bytearray(export_size)
    strings_cursor = strings_offset
    new_name_rvas = []
    for encoded in encoded_names:
        new_name_rvas.append(new_directory_rva + strings_cursor)
        new_data[strings_cursor:strings_cursor + len(encoded)] = encoded
        strings_cursor += len(encoded)
    new_dll_name_rva = new_directory_rva + strings_cursor
    new_data[strings_cursor:strings_cursor + len(encoded_dll)] = encoded_dll
    struct.pack_into("<IIHHIIIIIII", new_data, 0,
                     characteristics, timestamp, major, minor, new_dll_name_rva,
                     ordinal_base, function_count, len(kept_names), function_table_rva,
                     name_pointer_rva, ordinal_table_rva)
    struct.pack_into(f"<{function_count}I", new_data, function_table_offset, *new_functions)
    struct.pack_into(f"<{len(kept_names)}I", new_data, name_pointer_offset, *new_name_rvas)
    for index, name in enumerate(kept_names):
        struct.pack_into("<H", new_data, ordinal_table_offset + 2 * index, exports[name] - ordinal_base)

    data[directory_offset:directory_offset + export_size] = new_data
    struct.pack_into("<II", data, directories, export_rva, required_size)
    Path(dll_path).write_bytes(data)
    print(f"Trimmed PE exports to {len(kept_names)} exact names from the .def")


if __name__ == "__main__":
    if len(sys.argv) != 3:
        raise SystemExit("usage: trim_xercescmt_exports.py <candidate.dll> <project.def>")
    trim(sys.argv[1], sys.argv[2])
