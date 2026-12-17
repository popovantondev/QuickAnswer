<!-- ppk-readme:head:start -->
<a href="https://popovantondev.github.io/QuickAnswer/index-en.html"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/header-en-dark.430b0e09.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/header-en-light.2656c2ae.svg" width="880" alt="Quick Answer — Study assistant for Edge, Chrome and Windows. Edge · Chrome · Windows, Release 1.9.0"></picture></a>
<!-- ppk-readme:head:end -->

# Quick Answer

[Русский](README.ru.md) · [Deutsch](README.md) · **English**

<!-- ppk-readme:body:start -->
<p>
<a href="https://github.com/popovantondev/QuickAnswer/releases/tag/v1.9.0"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-download-en-dark.98057091.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-download-en-light.ea95b907.svg" width="136" alt="Download"></picture></a>
<a href="https://popovantondev.github.io/QuickAnswer/index-en.html"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-website-en-dark.3c002f76.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-website-en-light.bf715182.svg" width="120" alt="Website"></picture></a>
<a href="https://popovantondev.github.io/QuickAnswer/Guide-en.html"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-guide-en-dark.16e3ebf2.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-guide-en-light.1ba90d65.svg" width="141" alt="User guide"></picture></a>
<a href="https://github.com/popovantondev/QuickAnswer/issues/new"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-bug-en-dark.fb96a69e.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-bug-en-light.0b7574b3.svg" width="196" alt="Report a problem"></picture></a>
</p>

<p><a href="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/assets/screenshots/popup-en.png"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/preview-en-dark.6cf5dc23.webp"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/preview-en-light.76d4d574.webp" width="880" alt="Quick Answer interface"></picture></a><br>
<sub><a href="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/assets/screenshots/popup-en.png">Full screenshot</a></sub></p>

<picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/divider-dark.187dbbf7.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/divider-light.1cc7ffb8.svg" width="880" alt="Divider"></picture>
<!-- ppk-readme:body:end -->

**Quick Answer is a study assistant for self-checking and exam preparation. The rules of your school or university apply: using it in exams, written tests or graded assessments is prohibited.**

**Extension for Edge and Chrome 1.9.0 (in use by the project author) · Quick Answer Desktop 0.3.0 for Windows (run by the author on one PC)**

*The screenshot shows the 1.9.0 interface with demonstration data; API keys and private pages are not shown.*

The extension for Edge and Chrome reads the text or a screenshot of a page, asks an AI model (Groq → Gemini with your own key → ChatGPT → Claude Haiku through a local bridge on your subscription; then the smarter ChatGPT and Claude Opus, and an optional local model without internet) and shows a short answer with a reason you can check. **Quick Answer Desktop** is a small Windows program that does the same from any window. Neither of them clicks answers automatically.

| Edge / Chrome extension | Quick Answer Desktop (Windows) |
|---|---|
| Read the visible page text, capture a tab, or select a page region | Read all text of any window, the whole screen, the selected text, or a region you draw |
| Ctrl+Shift+1 / 2 / 3 / 4 (text / screenshot / mode / region) | Ctrl+Shift+1 / 2 / 3 / 4 (window text / screen / selection / region); in Edge and Chrome it leaves the keys to the extension |
| Keys in the browser profile, password-encrypted export | Keys copied from the extension on the first start, kept with DPAPI in `%LOCALAPPDATA%\QuickAnswerDesktop` |
| RU / DE / EN, light/dark | RU / DE / EN, compact dark answer window, hidden from screenshots and screen sharing |

## What's new

### Quick Answer Desktop 0.3.0 — a program for any window

<details>
<summary>Answer window — screenshot (sample data)</summary>

<img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/assets/screenshots/desktop-answer.png" width="300" alt="Answer window of Quick Answer Desktop: a multiple-choice answer with a reason and Kahoot colour tiles (sample data)">

</details>

- **One EXE, no installation.** Written in C# for the .NET Framework 4.8 that is part of Windows 10/11; no administrator rights. Source in [`desktop/`](desktop/), built with `desktop/build.cmd`. The EXE is **not code-signed**, so SmartScreen may warn.
- **Four keys in any window:** Ctrl+Shift+1 reads all text of the window, 2 captures the screen, 3 uses the selected text, 4 lets you draw a region.
- **Same models:** Groq, Gemini, ChatGPT and Claude Haiku through the extension's bridge; ⚡ fast mode asks all at once.
- **Answer window** top right, always on top, takes no focus; Kahoot answers as coloured tiles. The screenshot shows sample data from the program's `--demo` mode.
- **Tray menu:** model, mode, language, settings, autostart. The program starts the bridge itself.
- **Hidden from screenshots.** The answer window, region selection, settings and menu are excluded from screenshots, recordings and screen sharing (`SetWindowDisplayAffinity`, Windows 10 version 2004 or later). No Windows balloon notifications any more: messages appear in the program's own window; the settings window has no taskbar button.
- **No tray icon by default.** **Ctrl+Shift+0** opens the menu at the cursor, also in Edge and Chrome; the menu item “No tray icon” switches the icon back on. At the start a short message shows the keys.
- **Smarter models:** ChatGPT smart, GPT Sol, GPT Terra, Claude Sonnet, Claude Opus and the optional local Qwen3-VL — chosen in the menu; AUTO tries them after the fast ones. The time limit is up to 180 seconds. `QuickAnswerDesktop.exe --selftest out.txt [--image shot.png] <model ids…>` checks models without any window.

