"""Build the public release archives from tracked files only (no profiles, tokens or local state).

dist/QuickAnswer-Extension-<version>.zip  — the browser extension (Edge and Chrome)
dist/SHA256SUMS.txt                       — checksums
Quick Answer Desktop is packed separately by scripts/package-desktop.py (it needs the compiled EXE).
The old Desktop 0.1 source preview stays in its release v1.7.8-desktop-0.1-preview.
"""
from pathlib import Path
import subprocess, zipfile, hashlib, json

root = Path(__file__).resolve().parents[1]
version = json.loads((root / 'edge-quick-answer/manifest.json').read_text(encoding='utf-8'))['version']
tracked = subprocess.check_output(['git', 'ls-files', '-z'], cwd=root).decode().strip('\0').split('\0')
out = root / 'dist'
out.mkdir(exist_ok=True)
if any(out.iterdir()):
    raise SystemExit('dist/ is not empty: move the old archives away first.')


def pack(name, files):
    with zipfile.ZipFile(out / name, 'w', zipfile.ZIP_DEFLATED) as z:
        for rel in sorted(files):
            z.write(root / rel, rel)


common = ['docs/RIGHTS.md', 'docs/RIGHTS.de.md', 'docs/RIGHTS.ru.md', 'docs/VERIFICATION.md', 'docs/AUDIT.md', 'CHANGELOG.md']
pack('QuickAnswer-Extension-%s.zip' % version, [f for f in tracked if f.startswith('edge-quick-answer/')] + common)
(out / 'SHA256SUMS.txt').write_text(''.join(hashlib.sha256(p.read_bytes()).hexdigest() + '  ' + p.name + '\n'
                                            for p in sorted(out.glob('*.zip'))), encoding='utf-8')
print('\n'.join(sorted(p.name for p in out.iterdir())))
