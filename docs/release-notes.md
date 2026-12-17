## English

**Changes:** Quick Answer 1.9.0. **Smarter models through the local bridge:** “ChatGPT smart” (gpt-6.3-astra, effort high), GPT Sol, GPT Terra, Claude Sonnet and Claude Opus. AUTO order: Groq → Gemini → ChatGPT → Claude Haiku → ChatGPT smart → Claude Opus → local Qwen; Sol, Terra and Sonnet only when you pick them. **Optional offline model:** Qwen3-VL 4B through llama.cpp `llama-server`, downloaded by `companion/get-local-models.ps1` (SHA-256 checked) into `companion/local/` (not shipped); the bridge starts it hidden on 127.0.0.1:8766 on first use, one model at a time, and stops it after 15 minutes idle. It is slower and weaker than the cloud models — a fallback without internet. **Time limit** 15 s → up to 180 s. Full list in CHANGELOG.md. The Windows program **Quick Answer Desktop 0.3.0** is a separate release (`desktop-v0.3.0`).

**Compatibility:** Manifest V3; Microsoft Edge and Google Chrome on Windows. The bridge needs Node.js and a signed-in Codex CLI and/or Claude Code; it listens on 127.0.0.1 only. The offline model needs a few GB of disk space; it uses a GPU through Vulkan if there is one, otherwise the CPU.

**Installation:** Extract `QuickAnswer-Extension-1.9.0.zip`, open `edge://extensions` or `chrome://extensions`, enable Developer mode, **Load unpacked** → `edge-quick-answer`. When updating, copy the files over the existing folder and reload the extension; do not remove it, or saved keys may be lost. Restart the bridge after updating: run `edge-quick-answer/companion/STOP_LUNA.vbs`, then `START_LUNA_HIDDEN.vbs`. Offline model (optional): `powershell -ExecutionPolicy Bypass -File edge-quick-answer/companion/get-local-models.ps1`.

**Limitations:** Smart models are slower and use your subscriptions faster. The offline model is clearly weaker than the cloud models; no accuracy comparison is published. Answers can be wrong — check them yourself. Provider availability and quotas are not guaranteed. Questions and images go to the selected provider (not for the offline model). No original-code license has been selected.

**Checksums:** Verify the attached SHA256SUMS.txt. Static checks and mocked tests passed; the author uses the extension in Edge and Chrome.

## Русский

**Изменения:** Quick Answer 1.9.0. **Умные модели через локальный мост:** «ChatGPT умный» (gpt-6.3-astra, effort high), GPT Sol, GPT Terra, Claude Sonnet и Claude Opus. Порядок в АВТО: Groq → Gemini → ChatGPT → Claude Haiku → ChatGPT умный → Claude Opus → локальная Qwen; Sol, Terra и Sonnet — только если выбраны явно. **Необязательная офлайн-модель:** Qwen3-VL 4B через llama.cpp `llama-server`; `companion/get-local-models.ps1` скачивает её (SHA-256 проверяется) в `companion/local/` (в ZIP не входит); мост запускает её скрыто на 127.0.0.1:8766 при первом обращении, по одной модели, и останавливает после 15 минут простоя. Она медленнее и слабее облачных — запасной вариант без интернета. **Лимит времени** 15 с → до 180 с. Полный список — в CHANGELOG.md. Программа для Windows **Quick Answer Desktop 0.3.0** вышла отдельным релизом (`desktop-v0.3.0`).

**Совместимость:** Manifest V3; Microsoft Edge и Google Chrome под Windows. Мосту нужны Node.js и вход в Codex CLI и/или Claude Code; он слушает только 127.0.0.1. Офлайн-модели нужно несколько ГБ на диске; она использует видеокарту через Vulkan, если она есть, иначе процессор.

