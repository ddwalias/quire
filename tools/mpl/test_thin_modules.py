"""Compile thin Mpl source and verify selected modules against Release IL."""
from __future__ import annotations

import json
import os
from pathlib import Path
import re
import subprocess
import unittest

ROOT = Path(__file__).resolve().parents[2]
INSTALL = Path(os.environ.get("MATHCAD_DIR", r"C:\Program Files\PTC\Mathcad Prime 12.0.1.0"))
SOURCES = ROOT / "tools/mpl/thin-sources"
OUTPUT = ROOT / "tools/mpl/output"
CACHE = ROOT / ".mirror-cache/mpl-thin-emitter"
COMPILER_OUT = CACHE / "compiler"
AUDIT_OUT = CACHE / "method-audit"
MODULES = ["EfiFitting", "MplUnitSystemSI", "EfiDebug", "EfiPlot", "McdUnitSystemNone", "McdStaticUnitSystemNone", "McdStaticUnitSystemMKS", "McdStaticUnitSystemUS", "McdStaticUnitSystemCGS", "McdStaticUnitSystemSI", "McdUnitSystemMKS", "McdUnitSystemUS", "McdUnitSystemCGS", "McdUnitSystemSI", "MplConstants", "MplPrimitives", "EfiDiffEQ", "EfiSymbolicsLabels"]
if os.environ.get("MPL_TEST_MODULES"):
    MODULES = os.environ["MPL_TEST_MODULES"].split(",")
ATTRIBUTE = re.compile(
    r"\.custom instance void \[[^]]+\]([^\s]+)::\.ctor\(string\) = \(\s*((?:[0-9a-fA-F]{2}\s*)+)\)", re.S)


def run(*command: str) -> str:
    result = subprocess.run(command, cwd=ROOT, text=True, encoding="utf-8", errors="replace",
                            capture_output=True)
    if result.returncode:
        raise AssertionError(f"command failed ({result.returncode}): {' '.join(command)}\n"
                             f"{result.stdout}\n{result.stderr}")
    return result.stdout


def class_block(il: str, full_name: str) -> str:
    lines = il.splitlines()
    start = next((i for i, line in enumerate(lines)
                  if line.startswith(".class ") and line.split()[-1].strip("'") == full_name), None)
    if start is None:
        raise AssertionError(f"missing type {full_name}")
    end = next((i for i in range(start + 1, len(lines))
                if lines[i].rstrip() == f"}} // end of class {full_name}"), None)
    if end is None:
        raise AssertionError(f"missing end of class {full_name}")
    return "\n".join(lines[start:end + 1])


def class_names(il: str) -> list[str]:
    return [line.split()[-1].strip("'") for line in il.splitlines() if line.startswith(".class ")]


def custom_attributes(block: str) -> list[tuple[str, bytes]]:
    return [(name, bytes.fromhex(blob)) for name, blob in ATTRIBUTE.findall(block)]


def member_names(block: str, kind: str) -> list[str]:
    if kind == "method":
        return re.findall(r"\}\s*// end of method [^:]+::([^\s]+)", block)
    fields = re.findall(r"^\s*\.field\s+.*?\s+('(?:\\.|[^'])*'|[^\s]+)\s*$", block, re.M)
    return [field[1:-1] if field.startswith("'") and field.endswith("'") else field for field in fields]


class ThinModuleTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        if not INSTALL.is_dir():
            raise AssertionError(f"Mathcad install not found: {INSTALL}; set MATHCAD_DIR")
        CACHE.mkdir(parents=True, exist_ok=True)
        OUTPUT.mkdir(parents=True, exist_ok=True)
        run("dotnet", "build", "tools/mpl/Quire.Mpl.Compiler/Quire.Mpl.Compiler.csproj", "-c", "Release",
            "-o", str(COMPILER_OUT), "-v", "quiet")
        compiler = COMPILER_OUT / "Quire.Mpl.Compiler.dll"
        for module in MODULES:
            project = f"Quire.{module}"
            mode = "--mpl" if module in ("EfiFitting", "MplUnitSystemSI", "EfiDebug", "EfiPlot", "McdUnitSystemNone", "McdStaticUnitSystemNone", "McdStaticUnitSystemMKS", "McdStaticUnitSystemUS", "McdStaticUnitSystemCGS", "McdStaticUnitSystemSI", "McdUnitSystemCGS", "McdUnitSystemSI", "EfiDiffEQ", "EfiSymbolicsLabels") else "--thin"
            run("dotnet", str(compiler), mode, str(SOURCES / f"{module}.mpl"),
                str(OUTPUT / f"{project}.dll"), str(INSTALL), project)
        run("dotnet", "build", "tools/Quire.Tools.MethodAudit/Quire.Tools.MethodAudit.csproj",
            "-c", "Release", "-o", str(AUDIT_OUT), "-v", "quiet")

    def test_methods_attributes_and_fields_match(self):
        amap = json.loads((ROOT / "docs/mirror/assembly-map.json").read_text(encoding="utf-8"))
        mapped = {Path(unit["original"]["file"]).stem.lower(): unit for unit in amap["units"]
                  if unit.get("language") == "Mpl"}
        auditor = AUDIT_OUT / "Quire.Tools.MethodAudit.dll"
        for module in MODULES:
            project = f"Quire.{module}"
            original_path = INSTALL / mapped[module.lower()]["original"]["file"]
            candidate_path = OUTPUT / f"{project}.dll"
            original_block = class_block(run("ilspycmd", "-il", str(original_path)), f"{module}.values")
            candidate_block = class_block(run("ilspycmd", "-il", str(candidate_path)), f"{project}.values")
            original_attrs = custom_attributes(original_block)
            candidate_attrs = custom_attributes(candidate_block)
            self.assertEqual(original_attrs, candidate_attrs[:2], module + " Mpl attribute payloads")
            self.assertEqual([name for name, _ in original_attrs],
                             ["Mpl.Run.ModuleTextAttribute", "Mpl.Run.ModuleInterfaceAttribute"],
                             module + " original attribute order")
            self.assertEqual([name for name, _ in candidate_attrs],
                             ["Mpl.Run.ModuleTextAttribute", "Mpl.Run.ModuleInterfaceAttribute",
                              "Quire.Mirror.MirrorOfAttribute"], module + " candidate attribute order")
            expected_fields = (member_names(original_block, "field") if module in ("MplUnitSystemSI", "EfiPlot", "McdUnitSystemNone", "McdStaticUnitSystemNone", "McdStaticUnitSystemCGS", "McdStaticUnitSystemSI", "McdUnitSystemCGS", "McdUnitSystemSI")
                               else ["$$2p_64afe080", "label_list", "ltostr1"] if module == "EfiSymbolicsLabels"
                               else ["gamma", "pi", "e"] if module == "MplConstants"
                               else [] if module in ("MplPrimitives", "EfiFitting", "EfiDebug", "EfiDiffEQ") else ["system"])
            self.assertEqual(member_names(original_block, "field"), expected_fields, module + " field order")
            self.assertEqual(member_names(candidate_block, "field"), expected_fields,
                             module + " candidate field order")
            expected_methods = member_names(original_block, "method")
            self.assertEqual(member_names(candidate_block, "method"), expected_methods, module + " method order")
            audit = run("dotnet", str(auditor), "--repo", str(ROOT), "--assemblies", str(OUTPUT),
                        "--install", str(INSTALL), "--project", project, "--diff", f"{project}.values")
            exact_lines = [line for line in audit.splitlines() if line.endswith(": exact")]
            self.assertEqual(len(exact_lines), len(expected_methods), module + " MethodAudit exact bodies\n" + audit)
            if module == "EfiSymbolicsLabels":
                original_il = run("ilspycmd", "-il", str(original_path))
                candidate_il = run("ilspycmd", "-il", str(candidate_path))
                original_types = [name for name in class_names(original_il)
                                  if name.startswith("EfiSymbolicsLabels.")]
                candidate_types = [name for name in class_names(candidate_il)
                                   if name.startswith("Quire.EfiSymbolicsLabels.")]
                self.assertEqual([name.removeprefix("Quire.") for name in candidate_types],
                                 original_types, module + " type order")
                for original_type, candidate_type in zip(original_types, candidate_types):
                    original_type_block = class_block(original_il, original_type)
                    candidate_type_block = class_block(candidate_il, candidate_type)
                    for kind in ("field", "method"):
                        self.assertEqual(member_names(candidate_type_block, kind),
                                         member_names(original_type_block, kind),
                                         module + " " + original_type + " " + kind + " order")
                    audit = run("dotnet", str(auditor), "--repo", str(ROOT), "--assemblies", str(OUTPUT),
                                "--install", str(INSTALL), "--project", project, "--diff", candidate_type)
                    expected_type_methods = member_names(original_type_block, "method")
                    exact_type_methods = [line for line in audit.splitlines() if line.endswith(": exact")]
                    self.assertEqual(len(exact_type_methods), len(expected_type_methods),
                                     module + " " + original_type + " MethodAudit exact bodies\n" + audit)


if __name__ == "__main__":
    unittest.main()