Details: [desktop/README.md](desktop/README.md). It replaces the untested PowerShell preview “Desktop 0.1”, which stays in its [old release](https://github.com/popovantondev/QuickAnswer/releases/tag/v1.7.8-desktop-0.1-preview).

### Extension 1.9.0

- **Smarter models through the bridge.** “ChatGPT smart” (gpt-6.3-astra, effort high), GPT Sol (gpt-6.2-sol), GPT Terra (gpt-6.1-terra), Claude Sonnet and Claude Opus. AUTO: Groq → Gemini → ChatGPT → Claude Haiku → ChatGPT smart → Claude Opus → local Qwen; Sol, Terra and Sonnet only when you pick them explicitly.
- **Optional offline model.** Qwen3-VL 4B through llama.cpp `llama-server`, downloaded by `companion/get-local-models.ps1` (SHA-256 checked) into `companion/local/` (not part of the ZIP). The bridge starts it hidden on 127.0.0.1:8766 on first use, keeps one model at a time and stops it after 15 minutes idle. Slower and weaker than the cloud models — a fallback without internet.
- **Longer time limit:** 15 s → up to 180 s, because smart models think long (bridge limit 170 s).

Full list: [CHANGELOG.md](CHANGELOG.md).

## First steps

**Edge or Chrome:** Download `QuickAnswer-Extension-1.9.0.zip` from [Releases](https://github.com/popovantondev/QuickAnswer/releases), extract it, open `edge://extensions` or `chrome://extensions`, enable Developer mode and **Load unpacked** → `edge-quick-answer`. If updating, copy the new source files over the existing unpacked folder and reload the same extension entry. **Do not remove the extension**: a new extension ID can lose access to the previous browser profile data.

**ChatGPT and Claude Haiku (optional):** Node.js plus a subscription sign-in in Codex CLI (`codex login`) and/or Claude Code (`claude /login`). Run `companion/START_LUNA_HIDDEN.vbs`; the extension picks up the connection code by itself (if it does not, paste the code from `%LOCALAPPDATA%\EdgeQuickAnswer\luna-pairing-token.txt` into Settings). With a portable Node.js, put its folder as one line into `companion/node-path.txt`. The smarter models and the optional offline model use the same bridge; for the offline model run `powershell -ExecutionPolicy Bypass -File companion/get-local-models.ps1` once (a few GB download) and restart the bridge.

**Desktop:** Download `QuickAnswerDesktop-0.3.0-windows.zip` from the [Desktop release](https://github.com/popovantondev/QuickAnswer/releases/tag/desktop-v0.3.0), check the SHA-256 against `QuickAnswerDesktop-SHA256SUMS.txt`, extract it and run `QuickAnswerDesktop.exe` (Windows 10/11, no installer). By default there is no tray icon: press Ctrl+Shift+0 for the menu at the cursor (Settings, model, “No tray icon” to bring the icon back). For ChatGPT and Claude Haiku keep the program next to the `edge-quick-answer` folder (or set `bridgeDir` in `%LOCALAPPDATA%\QuickAnswerDesktop\settings.json`). A school or company policy can still block unsigned programs or global keyboard hooks.

## Guides and distribution

[English guide](https://popovantondev.github.io/QuickAnswer/Guide-en.html) · [Deutsche Anleitung](https://popovantondev.github.io/QuickAnswer/Guide-de.html) · [Руководство](https://popovantondev.github.io/QuickAnswer/Guide-ru.html) · [Website](https://popovantondev.github.io/QuickAnswer/index-en.html) · [Rights and privacy](docs/RIGHTS.md)

Locally stored keys never go to the repository. Screenshots and extracted questions **are sent to the selected provider** during inference. Keep API keys and password-encrypted backups out of source control. Desktop screenshots stay in memory; its log holds events and status codes only. For ChatGPT and Claude Haiku the local bridge must be running and Codex CLI or Claude Code must be signed in with your subscription; the bridge listens on 127.0.0.1 only.

## Limitations

The extension responds only on accessible tabs, may misidentify an answer, and cannot guarantee real-time availability of provider models or free quotas. Desktop 0.3.0 was run by the author on a single Windows 11 PC (all four keys in Notepad, ChatGPT/Haiku through the bridge, key import); **not tested:** Word and Teams, every tray-menu item and the settings dialog, autostart in the real Startup folder, monitors with different scaling. Reading all text of a window can fail in some programs — press Ctrl+Shift+2 or 4 then. Hiding from screenshots uses the Windows display-affinity setting and was checked on one PC with a plain screen copy, not with every recording or conferencing program; some capture tools may ignore it. No accuracy comparison of the smart and local models is published: they are slower than the fast ones, and the local Qwen3-VL 4B is clearly weaker than the cloud models. Desktop has no answer cache and no “other model” key yet.

## Rights

No license has been selected for the original source code; it is published for viewing. See [RIGHTS.md](docs/RIGHTS.md) ([Deutsch](docs/RIGHTS.de.md) · [Русский](docs/RIGHTS.ru.md)). Names of AI services are used descriptively; this project is not endorsed by their operators.
