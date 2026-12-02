# ChartDirector for C++ 7.2 (trial edition, unmodified)

Third-party closed-source library by Advanced Software Engineering Limited (https://www.advsofteng.com). It is the
native library Mathcad's chart OLE server (`chartappole_sh.dll`) links as `chartdir70.dll`. It is not Mathcad's or
PTC's code and is not part of the Mathcad mirror; it is a dependency (D37).

- Source: `https://www.advsofteng.com/chartdir_cpp_win.zip`, version 7.2 (file and product version 7.2.0.0), PE build
  date 2026-02-21, downloaded 2026-12-02. Only the x64 `lib64` DLL and import library and the headers are kept.
- `lib64/chartdir70.dll` SHA-256 `2622001f7b645f49d477b035fa5118b26bd538bc0181bb9057c0a2e9d45bacc1`
- `lib64/chartdir70.lib` SHA-256 `50aeb5ddb2025517e175949e538b3d183e69b58804a4589e1c77c6417641a2ac`
- Files are unmodified. `LICENSE.TXT` is the vendor's agreement.

## Licence terms that apply

The vendor's agreement allows redistributing the **unmodified trial version** and embedding it in a product, **provided
the product is not charged for**. The trial puts a yellow banner message on charts; it must not be removed, obscured or
altered. A product that is sold, or one that must not show the banner, needs a commercial licence from the vendor.

This software is based in part on the work of the Independent JPEG Group.
This software is based in part of the work of the FreeType Team.

PTC's own copy in the Mathcad install is ChartDirector 7.2 built 2026-04-15 (7,680 bytes larger, same 957 exports,
887 of them byte-identical, 70 differing by address bytes only). To use PTC's exact build instead, reference it from
`MATHCAD_DIR` at build time (D27); do not commit it.
