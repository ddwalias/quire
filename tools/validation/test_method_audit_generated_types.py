"""Compiler-generated nested helpers pair with the helper referenced by the paired creator method."""
from pathlib import Path
import tempfile
import unittest

from method_audit_fixture import Case, build_audit

ORIGINAL = '''namespace N
{
    public class T
    {
        public int Run(int value) => (b.Cache ??= new System.Func<int, int>(b.Instance.Apply))(value);
        [System.Runtime.CompilerServices.CompilerGenerated]
        private sealed class b
        {
            internal static readonly b Instance = new b();
            internal static System.Func<int, int> Cache;
            internal int Apply(int value) => value + 1;
        }
    }
}
'''
ORIGINAL_WITHOUT_HELPER = '''namespace N
{
    public class T
    {
        public int Run(int value) => value + 1;
    }
}
'''
ORIGINAL_ITERATOR = '''using System;
using System.Collections;
using System.Collections.Generic;
namespace N
{
    public class T
    {
        public int Value;
        public IEnumerable<int> Get() => new b(-2) { owner = this };
        [System.Runtime.CompilerServices.CompilerGenerated]
        private sealed class b : IEnumerable<int>, IEnumerator<int>
        {
            private int state;
            private int current;
            private int initialThreadId;
            internal T owner;
            public b(int state) { this.state = state; initialThreadId = Environment.CurrentManagedThreadId; }
            bool IEnumerator.MoveNext()
            {
                switch (state)
                {
                    case 0: state = -1; current = owner.Value; state = 1; return true;
                    case 1: state = -1; return false;
                    default: return false;
                }
            }
            int IEnumerator<int>.Current => current;
            object IEnumerator.Current => ((IEnumerator<int>)this).Current;
            void IDisposable.Dispose() { }
            void IEnumerator.Reset() => throw new NotSupportedException();
            IEnumerator<int> IEnumerable<int>.GetEnumerator()
            {
                if (state == -2 && initialThreadId == Environment.CurrentManagedThreadId) { state = 0; return this; }
                return new b(0) { owner = owner };
            }
            IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable<int>)this).GetEnumerator();
        }
    }
}
'''
QUIRE_ITERATOR = '''namespace Quire.N
{
    [Quire.Mirror.MirrorOf("N.T, Orig")]
    public class T
    {
        public int Value;
        public System.Collections.Generic.IEnumerable<int> Get()
        {
            yield return Value;
        }
    }
}
'''
QUIRE = '''namespace Quire.N
{
    [Quire.Mirror.MirrorOf("N.T, Orig")]
    public class T
    {
        public int Run(int value) => ((System.Func<int, int>)(static x => x + 1))(value);
    }
}
'''


class CompilerGeneratedTypeTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.temp = tempfile.TemporaryDirectory(prefix='quire-generated-types-')
        cls.addClassCleanup(cls.temp.cleanup)
        cls.tool = build_audit(cls.temp.name)

    def audit(self, name, quire, original=ORIGINAL):
        work = Path(self.temp.name) / name
        work.mkdir()
        case = Case(work, self.tool)
        case.original('Orig', original)
        case.quire('Quire.P', quire)
        inventory = case.audit([('Orig.dll', 'N.T', 'Quire.N.T', 'missing')])
        return inventory

    def test_lambda_cache_type_binds_through_creator_and_compares_exact(self):
        inventory = self.audit('same', QUIRE)
        self.assertEqual(inventory['errors'], [])
        rows = inventory['methods']
        run = next(row for row in rows if row['type'] == 'Quire.N.T' and row['signature'].startswith('Run'))
        self.assertTrue(run['exact_match'], run)
        helpers = [row for row in rows if row['type'].startswith('Quire.N.T+<>c')]
        self.assertTrue(helpers)
        self.assertTrue(all(row['original'] is not None and row['exact_match'] for row in helpers), helpers)

    def test_different_lambda_body_does_not_become_exact(self):
        changed = QUIRE.replace('x + 1', 'x + 2')
        inventory = self.audit('different', changed)
        helpers = [row for row in inventory['methods'] if row['type'].startswith('Quire.N.T+<>c')]
        self.assertTrue(helpers and all(row['original'] is not None for row in helpers), helpers)
        self.assertTrue(any(not row['exact_match'] for row in helpers), helpers)

    def test_helper_without_an_original_counterpart_stays_unbound(self):
        inventory = self.audit('missing', QUIRE, ORIGINAL_WITHOUT_HELPER)
        helpers = [row for row in inventory['methods'] if row['type'].startswith('Quire.N.T+<>c')]
        self.assertTrue(helpers)
        self.assertTrue(all(row['original'] is None for row in helpers), helpers)

    def test_yield_state_machine_binds_to_short_named_original_type(self):
        inventory = self.audit('iterator', QUIRE_ITERATOR, ORIGINAL_ITERATOR)
        self.assertEqual(inventory['errors'], [])
        getter = next(row for row in inventory['methods'] if row['type'] == 'Quire.N.T' and row['signature'].startswith('Get`'))
        self.assertTrue(getter['exact_match'], getter)
        machine = [row for row in inventory['methods'] if '<Get>d__' in row['type']]
        self.assertTrue(machine and all(row['original'] is not None for row in machine), machine)
        move_next = next(row for row in machine if row['signature'].startswith('MoveNext`'))
        self.assertTrue(any(row['exact_match'] for row in machine), machine)
        self.assertIsNotNone(move_next['original'], move_next)


if __name__ == '__main__':
    unittest.main()

