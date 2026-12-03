from pathlib import Path
import sys


version_header = Path(sys.argv[1]) / "src" / "xercesc" / "util" / "XercesVersion.hpp"
text = version_header.read_text(encoding="utf-8")
old = "#define XERCES_CPP_NAMESPACE INVK_CAT3_RAW_NUMERIC_SEP_UNDERSCORE(XERCES_PRODUCT,XERCES_VERSION_MAJOR,XERCES_VERSION_MINOR)"
new = "#define XERCES_CPP_NAMESPACE xercesc_3_2"
if text.count(old) != 1:
    raise SystemExit(f"expected one Xerces namespace definition in {version_header}")
version_header.write_text(text.replace(old, new), encoding="utf-8", newline="")

