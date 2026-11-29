"""lane_merge's optimistic validation and its landing paths, in disposable repositories; no build, real pushes to a
local bare origin."""
import json
import os
from pathlib import Path
import shutil
import subprocess
import tempfile
import unittest
from unittest import mock

import il_merge
import lane_merge
import merge_lock


def git(cwd, *args):
    return subprocess.run(['git', *args], cwd=cwd, check=True, capture_output=True, text=True).stdout.strip()


class LaneMergeTests(unittest.TestCase):
    def setUp(self):
        temp = tempfile.TemporaryDirectory(prefix='quire-lane-merge-test-')
        self.addCleanup(temp.cleanup)
        top = Path(temp.name)
        self.origin, self.main, self.lane, self.other = top / 'origin.git', top / 'main', top / 'lane', top / 'other'
        git(top, 'init', '-q', '--bare', '-b', 'main', str(self.origin))
        git(top, 'clone', '-q', str(self.origin), str(self.main))
        for key, value in (('user.name', 'T'), ('user.email', 't@x.invalid'), ('core.hooksPath', '')):
            git(self.main, 'config', key, value)
        self.write(self.main, '.gitignore', '.mirror-cache/\n')
        self.write(self.main, 'README.md', 'base\n')
        self.write(self.main, 'src/P/P.csproj', '<Project />\n')
        self.write(self.main, 'src/P/T.cs', 'base\n')
        self.write(self.main, 'src/Q/Q.csproj', '<Project />\n')
        self.commit(self.main, 'base')
        git(self.main, 'push', '-q', 'origin', 'main')
        git(self.main, 'worktree', 'add', '-q', '-b', 'work', str(self.lane))
        git(top, 'clone', '-q', str(self.origin), str(self.other))
        for key, value in (('user.name', 'O'), ('user.email', 'o@x.invalid'), ('core.hooksPath', '')):
            git(self.other, 'config', key, value)
        self.write(self.lane, 'src/P/T.cs', 'candidate\n')
        self.commit(self.lane, 'candidate')
        cwd = os.getcwd()
        os.chdir(self.lane)
        self.addCleanup(os.chdir, cwd)
        for patch in (mock.patch.dict(os.environ, {'QUIRE_MERGE_LOCK': str(top / 'lock')}),
                      mock.patch.object(il_merge, 'ROOT', il_merge.ROOT)):
            patch.start()
            self.addCleanup(patch.stop)
        self.checks, self.bases, self.locked = [], [], []
        patch = mock.patch.object(lane_merge, 'RECONCILE', False)  # the revalidating path; reconcile has its own test
        patch.start()
        self.addCleanup(patch.stop)

    def write(self, root, path, text):
        (root / path).parent.mkdir(parents=True, exist_ok=True)
        (root / path).write_text(text)

    def commit(self, root, message):
        git(root, 'add', '-A')
        git(root, 'commit', '-qm', message)
        return git(root, 'rev-parse', 'HEAD')

    def upstream(self, path, text='upstream\n'):
        """Another lane lands on origin."""
        git(self.other, 'pull', '-q', '--ff-only')
        self.write(self.other, path, text)
        self.commit(self.other, 'upstream')
        git(self.other, 'push', '-q', 'origin', 'main')

    def land(self, during=()):
        """lane_merge with the gate's checks recorded; during[i]: a path another lane changes on origin during check
        i + 1. Returns the exit code and the last round's landing; self.landings has every round's."""
        def check(base, projects, results, *args, **kwargs):
            self.checks.append(projects)
            self.bases.append(base)
            self.locked.append(merge_lock.is_held())
            if len(self.checks) <= len(during):
                self.upstream(during[len(self.checks) - 1], f'upstream {len(self.checks)}\n')
            return {'passed': True, 'checked': [], 'failures': []}
        with mock.patch.object(il_merge.release_il, 'check', side_effect=check):
            code = lane_merge.main(['work', '--main', str(self.main)])
        receipts = sorted((self.main / '.mirror-cache').glob('gate-il-*/gate.json'), key=os.path.getmtime)
        self.landings = [record['landing'] for record in (json.loads(r.read_text()) for r in receipts)
                         if 'landing' in record]
        return code, (self.landings[-1] if self.landings else None)

    def test_a_branch_that_breaks_the_gate_rules_tests_does_not_land(self):
        test = 'import unittest\nclass T(unittest.TestCase):\n    def test_rule(self):\n        self.assertTrue(%s)\n'
        self.write(self.lane, 'tools/validation/test_rule.py', test % 'False')
        self.commit(self.lane, 'a broken rule')
        with mock.patch('sys.stderr') as stderr:
            code, landing = self.land()
        self.assertEqual(code, 1)
        self.assertEqual(self.checks, [])  # stopped before the gate
        self.assertIn('unit tests of tools/validation/ fail', stderr.write.call_args_list[0].args[0])
        self.assertNotEqual(git(self.origin, 'rev-parse', 'main'), git(self.lane, 'rev-parse', 'work'))
        self.write(self.lane, 'tools/validation/test_rule.py', test % 'True')
        self.commit(self.lane, 'the rule holds')
        self.assertEqual(self.land()[0], 0)
        self.assertEqual(git(self.origin, 'rev-parse', 'main'), git(self.lane, 'rev-parse', 'work'))

    def test_the_gate_rules_tests_run_only_for_a_branch_that_changes_them(self):
        real = subprocess.run
        def run(command, *args, **kwargs):
            self.assertEqual(command[0], 'git', 'no tests expected')
            return real(command, *args, **kwargs)
        with mock.patch.object(lane_merge.subprocess, 'run', run):
            lane_merge.tool_tests(self.lane, 'main', 60)

    def test_an_unmoved_main_lands_the_validated_tip(self):
        code, landing = self.land()
        self.assertEqual(code, 0)
        self.assertEqual(self.checks, [['P']])
        self.assertEqual(landing['path'], 'validated')
        self.assertEqual(git(self.origin, 'rev-parse', 'main'), git(self.lane, 'rev-parse', 'work'))

    def kept(self):
        """The durable receipts, by run folder name."""
        return {path.stem: json.loads(path.read_text()) for path in (self.main / '.mirror-cache/receipts').glob('*.json')}

    def test_the_round_that_lands_keeps_its_receipt_outside_the_run_folders(self):
        code, landing = self.land(during=['src/P/Other.cs'])
        self.assertEqual(code, 0)
        runs = {path.parent.name: json.loads(path.read_text())
                for path in (self.main / '.mirror-cache').glob('gate-il-*/gate.json')}
        self.assertEqual(len(runs), 2)  # the retried round and the one that landed
        kept = self.kept()
        self.assertEqual(len(kept), 1)
        (name, receipt), = kept.items()
        self.assertEqual(runs[name]['landing'], landing)
        self.assertEqual({key: receipt[key] for key in runs[name]}, runs[name])  # the whole record
        self.assertTrue(receipt['landing']['pushed'])
        self.assertEqual(receipt['landing']['tip'], git(self.origin, 'rev-parse', 'main'))
        self.assertRegex(receipt['landed_at'], r'^\d{4}-\d\d-\d\dT\d\d:\d\d:\d\dZ$')
        # Removing every run folder, as an ad hoc cleanup did, leaves the receipt.
        for folder in (self.main / '.mirror-cache').glob('gate-il-*'):
            shutil.rmtree(folder)
        self.assertEqual(self.kept(), kept)

    def test_a_revalidated_landing_keeps_both_records(self):
        code, landing = self.land(during=['src/P/Other.cs'] * lane_merge.ROUNDS)
        self.assertEqual((code, landing['path']), (0, 'revalidated'))
        kept = self.kept()
        self.assertEqual(len(kept), 2)
        revalidation = kept[Path(landing['receipt']).parent.name]
        self.assertTrue(revalidation['applied'])
        self.assertEqual(revalidation['tip'], landing['tip'])

    def test_a_round_that_does_not_land_keeps_no_receipt(self):
        def check(*args, **kwargs):
            return {'passed': False, 'checked': [], 'failures': []}
        with mock.patch.object(il_merge.release_il, 'check', side_effect=check):
            self.assertEqual(lane_merge.main(['work', '--main', str(self.main)]), 1)
        self.assertEqual(len(list((self.main / '.mirror-cache').glob('gate-il-*/gate.json'))), 1)
        self.assertEqual(self.kept(), {})

    def test_an_unrelated_upstream_change_lands_without_building_again(self):
        code, landing = self.land(during=['README.md'])
        self.assertEqual(code, 0)
        self.assertEqual(self.checks, [['P']])
        self.assertEqual(landing['path'], 'rebased-unaffected')
        self.assertEqual(git(self.origin, 'rev-parse', 'main'), git(self.lane, 'rev-parse', 'work'))
        self.assertEqual(git(self.origin, 'show', 'main:README.md'), 'upstream 1')

    def test_an_upstream_change_to_a_compared_project_is_validated_again_outside_the_lock(self):
        code, landing = self.land(during=['src/P/Other.cs'])
        self.assertEqual(code, 0)
        self.assertEqual(self.checks, [['P'], ['P']])
        # Round 2 validated against main with the other lane's change, which the landed tip sits on.
        self.assertEqual(self.bases[1], git(self.origin, 'rev-parse', 'main~1'))
        self.assertNotEqual(self.bases[0], self.bases[1])
        self.assertEqual(self.locked, [False, False])
        self.assertEqual([(l['round'], l['path']) for l in self.landings], [(1, 'retry'), (2, 'validated')])
        self.assertNotIn('pushed', self.landings[0])
        self.assertTrue(landing['pushed'])
        for entry in self.landings:
            self.assertGreaterEqual(entry['lock_wait_s'], 0)
            self.assertGreaterEqual(entry['lock_held_s'], 0)
        self.assertEqual(git(self.origin, 'rev-parse', 'main'), git(self.lane, 'rev-parse', 'work'))
        self.assertEqual(git(self.origin, 'show', 'main:src/P/Other.cs'), 'upstream 1')

    def test_while_main_keeps_moving_the_last_round_revalidates_under_the_lock(self):
        code, landing = self.land(during=['src/P/Other.cs'] * lane_merge.ROUNDS)
        self.assertEqual(code, 0)
        self.assertEqual(len(self.checks), lane_merge.ROUNDS + 1)
        self.assertEqual(self.locked, [False] * lane_merge.ROUNDS + [True])
        self.assertEqual([l['path'] for l in self.landings], ['retry'] * (lane_merge.ROUNDS - 1) + ['revalidated'])
        self.assertTrue(landing['pushed'])
        self.assertEqual(git(self.origin, 'rev-parse', 'main'), git(self.lane, 'rev-parse', 'work'))
        self.assertEqual(git(self.origin, 'show', 'main:src/P/Other.cs'), f'upstream {lane_merge.ROUNDS}')

    def test_with_reconcile_the_last_round_lands_the_clean_rebase_and_queues_it(self):
        with mock.patch.object(lane_merge, 'RECONCILE', True):
            code, landing = self.land(during=['src/P/Other.cs'] * lane_merge.ROUNDS)
        self.assertEqual((code, landing['path']), (0, 'reconciled'))
        self.assertEqual(len(self.checks), lane_merge.ROUNDS)
        self.assertEqual(git(self.origin, 'rev-parse', 'main'), git(self.lane, 'rev-parse', 'work'))
        queued = (self.main / '.mirror-cache' / 'reconcile-pending.jsonl').read_text().splitlines()
        self.assertEqual(json.loads(queued[-1])['commit'], landing['tip'])

    def test_a_retried_round_can_land_without_building_again(self):
        code, landing = self.land(during=['src/P/Other.cs', 'README.md'])
        self.assertEqual(code, 0)
        self.assertEqual(len(self.checks), 2)
        self.assertEqual([l['path'] for l in self.landings], ['retry', 'rebased-unaffected'])
        self.assertEqual(git(self.origin, 'rev-parse', 'main'), git(self.lane, 'rev-parse', 'work'))
        self.assertEqual(git(self.origin, 'show', 'main:README.md'), 'upstream 2')
        self.assertEqual(git(self.main, 'for-each-ref', 'refs/lane-merge/'), '')  # the pinned base is removed

    def test_an_upstream_move_out_of_a_compared_project_is_revalidated(self):
        git(self.other, 'pull', '-q', '--ff-only')
        git(self.other, 'mv', 'src/P/P.csproj', 'src/Q/Moved.csproj')
        self.commit(self.other, 'move')
        git(self.other, 'push', '-q', 'origin', 'main')
        moved = git(self.other, '-c', 'diff.renames=true', 'diff', '--name-only', 'HEAD~1', 'HEAD').splitlines()
        self.assertNotIn('src/P/P.csproj', moved)  # what a rename-detecting diff would have missed
        self.assertFalse(lane_merge.inputs_untouched(
            lane_merge.git('diff', '--name-only', 'HEAD~1', 'HEAD', cwd=self.other).splitlines(), self.lane, ['P'], []))

    def test_a_lane_copy_runs_mains_gate(self):
        self.write(self.main, 'tools/validation/lane_merge.py', 'import sys\nsys.exit(7)\n')
        self.commit(self.main, 'main gate')
        with mock.patch.dict(os.environ, {lane_merge.REEXEC: ''}):
            self.assertEqual(lane_merge.main(['work', '--main', str(self.main)]), 7)
        self.assertEqual(self.checks, [])

    def test_shared_inputs_are_revalidated(self):
        for path in ('Directory.Build.props', 'docs/mirror/type-map.csv', 'docs/mirror/source-layout.json',
                     'tools/Quire.Tools.MethodAudit/Program.cs'):
            self.assertFalse(lane_merge.inputs_untouched([path], self.lane, ['P'], []), path)
        self.assertTrue(lane_merge.inputs_untouched(['docs/x.md', 'src/Q/Q.cs'], self.lane, ['P'], []))
        self.assertFalse(lane_merge.inputs_untouched(['src/Directory.Build.props'], self.lane, ['P'], []))
        self.assertFalse(lane_merge.inputs_untouched(['docs/mirror/native/x.json'], self.lane, [], ['N']))
        # A project the compared one references, here through its Generated/Mirror.props.
        self.write(self.lane, 'src/P/Generated/Mirror.props', r'<ProjectReference Include="..\Q\Q.csproj" />')
        self.assertFalse(lane_merge.inputs_untouched(['src/Q/Q.cs'], self.lane, ['P'], []))

    def test_nested_child_input_does_not_dirty_parent_project(self):
        self.write(self.lane, 'docs/mirror/source-layout.json',
                   '{"Parent":"ThirdParty/Parent","Child":"ThirdParty/Parent/Child"}')
        self.write(self.lane, 'src/ThirdParty/Parent/Parent.csproj', '<Project />')
        self.write(self.lane, 'src/ThirdParty/Parent/Child/Child.csproj', '<Project />')
        self.assertTrue(lane_merge.inputs_untouched(
            ['src/ThirdParty/Parent/Child/Child.cs'], self.lane, ['Parent'], []))

    def test_a_conflicting_rebase_is_aborted_and_reported(self):
        tip = git(self.lane, 'rev-parse', 'work')
        self.upstream('src/P/T.cs', 'other\n')
        with mock.patch('sys.stderr') as stderr:
            code, _ = self.land()
        self.assertEqual(code, 1)
        message = ''.join(call.args[0] for call in stderr.write.call_args_list)
        self.assertIn('was aborted', message)
        self.assertIn('src/P/T.cs', message)
        self.assertEqual(git(self.lane, 'rev-parse', 'work'), tip)
        self.assertEqual(git(self.lane, 'status', '--porcelain'), '')
        self.assertFalse((Path(git(self.lane, 'rev-parse', '--git-dir')) / 'rebase-merge').exists())
        self.assertEqual(self.checks, [])


if __name__ == '__main__':
    unittest.main()
