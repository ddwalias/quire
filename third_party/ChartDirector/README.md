# ChartDirector for C++ 7.2 (PTC's build of the DLL)

Third-party closed-source library by Advanced Software Engineering Limited (https://www.advsofteng.com). It is the
native library Mathcad's chart OLE server (`chartappole_sh.dll`) links as `chartdir70.dll`. It is not Mathcad's or
PTC's code and is not part of the Mathcad mirror; it is a dependency (D37).

- `lib64/chartdir70.dll`: the file PTC ships in the Mathcad Prime 12.0.1.0 install (`chartappole_sh\chartdir70.dll`),
  copied unmodified. File and product version 7.2.0.0, PE build date 2026-04-15, 3729408 bytes, SHA-256 `c54b7e51f63b2f0628e9db548adcb100366222ae6fa88fd97688a8e73a0048bd`.
- `lib64/chartdir70.lib` and `include/*.h`: from the vendor's public download `https://www.advsofteng.com/chartdir_cpp_win.zip`
  (7.2, PE build date 2026-02-21; the Mathcad install ships no import library or headers), unmodified.
  `chartdir70.lib` SHA-256 `50aeb5ddb2025517e175949e538b3d183e69b58804a4589e1c77c6417641a2ac`. The two builds export the same 957 names; 887 export bodies are byte-identical and
  70 differ by address bytes only, so the library links against either.
- `LICENSE.TXT` is the vendor's agreement (from the public download).

## Licence terms that apply

The vendor's agreement allows redistributing the **unmodified trial version** and embedding it in a product,
**provided the product is not charged for**. The trial puts a yellow banner message on charts; it must not be removed,
obscured or altered. A product that is sold, or one that must not show the banner, needs a commercial licence from
the vendor. PTC's build carries the vendor's "Redistribute License" strings and may have been supplied to PTC under a
separate commercial agreement; the user decided to keep it in the repo (D37). If that agreement restricts
redistribution, replace this DLL with the vendor's public download (the 2026-02-21 build, hash recorded in git history).

This software is based in part on the work of the Independent JPEG Group.
This software is based in part of the work of the FreeType Team.
