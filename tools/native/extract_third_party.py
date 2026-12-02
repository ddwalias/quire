#!/usr/bin/env python3
"""Verify and extract a vendored third-party source archive into the local cache."""

from __future__ import annotations

import argparse
import hashlib
import json
import re
import shutil
import sys
import tarfile
import tempfile
from pathlib import Path
from typing import Any


REPOSITORY_ROOT = Path(__file__).resolve().parents[2]
MANIFEST_PATH = Path("third_party/native-dependencies.json")
MARKER_NAME = ".quire-source-sha256"


class ExtractionError(RuntimeError):
    """Raised when the source archive cannot be safely verified or extracted."""


def _slug(value: str) -> str:
    return re.sub(r"[^a-z0-9.-]+", "-", value.lower()).strip("-.")


def _read_manifest(repository_root: Path) -> list[dict[str, Any]]:
    manifest_path = repository_root / MANIFEST_PATH
    with manifest_path.open(encoding="utf-8") as manifest_file:
        manifest = json.load(manifest_file)
    return manifest.get("dependencies", [])


def _sha256(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as source_file:
        for chunk in iter(lambda: source_file.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest()


def extract_dependency(
    name: str,
    repository_root: Path = REPOSITORY_ROOT,
    cache_root: Path | None = None,
) -> Path:
    """Verify and extract a manifest dependency, returning its cache directory."""
    repository_root = repository_root.resolve()
    dependencies = _read_manifest(repository_root)
    dependency = next((item for item in dependencies if item.get("name") == name), None)
    if dependency is None:
        raise ExtractionError(f"Unknown third-party dependency: {name}")

    source_path_value = dependency.get("source_path")
    expected_sha256 = dependency.get("source_sha256")
    version = dependency.get("version")
    if not source_path_value or not expected_sha256 or not version:
        raise ExtractionError(f"Dependency {name} has no source path, SHA-256, or version")
    if not re.fullmatch(r"[0-9a-fA-F]{64}", expected_sha256):
        raise ExtractionError(f"Dependency {name} has an invalid SHA-256 value")

    source_path = (repository_root / source_path_value).resolve()
    if not source_path.is_relative_to(repository_root):
        raise ExtractionError(f"Source path for {name} is outside the repository")
    if not source_path.is_file():
        raise ExtractionError(f"Source archive does not exist: {source_path}")

    actual_sha256 = _sha256(source_path)
    if actual_sha256.lower() != expected_sha256.lower():
        raise ExtractionError(
            f"SHA-256 mismatch for {source_path}: expected {expected_sha256}, got {actual_sha256}"
        )

    cache_root = (cache_root or repository_root / ".mirror-cache" / "third-party").resolve()
    cache_root.mkdir(parents=True, exist_ok=True)
    directory_name = f"{_slug(name)}-{_slug(version)}"
    destination = cache_root / directory_name
    marker = destination / MARKER_NAME

    if destination.exists():
        if marker.is_file() and marker.read_text(encoding="ascii").strip() == actual_sha256:
            return destination
        raise ExtractionError(
            f"Destination already exists and is not a verified extraction: {destination}"
        )

    temporary_directory = Path(
        tempfile.mkdtemp(prefix=f".{directory_name}-", dir=cache_root)
    )
    try:
        try:
            with tarfile.open(source_path, mode="r:*") as archive:
                archive.extractall(temporary_directory, filter="data")
        except (tarfile.TarError, OSError, ValueError) as error:
            raise ExtractionError(f"Could not safely extract {source_path}: {error}") from error

        (temporary_directory / MARKER_NAME).write_text(actual_sha256 + "\n", encoding="ascii")
        temporary_directory.rename(destination)
    except Exception:
        shutil.rmtree(temporary_directory, ignore_errors=True)
        raise

    return destination


def main(argv: list[str] | None = None) -> int:
    dependencies = _read_manifest(REPOSITORY_ROOT)
    names = [item["name"] for item in dependencies if item.get("source_path")]
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("name", choices=names, help="dependency name from native-dependencies.json")
    arguments = parser.parse_args(argv)

    try:
        destination = extract_dependency(arguments.name)
    except (ExtractionError, OSError, json.JSONDecodeError) as error:
        print(f"error: {error}", file=sys.stderr)
        return 1

    print(destination)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
