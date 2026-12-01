# Release procedure

1. Verify the extension source is at the version in `edge-quick-answer/manifest.json` (now **1.8.4**) and matches the build tested in Edge and Chrome.
2. Run `node scripts/check-release.mjs`, `node scripts/check-backup.mjs`, `node scripts/check-choice-map.mjs`, `node scripts/check-execution.mjs`, `node scripts/audit-public.mjs`.
3. Recheck for secrets and identifying local paths after every new screenshot or documentation change.
4. Publish only sanitized source to a newly created **QuickAnswer** repository. Never publish `%LOCALAPPDATA%`, browser profile, encrypted settings backups, paired bridge tokens, API keys, diagnostics or user's screenshots.
5. Desktop (`desktop/`, Quick Answer Desktop 0.2.0): build it with `desktop/build.cmd`, run `QuickAnswerDesktop.exe --demo <folder>` for the answer-window screenshots, then pack the EXE with `python scripts/package-desktop.py <path to exe>`. Publish it as its own release (`desktop-v0.2.0`); the extension keeps the `v1.8.x` tags. Before calling Desktop stable, test the items listed as untested in docs/VERIFICATION.md and sign the EXE if a certificate is available.
6. No original-code license has been selected; keep the rights statements in docs/RIGHTS.md, RIGHTS.de.md and RIGHTS.ru.md consistent. Do not change other public repositories without explicit need.
