# Quick Answer Desktop 0.2.0

**EN** · [RU](#русский) · [DE](#deutsch)

Quick Answer Desktop is a small Windows program that lives in the system tray and answers test questions from **any window** — the same models and the same keys as the [Quick Answer browser extension](../README.en.md). It is a study assistant for self-checking and exam preparation; using it in exams, written tests or graded assessments is prohibited. It never clicks anything.

![Answer window of Quick Answer Desktop: a multiple-choice answer with a reason, and Kahoot colour tiles](https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/assets/screenshots/desktop-answer.png)

*The answer window, rendered by the program's own `--demo` mode with made-up sample answers.*

## Start

1. Download `QuickAnswerDesktop-0.2.0-windows.zip` from the [release `desktop-v0.2.0`](https://github.com/popovantondev/QuickAnswer/releases/tag/desktop-v0.2.0), check the SHA-256 against `QuickAnswerDesktop-SHA256SUMS.txt`, extract it anywhere and run `QuickAnswerDesktop.exe`. Windows 10/11 with .NET Framework 4.8 (built in); no installer, no administrator rights. The EXE is not code-signed, so SmartScreen may show a warning, and a school or company policy can block it.
2. A tray icon appears. Double-click it for **Settings**; on the first start the program copies the Groq/Gemini keys it finds in the Quick Answer extension (Edge, else Chrome; read-only). You can also type your own keys, or use the **Take from browser** button.
3. Press a key in any window:

| Key | What is sent |
|---|---|
| Ctrl+Shift+1 | all text of the active window (UI Automation) |
| Ctrl+Shift+2 | the whole screen of the active window's monitor |
| Ctrl+Shift+3 | the selected text (the clipboard is saved and restored) |
| Ctrl+Shift+4 | a region you draw with the mouse (Esc cancels) |

In Edge and Chrome the program stays out of the way and leaves the keys to the extension. The answer appears top right, always on top, without taking focus, and closes by itself after about 20 seconds.

## Models

Groq (`qwen/qwen3.8-27b`) and Gemini (`gemini-3.5-flash-lite`) with your own keys; ChatGPT (Codex CLI) and Claude Haiku (Claude Code) through the local bridge of the extension on your own subscription. Default cascade: Groq → Gemini → ChatGPT → Haiku. **Fast mode** asks all of them at once; the first usable answer wins. The tray menu has model, mode (AUTO / test), language (RU / DE / EN), settings and autostart.

**Bridge (optional).** Put the program next to the extension folder (`edge-quick-answer`) or set `bridgeDir` in `%LOCALAPPDATA%\QuickAnswerDesktop\settings.json` to its `companion` folder. The program then starts the bridge itself; it needs Node.js and a signed-in Codex CLI and/or Claude Code (see the main README).

## Your data

Questions, screenshots and selected text **are sent to the provider you choose**. Keys are stored with Windows DPAPI (current user) in `%LOCALAPPDATA%\QuickAnswerDesktop\settings.json`; screenshots stay in memory. The log (`log.txt` next to the settings) contains events and status codes only — never keys, the bridge code or question texts.

## Build from source

```
cd desktop
build.cmd
```

`build.cmd` uses the `csc.exe` that ships with Windows (C# 5) and produces one `QuickAnswerDesktop.exe` (optional argument: another output path). Sources: `src/*.cs`. `QuickAnswerDesktop.exe --demo <folder>` writes sample pictures of the answer window.

## Tested and not tested

Run by the author on one Windows 11 PC: all four keys in Notepad, ChatGPT/Haiku through the bridge, fast mode, key import, skipping Edge/Chrome. **Not tested:** Word and Teams, every tray-menu item and the settings dialog, autostart in the real Startup folder, monitors with different scaling. Reading all text of a window can fail in some programs — press Ctrl+Shift+2 or 4 then. Answers can be wrong: check them yourself. Rights: [docs/RIGHTS.md](../docs/RIGHTS.md).

---

## Русский

Quick Answer Desktop — небольшая программа для Windows в трее: отвечает на вопросы теста из **любого окна**, с теми же моделями и клавишами, что у [расширения Quick Answer](../README.ru.md). Учебный помощник для самопроверки; на экзаменах и оценочных тестах использовать запрещено. Ничего не нажимает сама.

1. Скачайте `QuickAnswerDesktop-0.2.0-windows.zip` из [релиза `desktop-v0.2.0`](https://github.com/popovantondev/QuickAnswer/releases/tag/desktop-v0.2.0), сверьте SHA-256 с `QuickAnswerDesktop-SHA256SUMS.txt`, распакуйте и запустите `QuickAnswerDesktop.exe`. Нужны Windows 10/11 и .NET Framework 4.8 (встроен); установки и прав администратора не требуется. EXE не подписан цифровой подписью — SmartScreen может предупредить, а политика школы или фирмы — запретить запуск.
2. Появится значок в трее; двойной щелчок — **Настройки**. При первом запуске программа сама берёт ключи Groq/Gemini из расширения (Edge, иначе Chrome; только чтение) — или введите свои.
3. Ctrl+Shift+1 — весь текст окна, 2 — весь экран, 3 — выделенный текст, 4 — область, обведённая мышью. В Edge и Chrome программа уступает клавиши расширению.

ChatGPT и Claude Haiku работают через локальный мост расширения (положите программу рядом с папкой `edge-quick-answer` или укажите `bridgeDir` в `settings.json`). Вопросы и снимки отправляются выбранному провайдеру; ключи хранятся под DPAPI, снимки — только в памяти. Проверено на одном ПК с Windows 11 в Блокноте; Word, Teams, все пункты меню и несколько мониторов с разным масштабом не проверялись.

## Deutsch

Quick Answer Desktop ist ein kleines Windows-Programm im Infobereich: Es beantwortet Testfragen aus **jedem Fenster**, mit denselben Modellen und Tasten wie die [Erweiterung Quick Answer](../README.md). Lernassistent zur Selbstkontrolle; in Prüfungen und benoteten Tests ist der Einsatz untersagt. Es klickt nie selbst.

1. `QuickAnswerDesktop-0.2.0-windows.zip` aus dem [Release `desktop-v0.2.0`](https://github.com/popovantondev/QuickAnswer/releases/tag/desktop-v0.2.0) laden, SHA-256 mit `QuickAnswerDesktop-SHA256SUMS.txt` vergleichen, entpacken und `QuickAnswerDesktop.exe` starten. Windows 10/11 mit .NET Framework 4.8 (eingebaut); keine Installation, keine Administratorrechte. Die EXE ist nicht code-signiert — SmartScreen kann warnen, Schul- oder Firmenrichtlinien können den Start verbieten.
2. Ein Symbol erscheint im Infobereich; Doppelklick öffnet die **Einstellungen**. Beim ersten Start übernimmt das Programm die Groq-/Gemini-Schlüssel der Erweiterung (Edge, sonst Chrome; nur lesend) — oder Sie tragen eigene ein.
3. Strg+Umschalt+1 — gesamter Fenstertext, 2 — ganzer Bildschirm, 3 — markierter Text, 4 — mit der Maus gezogener Bereich. In Edge und Chrome überlässt das Programm die Tasten der Erweiterung.

ChatGPT und Claude Haiku laufen über die lokale Bridge der Erweiterung (Programm neben den Ordner `edge-quick-answer` legen oder `bridgeDir` in `settings.json` setzen). Fragen und Bilder gehen an den gewählten Anbieter; Schlüssel liegen unter DPAPI, Bilder nur im Arbeitsspeicher. Geprüft auf einem Windows-11-PC im Editor; Word, Teams, alle Menüpunkte und mehrere Monitore mit unterschiedlicher Skalierung wurden nicht geprüft.
