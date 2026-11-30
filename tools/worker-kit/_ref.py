"""Shared helper: locate (generating on demand) the ignored Mathcad reference cache for one type.

Reads the Mathcad install at run time through tools/reference/reference.py; nothing it produces is ever committed (D15).
"""
import glob
import os
import subprocess
import sys

KIT = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(KIT))


def main_checkout():
    """The shared main checkout: the ignored reference cache lives there, not in each worktree."""
    common = subprocess.run(['git', 'rev-parse', '--path-format=absolute', '--git-common-dir'], cwd=REPO,
                            capture_output=True, text=True, check=True).stdout.strip()
    return os.path.dirname(common)


def reference(type_name, asm, ext):
    """Path of <type>.<ext> (ext: cs, il or members.tsv) in the cache, running reference.py first if it is missing.

    reference.py writes into the cache of the checkout it runs from, so a worktree generates into its own cache while
    older references may already sit in the main checkout's: look in both."""
    caches = dict.fromkeys(os.path.join(root, '.mirror-cache', asm) for root in (main_checkout(), REPO))

    def find():
        return [hit for cache in caches for hit in glob.glob(os.path.join(cache, '*', f'{type_name}.{ext}'))]

    hits = find()
    if not hits:
        env = dict(os.environ, PYTHONUTF8='1')
        subprocess.run([sys.executable, os.path.join(REPO, 'tools', 'reference', 'reference.py'), type_name,
                        '--assembly', asm, '--il'], check=True, stdout=subprocess.DEVNULL, env=env)
        hits = find()
    if not hits:
        sys.exit(f'no reference file for {type_name} ({ext}) in {asm}')
    return max(hits, key=os.path.getmtime)
