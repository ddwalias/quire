"""A compiler anonymous type of a Quire assembly binds to the one of the same shape in the original, so members that
use it compare; a different property order is a different type and does not (built assemblies; no install)."""
from pathlib import Path
import tempfile
import unittest

from method_audit_fixture import Case, build_audit

ORIGINAL = '''namespace N
{
    public class T
    {
        public int Sum(int a) => new { X = a, Y = "s" }.X;
        public string Text(int a) { var pair = new { X = a, Y = "s" }; return pair.Y + pair.X; }
        public int Other(int a) => new { Z = a }.Z;
    }
}
'''
QUIRE = '''namespace Quire.N
{
    [Quire.Mirror.MirrorOf("N.T, Orig")]
    public class T
    {
        public int Sum(int a) => new { X = a, Y = "s" }.X;
        public string Text(int a) { var pair = new { X = a, Y = "s" }; return pair.Y + pair.X; }
        public int Other(int a) => new { Z = a }.Z;
    }
}
'''
# The same properties in the other order are another anonymous type.
REORDERED = QUIRE.replace('new { X = a, Y = "s" }.X', 'new { Y = "s", X = a }.X')


class AnonymousTypeTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.temp = tempfile.TemporaryDirectory(prefix='quire-anonymous-types-')
        cls.addClassCleanup(cls.temp.cleanup)
        cls.tool = build_audit(cls.temp.name)

    def audit(self, name, quire):
        work = Path(self.temp.name) / name
        work.mkdir()
        case = Case(work, self.tool)
        case.original('Orig', ORIGINAL)
        case.quire('Quire.P', quire)
        inventory = case.audit([('Orig.dll', 'N.T', 'Quire.N.T', 'missing')])
        return inventory, {row['signature'].split('`')[0]: row for row in inventory['methods'] if row['type'] == 'Quire.N.T'}

    def test_an_anonymous_type_of_the_same_shape_binds(self):
        inventory, rows = self.audit('same', QUIRE)
        self.assertEqual(inventory['errors'], [])
        for member in ('Sum', 'Text', 'Other'):
            self.assertTrue(rows[member]['exact_match'], rows[member])
        types = [row for row in inventory['methods'] if '<>f__AnonymousType' in row['type']]
        self.assertTrue(types)
        self.assertTrue(all(row['original'] is not None for row in types), [row['type'] for row in types if row['original'] is None])

    def test_a_different_property_order_is_not_exact(self):
        inventory, rows = self.audit('reordered', REORDERED)
        self.assertFalse(rows['Sum']['exact_match'], rows['Sum'])
        self.assertTrue(rows['Other']['exact_match'], rows['Other'])  # the type nothing changed in still binds


if __name__ == '__main__':
    unittest.main()
