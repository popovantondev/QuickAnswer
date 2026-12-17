# Public package review — 2026-10-15

Reviewed the supplied public-ready ZIP in an isolated staging folder. No installed application/profile files, prior Git history, backups, logs or user settings are included. Provider defaults and Bridge credentials are empty; test credentials are explicitly synthetic. Reviewed text for provider keys, GitHub tokens, private keys, Bridge tokens, personal paths, contact data, embedded payloads and external endpoints. Reviewed every PNG and SVG: icons, clearly labeled generated concepts and demonstration UI with empty key fields/zero counters; no real quiz pages. The Desktop answer-window image is rendered by the program's own `--demo` mode with made-up sample answers.

The included pattern audit and 138 source/static checks passed, as did encrypted-backup, choice-order and mocked execution checks. Desktop parsed without PowerShell syntax errors. These results do not establish runtime or provider compatibility. No live model requests or private captures were made.

Update 2026-12-01 (1.8.4 and Desktop 0.2.0): the Desktop sources (`desktop/src/*.cs`) are scanned by `scripts/audit-public.mjs` as well; the compiled EXE was checked for embedded keys and personal paths (none). The default bridge folder in Desktop is searched next to the program and is no longer a fixed path.

Update 2026-12-17 (1.9.0 and Desktop 0.3.0): the optional local model downloader `companion/get-local-models.ps1` fetches only from fixed URLs and deletes any file whose SHA-256 differs; `companion/local/` and `*.gguf` are ignored by Git and never shipped. The bridge starts the local model server on 127.0.0.1 only. The compiled EXE was checked again for embedded keys and personal paths (none).

Known limitations: Desktop 0.3.0 has been run on a single PC only (see docs/VERIFICATION.md) and its EXE is unsigned. Demonstration images (popup, settings, site) were re-rendered for 1.8.4 on 2026-12-01 with simulated browser APIs and empty keys; they are not a runtime test. Provider availability is unverified. Public source visibility grants no new license.
