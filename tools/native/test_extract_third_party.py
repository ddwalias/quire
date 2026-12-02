import hashlib
import json
import tarfile
import tempfile
import unittest
from io import BytesIO
from pathlib import Path

from extract_third_party import ExtractionError, extract_dependency


class ExtractThirdPartyTests(unittest.TestCase):
    def setUp(self) -> None:
        self.temporary_directory = tempfile.TemporaryDirectory()
        self.root = Path(self.temporary_directory.name)
        (self.root / "third_party").mkdir()
        self.archive_path = self.root / "third_party" / "tiny-1.0.tar.gz"
        with tarfile.open(self.archive_path, "w:gz") as archive:
            content = b"source content"
            entry = tarfile.TarInfo("tiny-1.0/source.txt")
            entry.size = len(content)
            archive.addfile(entry, BytesIO(content))

        self.expected_hash = hashlib.sha256(self.archive_path.read_bytes()).hexdigest()
        manifest = {
            "dependencies": [
                {
                    "name": "Tiny",
                    "version": "1.0",
                    "source_path": "third_party/tiny-1.0.tar.gz",
                    "source_sha256": self.expected_hash,
                }
            ]
        }
        (self.root / "third_party" / "native-dependencies.json").write_text(
            json.dumps(manifest), encoding="utf-8"
        )

    def tearDown(self) -> None:
        self.temporary_directory.cleanup()

    def test_extracts_verified_archive_and_is_idempotent(self) -> None:
        destination = extract_dependency("Tiny", self.root)
        source_file = destination / "tiny-1.0" / "source.txt"

        self.assertEqual(source_file.read_bytes(), b"source content")
        self.assertEqual(
            (destination / ".quire-source-sha256").read_text(encoding="ascii").strip(),
            self.expected_hash,
        )
        self.assertEqual(extract_dependency("Tiny", self.root), destination)

    def test_rejects_archive_hash_mismatch_before_extraction(self) -> None:
        (self.root / "third_party" / "native-dependencies.json").write_text(
            json.dumps(
                {
                    "dependencies": [
                        {
                            "name": "Tiny",
                            "version": "1.0",
                            "source_path": "third_party/tiny-1.0.tar.gz",
                            "source_sha256": "0" * 64,
                        }
                    ]
                }
            ),
            encoding="utf-8",
        )

        with self.assertRaisesRegex(ExtractionError, "SHA-256 mismatch"):
            extract_dependency("Tiny", self.root)
        self.assertFalse((self.root / ".mirror-cache" / "third-party" / "tiny-1.0").exists())

    def test_rejects_archive_member_outside_destination(self) -> None:
        with tarfile.open(self.archive_path, "w:gz") as archive:
            content = b"escaped"
            entry = tarfile.TarInfo("../escaped.txt")
            entry.size = len(content)
            archive.addfile(entry, BytesIO(content))
        self.expected_hash = hashlib.sha256(self.archive_path.read_bytes()).hexdigest()
        manifest_path = self.root / "third_party" / "native-dependencies.json"
        manifest = json.loads(manifest_path.read_text(encoding="utf-8"))
        manifest["dependencies"][0]["source_sha256"] = self.expected_hash
        manifest_path.write_text(json.dumps(manifest), encoding="utf-8")

        with self.assertRaisesRegex(ExtractionError, "Could not safely extract"):
            extract_dependency("Tiny", self.root)
        self.assertFalse((self.root / "escaped.txt").exists())


if __name__ == "__main__":
    unittest.main()