**Установка:** Распакуйте `QuickAnswer-Extension-1.9.0.zip`, откройте `edge://extensions` или `chrome://extensions`, включите режим разработчика, **Загрузить распакованное** → `edge-quick-answer`. При обновлении копируйте файлы поверх старой папки и перезагрузите расширение, не удаляя его, иначе сохранённые ключи могут пропасть. После обновления перезапустите мост: `edge-quick-answer/companion/STOP_LUNA.vbs`, затем `START_LUNA_HIDDEN.vbs`. Офлайн-модель (по желанию): `powershell -ExecutionPolicy Bypass -File edge-quick-answer/companion/get-local-models.ps1`.

**Ограничения:** Умные модели медленнее и быстрее расходуют подписки. Офлайн-модель заметно слабее облачных; сравнения точности нет. Ответы могут быть неверными — проверяйте сами. Доступность и лимиты провайдеров не гарантируются. Вопросы и снимки уходят выбранному провайдеру (кроме офлайн-модели). Лицензия на собственный код не выбрана.

**Контрольные суммы:** Сверьте вложенный SHA256SUMS.txt. Статические проверки и имитации прошли; автор пользуется расширением в Edge и Chrome.

## Deutsch

**Änderungen:** Quick Answer 1.9.0. **Klügere Modelle über die lokale Bridge:** „ChatGPT schlau“ (gpt-6.3-astra, Effort high), GPT Sol, GPT Terra, Claude Sonnet und Claude Opus. AUTO-Reihenfolge: Groq → Gemini → ChatGPT → Claude Haiku → ChatGPT schlau → Claude Opus → lokales Qwen; Sol, Terra und Sonnet nur bei ausdrücklicher Wahl. **Optionales Offline-Modell:** Qwen3-VL 4B über llama.cpp `llama-server`, von `companion/get-local-models.ps1` (SHA-256 geprüft) nach `companion/local/` geladen (nicht im ZIP); die Bridge startet es beim ersten Gebrauch verborgen auf 127.0.0.1:8766, jeweils ein Modell, und beendet es nach 15 Minuten Leerlauf. Es ist langsamer und schwächer als die Cloud-Modelle — eine Reserve ohne Internet. **Zeitlimit** 15 s → bis 180 s. Alle Änderungen in CHANGELOG.md. Das Windows-Programm **Quick Answer Desktop 0.3.0** erscheint als eigenes Release (`desktop-v0.3.0`).

**Kompatibilität:** Manifest V3; Microsoft Edge und Google Chrome unter Windows. Die Bridge braucht Node.js und ein angemeldetes Codex CLI und/oder Claude Code; sie lauscht nur auf 127.0.0.1. Das Offline-Modell braucht einige GB Speicherplatz; es nutzt eine Grafikkarte über Vulkan, falls vorhanden, sonst die CPU.

**Installation:** `QuickAnswer-Extension-1.9.0.zip` entpacken, `edge://extensions` oder `chrome://extensions` öffnen, Entwicklermodus an, **Entpackte Erweiterung laden** → `edge-quick-answer`. Beim Update die Dateien über den vorhandenen Ordner kopieren und neu laden, nicht entfernen – sonst können gespeicherte Schlüssel verloren gehen. Nach dem Update die Bridge neu starten: `edge-quick-answer/companion/STOP_LUNA.vbs`, dann `START_LUNA_HIDDEN.vbs`. Offline-Modell (optional): `powershell -ExecutionPolicy Bypass -File edge-quick-answer/companion/get-local-models.ps1`.

**Grenzen:** Kluge Modelle sind langsamer und verbrauchen Abos schneller. Das Offline-Modell ist deutlich schwächer als die Cloud-Modelle; ein Genauigkeitsvergleich liegt nicht vor. Antworten können falsch sein – selbst prüfen. Verfügbarkeit und Limits der Anbieter sind nicht garantiert. Fragen und Bilder gehen an den gewählten Anbieter (nicht beim Offline-Modell). Keine Lizenz für den Originalcode gewählt.

**Prüfsummen:** Angehängte SHA256SUMS.txt prüfen. Statische Prüfungen und simulierte Tests bestanden; der Autor nutzt die Erweiterung in Edge und Chrome.
