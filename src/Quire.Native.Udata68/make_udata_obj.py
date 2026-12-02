"""Wrap ICU's packaged data in one AMD64 COFF data section for the native linker."""

import struct
import sys
from pathlib import Path


def main() -> None:
    data_path, output_path = map(Path, sys.argv[1:])
    payload = data_path.read_bytes()
    header_size = 60
    symbol_offset = header_size + len(payload)
    string_table = struct.pack("<I", len(b"icudt68_dat") + 5) + b"icudt68_dat\0"
    header = struct.pack("<HHIIIHH", 0x8664, 1, 0, symbol_offset, 1, 0, 0)
    section = struct.pack(
        "<8sIIIIIIHHI",
        b".rdata",
        0,
        0,
        len(payload),
        header_size,
        0,
        0,
        0,
        0,
        0x40500040,
    )
    symbol = struct.pack("<IIihHBB", 0, 4, 0, 1, 0, 2, 0)
    output_path.parent.mkdir(parents=True, exist_ok=True)
    output_path.write_bytes(header + section + payload + symbol + string_table)


if __name__ == "__main__":
    main()
