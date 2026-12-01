## English

**Changes:** Quick Answer 1.8.3 runs in **Google Chrome** as well as Microsoft Edge. New engines **ChatGPT** (Codex CLI) and **Claude Haiku** (Claude Code) through a local bridge on your own subscription, no API keys. Optional **⚡ Fast answer** asks both at once and takes the first answer. AUTO chain: Groq → Gemini → ChatGPT → Claude Haiku. Matching answers are checked against the page's drop-down entries. Interface fixes: version from the manifest, RU/DE/EN texts for all new options, readable shortcut descriptions. Full list in CHANGELOG.md.

**Compatibility:** Manifest V3; Microsoft Edge and Google Chrome on Windows. The bridge needs Node.js and a signed-in Codex CLI and/or Claude Code; it listens on 127.0.0.1 only.

**Installation:** Extract `QuickAnswer-Extension-1.8.3.zip`, open `edge://extensions` or `chrome://extensions`, enable Developer mode, **Load unpacked** → `edge-quick-answer`. When updating, copy the files over the existing folder and reload the extension; do not remove it, or saved keys may be lost. Bridge: run `edge-quick-answer/companion/START_LUNA_HIDDEN.vbs`, paste the code from `%LOCALAPPDATA%\EdgeQuickAnswer\luna-pairing-token.txt` into Settings.

**Limitations:** Fast answer uses two subscriptions at once. Answers can be wrong — check them yourself. Provider availability and quotas are not guaranteed. Questions and images go to the selected provider. Desktop 0.1 stays an untested source preview in release `v1.7.8-desktop-0.1-preview`. No original-code license has been selected.

**Checksums:** Verify the attached SHA256SUMS.txt. Static checks (150) and mocked tests passed; the author uses the extension in Edge and Chrome.

## Русский

**Изменения:** Quick Answer 1.8.3 работает и в **Google Chrome**, и в Microsoft Edge. Новые модели **ChatGPT** (Codex CLI) и **Claude Haiku** (Claude Code) через локальный мост по вашей подписке, без API-ключей. Необязательный **⚡ Быстрый ответ** спрашивает обе сразу и берёт первый ответ. Цепочка АВТО: Groq → Gemini → ChatGPT → Claude Haiku. Ответы на сопоставление сверяются с пунктами выпадающих списков страницы. Исправления интерфейса: версия из манифеста, переводы RU/DE/EN для новых настроек, читаемые описания горячих клавиш. Полный список — в CHANGELOG.md.

**Совместимость:** Manifest V3; Microsoft Edge и Google Chrome под Windows. Мосту нужны Node.js и вход в Codex CLI и/или Claude Code; он слушает только 127.0.0.1.

**Установка:** Распакуйте `QuickAnswer-Extension-1.8.3.zip`, откройте `edge://extensions` или `chrome://extensions`, включите режим разработчика, **Загрузить распакованное** → `edge-quick-answer`. При обновлении копируйте файлы поверх старой папки и перезагрузите расширение, не удаляя его, иначе сохранённые ключи могут пропасть. Мост: запустите `edge-quick-answer/companion/START_LUNA_HIDDEN.vbs`, код из `%LOCALAPPDATA%\EdgeQuickAnswer\luna-pairing-token.txt` вставьте в настройки.

**Ограничения:** Быстрый ответ тратит две подписки одновременно. Ответы могут быть неверными — проверяйте сами. Доступность и лимиты провайдеров не гарантируются. Вопросы и снимки уходят выбранному провайдеру. Desktop 0.1 остаётся неиспытанными исходниками в релизе `v1.7.8-desktop-0.1-preview`. Лицензия на собственный код не выбрана.

**Контрольные суммы:** Сверьте вложенный SHA256SUMS.txt. Статические проверки (150) и имитации прошли; автор пользуется расширением в Edge и Chrome.

## Deutsch

**Änderungen:** Quick Answer 1.8.3 läuft in **Google Chrome** und Microsoft Edge. Neue Modelle **ChatGPT** (Codex CLI) und **Claude Haiku** (Claude Code) über eine lokale Bridge mit Ihrem eigenen Abo, ohne API-Schlüssel. Optionale **⚡ Schnellantwort** fragt beide gleichzeitig und nimmt die erste Antwort. AUTO-Kette: Groq → Gemini → ChatGPT → Claude Haiku. Antworten auf Zuordnungsaufgaben werden mit den Einträgen der Auswahllisten abgeglichen. Oberfläche: Version aus dem Manifest, RU/DE/EN-Texte für alle neuen Optionen, lesbare Tastenkürzel-Beschreibungen. Alle Änderungen in CHANGELOG.md.

**Kompatibilität:** Manifest V3; Microsoft Edge und Google Chrome unter Windows. Die Bridge braucht Node.js und ein angemeldetes Codex CLI und/oder Claude Code; sie lauscht nur auf 127.0.0.1.

**Installation:** `QuickAnswer-Extension-1.8.3.zip` entpacken, `edge://extensions` oder `chrome://extensions` öffnen, Entwicklermodus an, **Entpackte Erweiterung laden** → `edge-quick-answer`. Beim Update die Dateien über den vorhandenen Ordner kopieren und neu laden, nicht entfernen – sonst können gespeicherte Schlüssel verloren gehen. Bridge: `edge-quick-answer/companion/START_LUNA_HIDDEN.vbs` starten, den Code aus `%LOCALAPPDATA%\EdgeQuickAnswer\luna-pairing-token.txt` in den Einstellungen eintragen.

**Grenzen:** Die Schnellantwort verbraucht zwei Abos gleichzeitig. Antworten können falsch sein – selbst prüfen. Verfügbarkeit und Limits der Anbieter sind nicht garantiert. Fragen und Bilder gehen an den gewählten Anbieter. Desktop 0.1 bleibt ungetesteter Quellcode im Release `v1.7.8-desktop-0.1-preview`. Keine Lizenz für den Originalcode gewählt.

**Prüfsummen:** Angehängte SHA256SUMS.txt prüfen. Statische Prüfungen (150) und simulierte Tests bestanden; der Autor nutzt die Erweiterung in Edge und Chrome.
