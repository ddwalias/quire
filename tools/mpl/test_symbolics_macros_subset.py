"""Prove the first authored EfiSymbolicsMacros cases against Release IL."""
from __future__ import annotations

import os
from pathlib import Path
import subprocess
import unittest

ROOT = Path(__file__).resolve().parents[2]
INSTALL = Path(os.environ.get("MATHCAD_DIR", r"C:\Program Files\PTC\Mathcad Prime 12.0.1.0"))
CACHE = ROOT / ".mirror-cache/mpl-macros-subset"
COMPILER = CACHE / "compiler"
AUDIT = CACHE / "method-audit"
CANDIDATE = ROOT / "tools/mpl/output/Quire.EfiSymbolicsMacros.dll"


def run(*command: str) -> str:
    result = subprocess.run(command, cwd=ROOT, text=True, encoding="utf-8", errors="replace",
                            capture_output=True)
    if result.returncode:
        raise AssertionError(f"command failed ({result.returncode}): {' '.join(command)}\n"
                             f"{result.stdout}\n{result.stderr}")
    return result.stdout


class EfiSymbolicsMacrosSubsetTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        CACHE.mkdir(parents=True, exist_ok=True)
        CANDIDATE.parent.mkdir(parents=True, exist_ok=True)
        run("dotnet", "build", "tools/mpl/Quire.Mpl.Compiler/Quire.Mpl.Compiler.csproj",
            "-c", "Release", "-o", str(COMPILER), "-v", "quiet")
        run("dotnet", "build", "tools/Quire.Tools.MethodAudit/Quire.Tools.MethodAudit.csproj",
            "-c", "Release", "-o", str(AUDIT), "-v", "quiet")
        run("dotnet", str(COMPILER / "Quire.Mpl.Compiler.dll"), "--mpl",
            "tools/mpl/thin-sources/EfiSymbolicsMacros.mpl", str(CANDIDATE), str(INSTALL),
            "Quire.EfiSymbolicsMacros")

    def test_selected_methods_are_exact(self):
        audit = run("dotnet", str(AUDIT / "Quire.Tools.MethodAudit.dll"), "--repo", str(ROOT),
                    "--assemblies", str(CANDIDATE.parent), "--install", str(INSTALL),
                    "--project", "Quire.EfiSymbolicsMacros", "--diff", "Quire.EfiSymbolicsMacros.values")
        exact = {line.split("::", 1)[1].split("`", 1)[0]
                 for line in audit.splitlines() if line.endswith(": exact")}
        self.assertTrue({"Update", ".cctor", "symbol_is", "nullp", "$$7t_8683d48", "$$7u_8683e08",
                         "process_alts", "$$7r_8683bc8", "$$7s_8683c88", "$$7q_8683b08",
                         "process_monadic", "$$7p_86839e8", "$process_set_86792c8",
                         "$$7n_86837d8", "$$7o_8683898", "$$7l_86835c8", "$$7m_8683688",
                         "$$7j_86832fc", "$$7k_86833b8", "strcat_l", "bool_from_registry"}
                        .issubset(exact), audit)


if __name__ == "__main__":
    unittest.main()
