"""A Quire explicit interface implementation pairs with the original's method that implements the same interface member
through MethodImpl, whatever that method is called (Mathcad's are obfuscated private methods) (built assemblies)."""
from pathlib import Path
import tempfile
import unittest

from method_audit_fixture import Case, build_audit

IMPLEMENTED = 'namespace N { public class T : System.IComparable { int System.IComparable.CompareTo(object other) => 1; } }'
QUIRE = '''namespace Quire.N
{
    [Quire.Mirror.MirrorOf("N.T, Orig")]
    public class T : System.IComparable { int System.IComparable.CompareTo(object other) => %s; }
}
'''
UNIMPLEMENTED = 'namespace N { public class T { private int d(object other) => 1; } }'
EXPLICIT_NAME = b'System.IComparable.CompareTo\x00'


def obfuscate(assembly):
    """Rename the explicit implementation to d in the #Strings heap, leaving its MethodImpl entry intact. Only the first
    bytes are rewritten, so the heap's shared suffix (the CompareTo of the interface reference) is unharmed."""
    data = Path(assembly).read_bytes()
    assert data.count(EXPLICIT_NAME) == 1
    at = data.index(EXPLICIT_NAME)
    Path(assembly).write_bytes(data[:at] + b'd\x00' + data[at + 2:])


class ExplicitInterfaceTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.temp = tempfile.TemporaryDirectory(prefix='quire-explicit-interface-')
        cls.addClassCleanup(cls.temp.cleanup)
        cls.tool = build_audit(cls.temp.name)

    def audit(self, name, original, quire, rename=True):
        work = Path(self.temp.name) / name
        work.mkdir()
        case = Case(work, self.tool)
        case.original('Orig', original)
        if rename:
            obfuscate(case.install / 'Orig.dll')
        case.quire('Quire.P', quire)
        inventory = case.audit([('Orig.dll', 'N.T', 'Quire.N.T', 'missing')])
        rows = [row for row in inventory['methods'] if 'CompareTo' in row['signature']]
        self.assertEqual(len(rows), 1, rows)
        return inventory, rows[0]

    def test_an_obfuscated_implementation_pairs_by_its_interface_member(self):
        inventory, row = self.audit('exact', IMPLEMENTED, QUIRE % '1')
        self.assertEqual(inventory['errors'], [])
        self.assertTrue(row['exact_match'], row)
        self.assertEqual(row['original']['signature'].split('`')[0], 'd')

    def test_a_differing_body_pairs_and_is_not_exact(self):
        inventory, row = self.audit('differs', IMPLEMENTED, QUIRE % '2')
        self.assertFalse(row['exact_match'])
        self.assertIsNotNone(row['original'], row)
        self.assertIn('constants differ', ' '.join(row['structure_differences']))

    def test_an_interface_member_only_the_quire_side_declares_is_unpaired(self):
        inventory, row = self.audit('onesided', UNIMPLEMENTED, QUIRE % '1', rename=False)
        self.assertIsNone(row['original'])
        self.assertIn('has no method implementing System.IComparable.CompareTo', row['pairing_miss'])


if __name__ == '__main__':
    unittest.main()
