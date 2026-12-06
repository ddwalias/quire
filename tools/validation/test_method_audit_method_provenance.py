"""Hand-written method claims are limited to the C# CS0542 rename and must bind to a real Mathcad method."""
from pathlib import Path
import tempfile
import unittest

from method_audit_fixture import Case, build_audit

MIRROR_NAME = '''namespace Quire.Mirror
{
    [System.AttributeUsage(System.AttributeTargets.Field | System.AttributeTargets.Method, AllowMultiple = true)]
    public sealed class MirrorNameAttribute : System.Attribute { public MirrorNameAttribute(string name) { } }
}
'''
ORIGINAL = '''namespace N
{
    public class T { public int a() => 1; public int Other() => a(); }
}
'''
ORIGINAL_WITHOUT_A = '''namespace N
{
    public class T { public int Other() => 0; }
}
'''
VALID = '''namespace Quire.N
{
    [Quire.Mirror.MirrorOf("N.T, Orig")]
    public class a
    {
        [Quire.Mirror.MirrorName("a")] public int a_() => 1;
        public int Other() => a_();
    }
}
'''
NON_CS0542 = VALID.replace('public class a', 'public class T')
GENERATED_NON_CS0542 = NON_CS0542
NO_CLAIM = VALID.replace('[Quire.Mirror.MirrorName("a")] ', '')
BAD_SHAPE = VALID.replace('a_()', 'renamed()').replace('a_();', 'renamed();')
ORIGINAL_STATIC = ORIGINAL.replace('public int a() => 1;', 'public static int a() => 1;')
DOUBLE_CLAIM = VALID.replace('[Quire.Mirror.MirrorName("a")] ',
                              '[Quire.Mirror.MirrorName("a")] [Quire.Mirror.MirrorName("a")] ')


class MethodProvenanceTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.temp = tempfile.TemporaryDirectory(prefix='quire-method-provenance-')
        cls.addClassCleanup(cls.temp.cleanup)
        cls.tool = build_audit(cls.temp.name)

    def audit(self, name, source, original=ORIGINAL, quire_type='Quire.N.a', source_name='Source.cs'):
        work = Path(self.temp.name) / name
        work.mkdir()
        case = Case(work, self.tool)
        case.original('Orig', original)
        case.quire('Quire.P', MIRROR_NAME + source, source_name)
        inventory = case.audit([('Orig.dll', 'N.T', quire_type, 'missing')])
        rows = {row['signature'].split('`')[0]: row for row in inventory['methods']}
        return inventory, rows

    def test_claimed_cs0542_method_and_its_callers_pair_exactly(self):
        inventory, rows = self.audit('accepted', VALID)
        self.assertEqual(inventory['errors'], [])
        self.assertTrue(rows['a']['exact_match'], rows['a'])
        self.assertTrue(rows['Other']['exact_match'], rows['Other'])

    def test_generated_claim_can_describe_another_name_collision(self):
        inventory, rows = self.audit('generated', GENERATED_NON_CS0542, quire_type='Quire.N.T',
                                     source_name='Generated/T.g.cs')
        self.assertEqual(inventory['errors'], [])
        self.assertTrue(rows['a']['exact_match'], rows['a'])
        self.assertTrue(rows['Other']['exact_match'], rows['Other'])

    def test_unclaimed_renamed_method_does_not_pair(self):
        inventory, rows = self.audit('unclaimed', NO_CLAIM)
        self.assertEqual(inventory['errors'], [])
        self.assertFalse(rows['Other']['exact_match'])

    def assert_rejected(self, name, source, message, **kwargs):
        inventory, rows = self.audit(name, source, **kwargs)
        self.assertTrue(any(message in error for error in inventory['errors']), inventory['errors'])
        self.assertFalse(rows['Other']['exact_match'], rows['Other'])

    def test_hand_written_non_cs0542_claim_is_rejected(self):
        self.assert_rejected('cs0542', NON_CS0542, 'hand-written claim a is not the CS0542 name of T',
                             quire_type='Quire.N.T')

    def test_non_underscore_shape_is_rejected(self):
        self.assert_rejected('shape', BAD_SHAPE, 'is not a plus underscores')

    def test_missing_original_method_is_rejected(self):
        self.assert_rejected('missing', VALID, 'no method N.T::a', original=ORIGINAL_WITHOUT_A)

    def test_staticness_mismatch_is_rejected(self):
        self.assert_rejected('static', VALID, 'no method N.T::a with matching static-ness and parameter count',
                             original=ORIGINAL_STATIC)

    def test_double_claim_is_rejected(self):
        self.assert_rejected('double', DOUBLE_CLAIM, 'method token 0x')


if __name__ == '__main__':
    unittest.main()
