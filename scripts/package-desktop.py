"""Pack the compiled Quick Answer Desktop into dist/ (next to the extension archive).

Usage:  python scripts/package-desktop.py <path to QuickAnswerDesktop.exe>
Build the EXE first with desktop/build.cmd. Writes
  dist/QuickAnswerDesktop-<version>-windows.zip   (EXE, README.md, RIGHTS.md)
  dist/QuickAnswerDesktop-SHA256SUMS.txt          (checksums of the ZIP and of the EXE inside)
The version is read from desktop/src/AssemblyInfo.cs (major.minor.patch).
"""
from pathlib import Path
import hashlib, re, sys, zipfile

root = Path(__file__).resolve().parents[1]
if len(sys.argv) != 2:
    raise SystemExit(__doc__)
exe = Path(sys.argv[1])
if not exe.is_file():
    raise SystemExit('EXE not found: %s' % exe)
info = (root / 'desktop/src/AssemblyInfo.cs').read_text(encoding='utf-8')
m = re.search(r'AssemblyVersion\("(\d+)\.(\d+)\.(\d+)\.\d+"\)', info)
if not m:
    raise SystemExit('AssemblyVersion not found in desktop/src/AssemblyInfo.cs')
version = '.'.join(m.groups())
out = root / 'dist'
out.mkdir(exist_ok=True)
name = 'QuickAnswerDesktop-%s-windows.zip' % version
if (out / name).exists():
    raise SystemExit('%s already exists in dist/: move it away first.' % name)
with zipfile.ZipFile(out / name, 'w', zipfile.ZIP_DEFLATED) as z:
    z.write(exe, 'QuickAnswerDesktop.exe')
    z.write(root / 'desktop/README.md', 'README.md')
    z.write(root / 'docs/RIGHTS.md', 'RIGHTS.md')
sha = lambda b: hashlib.sha256(b).hexdigest()
(out / 'QuickAnswerDesktop-SHA256SUMS.txt').write_text(
    '%s  %s\n%s  QuickAnswerDesktop.exe (inside the ZIP)\n' % (sha((out / name).read_bytes()), name, sha(exe.read_bytes())),
    encoding='utf-8')
print(name)
