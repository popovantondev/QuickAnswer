# Changelog

## Quick Answer Desktop 0.2.0 — Windows tray program (new)
- **A compiled program, not a script:** one `QuickAnswerDesktop.exe` (C#, .NET Framework 4.8 built into Windows, no installation, no administrator rights). Source in `desktop/`, built with `desktop/build.cmd`. The EXE is not code-signed, so Windows SmartScreen may warn.
- **Works in any window:** Ctrl+Shift+1 reads all text of the window (UI Automation), 2 captures the whole screen, 3 uses the selected text, 4 lets you draw a region with the mouse. In Edge and Chrome the program stays out of the way and leaves the keys to the extension.
- **Same models as the extension 1.8.4:** Groq, Gemini, ChatGPT and Claude Haiku through the local bridge; cascade Groq → Gemini → ChatGPT → Haiku, or ⚡ fast mode (all at once, first valid answer wins).
- **Answer window:** top right, always on top, takes no focus, closes by itself after ~20 s; Kahoot answers as coloured tiles, errors in red.
- **Tray menu:** model, mode (AUTO / test), language (RU / DE / EN), settings, autostart.
- **Keys:** on first start the program can copy your Groq/Gemini keys from the extension's storage in Edge or Chrome (read-only) and keeps them encrypted with Windows DPAPI (current user). Keys and the bridge code are never written to the log.
- **Bridge:** the program starts the local bridge itself (`companion/START_LUNA_HIDDEN.vbs` of the extension) and talks to it without a browser origin, with the connection code only.
- Replaces the untested PowerShell source preview “Desktop 0.1”, which stays available in its old release.

## Extension 1.8.4 — Edge + Chrome
- **Bridge connects by itself:** the bridge hands the connection code only to the extension loaded from its own folder (the ID of an unpacked extension is derived from its path). Settings and the background worker fetch the code automatically and once more after a rejected code; pasting `luna-pairing-token.txt` by hand still works.
- **⚡ Fast answer = all four at once:** Groq, Gemini and the bridge (ChatGPT + Haiku inside it) start together, the first usable answer wins and the others are cancelled. Cancelled requests are not counted in the statistics.
- **AUTO mode in the bridge:** the model itself decides whether a page is a Kahoot quiz or an ordinary test. If a model answers a Kahoot question with tile numbers, they are turned into colours (1 red, 2 blue, 3 yellow, 4 green).
- **Clearer errors:** with “ChatGPT only” or “Haiku only” selected and the bridge not running, the message says so instead of “no keys”.
- **For local helper programs:** the bridge accepts `POST /solve` without a browser origin when the connection code is supplied (used by Quick Answer Desktop); browsers always send an origin, so websites cannot use this path. A raw mode lets a helper bring its own instructions.
- Even frames of the settings sidebar, calmer colour of the error toast.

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
