<!-- ppk-readme:head:start -->
<a href="https://popovantondev.github.io/QuickAnswer/index-en.html"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/header-en-dark.3c7057b3.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/header-en-light.e55f305d.svg" width="880" alt="Quick Answer — Study assistant for Edge and Chrome. Edge · Chrome · Windows, Release 1.8.3"></picture></a>
<!-- ppk-readme:head:end -->

# Quick Answer

[Русский](README.ru.md) · [Deutsch](README.md) · **English**

<!-- ppk-readme:body:start -->
<p>
<a href="https://github.com/popovantondev/QuickAnswer/releases/tag/v1.8.3"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-download-en-dark.98057091.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-download-en-light.ea95b907.svg" width="136" alt="Download"></picture></a>
<a href="https://popovantondev.github.io/QuickAnswer/index-en.html"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-website-en-dark.3c002f76.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-website-en-light.bf715182.svg" width="120" alt="Website"></picture></a>
<a href="https://popovantondev.github.io/QuickAnswer/Guide-en.html"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-guide-en-dark.16e3ebf2.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-guide-en-light.1ba90d65.svg" width="141" alt="User guide"></picture></a>
<a href="https://github.com/popovantondev/QuickAnswer/issues/new"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-bug-en-dark.fb96a69e.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-bug-en-light.0b7574b3.svg" width="196" alt="Report a problem"></picture></a>
</p>

<p><a href="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/assets/screenshots/popup-en.png"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/preview-en-dark.17f0c09d.webp"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/preview-en-light.efadafab.webp" width="880" alt="Quick Answer interface"></picture></a><br>
<sub><a href="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/assets/screenshots/popup-en.png">Full screenshot</a></sub></p>

<picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/divider-dark.187dbbf7.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/divider-light.1cc7ffb8.svg" width="880" alt="Divider"></picture>
<!-- ppk-readme:body:end -->

**Quick Answer is a study assistant for self-checking and exam preparation. The rules of your school or university apply: using it in exams, written tests or graded assessments is prohibited.**

**Extension for Edge and Chrome 1.8.3 (in use by the project author) · Desktop 0.1 source preview (Windows runtime not yet verified)**

*The screenshot shows the 1.8.3 interface with demonstration data; API keys and private pages are not shown.*

The extension for Edge and Chrome reads the text or a screenshot of a page, asks an AI model (Groq → Gemini with your own key → ChatGPT → Claude Haiku through a local bridge on your subscription) and shows a short answer with a reason you can check. A Windows desktop preview is included as well. The application does not click answers automatically.

| Edge / Chrome extension | Windows desktop preview |
|---|---|
| Read the visible page text, capture a tab, or select a page region | Capture all monitors, the foreground application window, or a selected screen region |
| Ctrl+Shift+1 / 2 / 3 / 4 | Ctrl+Alt+1 (screen), 2 (window), 4 (region) |
| Per-profile browser storage and password-encrypted export | DPAPI-encrypted API keys in `%LOCALAPPDATA%\QuickAnswerDesktop` |
| RU / DE / EN, light/dark | RU / DE / EN, compact dark UI |

## What's new in 1.8.3

- **Chrome.** The same extension folder also runs in Google Chrome; “Shortcuts” opens the shortcut page of the browser you are using.
- **ChatGPT and Claude Haiku on your subscription.** The local bridge `companion/luna-bridge.js` sends the question to Codex CLI (ChatGPT) or Claude Code (Haiku) – no API keys. It starts without a window: `companion/START_LUNA_HIDDEN.vbs` (a shortcut can go into `shell:startup`); stop it with `STOP_LUNA.vbs`.
- **⚡ Fast answer.** A checkbox in the popup and in Settings: ChatGPT and Haiku are asked at once and the first answer wins (author's measurement: ~1.8 s instead of ~2.5 s). It uses the subscriptions twice as fast, so it is off by default.
- **More accurate matching.** Answers to matching tasks are checked against the entries of the page's drop-down lists.
- **Interface.** The version comes from the manifest, new texts in RU/DE/EN, garbled shortcut descriptions fixed.

Full list: [CHANGELOG.md](CHANGELOG.md).

## First steps

**Edge or Chrome:** Download `QuickAnswer-Extension-1.8.3.zip` from [Releases](https://github.com/popovantondev/QuickAnswer/releases), extract it, open `edge://extensions` or `chrome://extensions`, enable Developer mode and **Load unpacked** → `edge-quick-answer`. If updating, copy the new source files over the existing unpacked folder and reload the same extension entry. **Do not remove the extension**: a new extension ID can lose access to the previous browser profile data.

**ChatGPT and Claude Haiku (optional):** Node.js plus a subscription sign-in in Codex CLI (`codex login`) and/or Claude Code (`claude /login`). Run `companion/START_LUNA_HIDDEN.vbs` and paste the connection code from `%LOCALAPPDATA%\EdgeQuickAnswer\luna-pairing-token.txt` into the extension settings. With a portable Node.js, put its folder as one line into `companion/node-path.txt`.

**Desktop:** Extract the `QuickAnswer-Desktop-0.1-SourcePreview.zip` archive and run `START_QuickAnswer.cmd` on Windows 10/11. It uses built-in Windows PowerShell 5.1, WinForms and .NET; no installer or administrator access is required. A school or organisation device can still block script execution or screen capture via policy. Enter Groq / Gemini keys via **API keys**; they are saved for the current Windows user using DPAPI. Desktop uses **different hotkeys** to avoid collisions with the extension. For foreground window capture, focus the target window first and press **Ctrl+Alt+2**.

The **desktop build is an experimental script-based application, not a compiled EXE**, and has not been run on a Windows device in this build environment. Network latency may exceed 15 seconds when providers time out or fail over; no latency guarantee is offered.

## Guides and distribution

[English guide](https://popovantondev.github.io/QuickAnswer/Guide-en.html) · [Deutsche Anleitung](https://popovantondev.github.io/QuickAnswer/Guide-de.html) · [Руководство](https://popovantondev.github.io/QuickAnswer/Guide-ru.html) · [Website](https://popovantondev.github.io/QuickAnswer/index-en.html) · [Rights and privacy](docs/RIGHTS.md)

Locally stored keys never go to the repository. Screenshots and extracted questions **are sent to the selected provider** during inference. Keep API keys and password-encrypted backups out of source control. Desktop screenshots are held in memory and are not saved by default. For ChatGPT and Claude Haiku the local bridge must be running and Codex CLI or Claude Code must be signed in with your subscription; the bridge listens on 127.0.0.1 only.

## Limitations

The extension responds only on accessible tabs, may misidentify an answer, and cannot guarantee real-time availability of provider models or free quotas. The desktop source preview has no automatic OCR/DOM read, does not auto-answer or operate other apps, and is not yet Windows-tested. The bundled desktop Bridge is currently incompatible with the browser-only Bridge (Origin validation); use Groq/Gemini for desktop evaluation. Desktop key-dialog labels and some errors are English; RU/DE/EN localization is partial.

## Rights

No license has been selected for the original source code; it is published for viewing. See [RIGHTS.md](docs/RIGHTS.md) ([Deutsch](docs/RIGHTS.de.md) · [Русский](docs/RIGHTS.ru.md)). Names of AI services are used descriptively; this project is not endorsed by their operators.
