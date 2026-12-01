# Changelog

## Extension 1.8.3 — Edge + Chrome
- **Google Chrome:** the same unpacked folder loads in Chrome and Edge. Texts no longer say “Edge” where they mean the browser; the “Shortcuts” button opens `chrome://extensions/shortcuts` or `edge://extensions/shortcuts` as appropriate.
- **ChatGPT and Claude Haiku through your subscription:** the local bridge (`companion/luna-bridge.js`, 127.0.0.1:8765) now has two engines — Codex CLI (ChatGPT, effort `low`, override with `QA_EFFORT`) and Claude Code (`claude -p --model haiku`, a pre-started process to save start-up time). No API keys are needed for them.
- **⚡ Fast answer:** optional checkbox in the popup and in Settings. ChatGPT and Haiku are asked at the same time and the first valid answer wins. Off by default because it uses both subscriptions.
- **AUTO chain:** Groq → Gemini → ChatGPT → Claude Haiku. “Claude Haiku only” is selectable.
- **Matching questions:** answers are reconciled with the exact entries of the page’s drop-down lists; the prompt asks for the exact entry text instead of a number. Codex starts a fresh dialog every three questions.
- **Bridge without a window:** `START_LUNA_HIDDEN.vbs` (does not start twice) and `STOP_LUNA.vbs`. A portable Node.js folder can be named in `companion/node-path.txt` (not part of the repository).
- **Interface fixes:** version shown from the manifest instead of a hard-coded “1.7.8”; garbled characters in the shortcut descriptions of `manifest.json` fixed; new texts in RU/DE/EN; the popup stays under the 600 px browser limit; dark-theme contrast of the settings title.
- Encrypted settings export includes the fast-answer option.

## Edge 1.7.8
- Contrast corrections for Groq, Gemini and ChatGPT labels in dark mode.
- Existing answer extraction, number mapping, screenshot modes and hotkeys preserved.

## Desktop 0.1 Preview
- New source-only Windows portable client using built-in PowerShell 5.1 and WinForms.
- Global capture hotkeys, screen/window/region JPEG capture, provider fallback, DPAPI credential protection.
- Experimental: not yet tested under Windows. No compiled EXE or installer.

## Repository preparation
- Source isolated from browser profile data and local desktop settings.
- Three-language README and project website, screenshot/data handling notices.
- Local secret-pattern checks and source verification script.
