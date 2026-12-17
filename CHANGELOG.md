# Changelog

## Quick Answer Desktop 0.3.0 — hidden from screenshots, no tray icon by default
- **Hidden from screenshots, recordings and screen sharing:** the answer window, the region selection, the settings window and the tray menu (with all submenus) are excluded from capture with `SetWindowDisplayAffinity` / `WDA_EXCLUDEFROMCAPTURE` (Windows 10 version 2004 or later). The menu shadow is switched off because it is a separate window that cannot be hidden. `QuickAnswerDesktop.exe --demo <folder>` now also writes `demo-menu.txt`: with hiding the menu changes 0.0 % of the screen pixels in a plain screen copy (without hiding: about 17 %).
- **No Windows balloon notifications:** messages (start, autostart, icon hidden) appear in the program's own window, which can be hidden from capture. The settings window has no taskbar button.
- **No tray icon by default:** **Ctrl+Shift+0** opens the same menu at the cursor (works everywhere, also in Edge and Chrome; focus returns to the window you were in). The menu item “No tray icon” switches the icon on and off; the choice is saved (`hideTray`). A short message at the start shows the keys.
- **Smarter models:** ChatGPT smart (gpt-6.3-astra), GPT Sol, GPT Terra, Claude Sonnet, Claude Opus and the optional local Qwen3-VL, selectable in the tray menu and in Settings. AUTO: Groq → Gemini → ChatGPT → Haiku → ChatGPT smart → Opus → local Qwen; Sol, Terra and Sonnet only when picked explicitly.
- **Longer time limit:** 15 s → up to 180 s; the HTTP timeout to the bridge is 180 s.
- **`--selftest`:** `QuickAnswerDesktop.exe --selftest out.txt [--image shot.png] <model ids…>` asks each model a control question (text or a picture) without any window and writes model, seconds and answer or error to the file.

## Extension 1.9.0 — Edge + Chrome
- **Smarter models through the local bridge:** “ChatGPT smart” (gpt-6.3-astra, effort high), GPT Sol (gpt-6.2-sol), GPT Terra (gpt-6.1-terra), Claude Sonnet and Claude Opus, selectable in the popup and in Settings (RU/DE/EN texts). AUTO order: Groq → Gemini → ChatGPT → Claude Haiku → ChatGPT smart → Claude Opus → local Qwen. Sol, Terra and Sonnet are used only when picked explicitly. “Another model” continues down the same list and, after the last one, starts again with Groq.
- **Optional offline model:** Qwen3-VL 4B through llama.cpp `llama-server`, downloaded by `companion/get-local-models.ps1` (SHA-256 checked, a wrong file is deleted) into `companion/local/`, which is not part of the repository or the ZIP (`*.gguf` and `companion/local/` are in `.gitignore`). The bridge starts it hidden on 127.0.0.1:8766 on first use, runs one model at a time and stops it after 15 minutes without questions. It is slower and weaker than the cloud models — a fallback without internet.
- **Time limit 15 s → up to 180 s** (smart models think long); the bridge limit per model is 170 s. The error text now names the real limit.
- The bridge error message names the chosen model when the bridge is not running.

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
- **For local helper programs:** the bridge accepts `POST /solve` without a browser origin when the connection code is supplied (used by Quick Answer Desktop); browsers always send an origin, so websites cannot use this path.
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
