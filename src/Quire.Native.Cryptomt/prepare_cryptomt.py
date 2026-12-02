"""Invalidate OpenSSL's cached shared objects only when the recorded build flags change."""
from __future__ import annotations

import sys
from pathlib import Path


SIGNATURE = "CFLAGS=/W3 /wd4090 /nologo /O2; CL=/GL; LDFLAGS=/LTCG /OPT:REF /OPT:ICF; Configure=no-shared"


def main() -> None:
    if sys.argv[1] == "install-def":
        destination = Path(sys.argv[2]) / "libcrypto.def"
        source = Path(sys.argv[3])
        destination.write_bytes(source.read_bytes())
        print(f"Installed the PTC cryptomt export definition with a fresh timestamp: {destination}")
        return

    source = Path(sys.argv[2])
    marker = source / ".quire-cryptomt-build-flags"
    current = marker.read_text(encoding="ascii").strip() if marker.is_file() else None
    if current == SIGNATURE:
        for relative in (
            "crypto/buildinf.h",
            "crypto/libcrypto-shlib-cversion.obj",
            "crypto/libcrypto-shlib-info.obj",
        ):
            path = source / relative
            if path.exists():
                path.unlink()
        print("OpenSSL cached objects match the pinned cryptomt flags")
        return

    removed = 0
    for pattern in ("libcrypto-shlib-*.obj", "libcrypto-lib-*.obj", "libcommon-lib-*.obj", "libdefault-lib-*.obj"):
        for path in source.rglob(pattern):
            path.unlink()
            removed += 1
    for name in (
        "libcrypto-3-x64.dll",
        "libcrypto-3-x64.ilk",
        "libcrypto-3-x64.pdb",
        "ossl_static.pdb",
        "libcrypto.lib",
        "libcrypto_static.lib",
        "libcrypto-3-x64.lib",
        "libcrypto.exp",
        "libdefault.lib",
        "libcommon.lib",
    ):
        path = source / name
        if path.exists():
            path.unlink()
    configured = source / ".quire-cryptomt-configured"
    if configured.exists():
        configured.unlink()
    print(f"Removed {removed} cached shared objects for a fresh build with the pinned cryptomt flags")


if __name__ == "__main__":
    main()
