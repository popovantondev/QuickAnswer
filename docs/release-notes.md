## English

**Changes:** Quick Answer 1.8.4. The local bridge now connects by itself: it hands the connection code only to the extension loaded from its own folder, so nothing has to be pasted. **⚡ Fast answer** now starts Groq, Gemini and the bridge (ChatGPT + Haiku) at the same time; the first usable answer wins. In AUTO the bridge model tells Kahoot from an ordinary test itself; tile numbers become colours; clearer errors when the bridge is not running; calmer error toast and even frames in the settings sidebar. Full list in CHANGELOG.md. The Windows program **Quick Answer Desktop 0.2.0** is a separate release (`desktop-v0.2.0`).

**Compatibility:** Manifest V3; Microsoft Edge and Google Chrome on Windows. The bridge needs Node.js and a signed-in Codex CLI and/or Claude Code; it listens on 127.0.0.1 only.

**Installation:** Extract `QuickAnswer-Extension-1.8.4.zip`, open `edge://extensions` or `chrome://extensions`, enable Developer mode, **Load unpacked** → `edge-quick-answer`. When updating, copy the files over the existing folder and reload the extension; do not remove it, or saved keys may be lost. Bridge: run `edge-quick-answer/companion/START_LUNA_HIDDEN.vbs`; the extension fetches the connection code by itself (manual paste from `%LOCALAPPDATA%\EdgeQuickAnswer\luna-pairing-token.txt` still works).

**Limitations:** Fast answer uses quotas and subscriptions faster. Answers can be wrong — check them yourself. Provider availability and quotas are not guaranteed. Questions and images go to the selected provider. No original-code license has been selected.

**Checksums:** Verify the attached SHA256SUMS.txt. Static checks (150) and mocked tests passed; the author uses the extension in Edge and Chrome.

## Русский

**Изменения:** Quick Answer 1.8.4. Локальный мост теперь подключается сам: код подключения он отдаёт только расширению из своей же папки, вставлять ничего не нужно. **⚡ Быстрый ответ** теперь запускает Groq, Gemini и мост (ChatGPT + Haiku) одновременно; берётся первый годный ответ. В режиме АВТО модель в мосте сама отличает Kahoot от обычного теста; номера плиток превращаются в цвета; понятнее ошибка, когда мост не запущен; спокойнее окно ошибки и ровные рамки в боковой панели настроек. Полный список — в CHANGELOG.md. Программа для Windows **Quick Answer Desktop 0.2.0** вышла отдельным релизом (`desktop-v0.2.0`).

**Совместимость:** Manifest V3; Microsoft Edge и Google Chrome под Windows. Мосту нужны Node.js и вход в Codex CLI и/или Claude Code; он слушает только 127.0.0.1.

**Установка:** Распакуйте `QuickAnswer-Extension-1.8.4.zip`, откройте `edge://extensions` или `chrome://extensions`, включите режим разработчика, **Загрузить распакованное** → `edge-quick-answer`. При обновлении копируйте файлы поверх старой папки и перезагрузите расширение, не удаляя его, иначе сохранённые ключи могут пропасть. Мост: запустите `edge-quick-answer/companion/START_LUNA_HIDDEN.vbs`; расширение берёт код подключения само (вставить вручную код из `%LOCALAPPDATA%\EdgeQuickAnswer\luna-pairing-token.txt` тоже можно).

**Ограничения:** Быстрый ответ быстрее расходует квоты и подписки. Ответы могут быть неверными — проверяйте сами. Доступность и лимиты провайдеров не гарантируются. Вопросы и снимки уходят выбранному провайдеру. Лицензия на собственный код не выбрана.

**Контрольные суммы:** Сверьте вложенный SHA256SUMS.txt. Статические проверки (150) и имитации прошли; автор пользуется расширением в Edge и Chrome.

## Deutsch

**Änderungen:** Quick Answer 1.8.4. Die lokale Bridge verbindet sich jetzt selbst: Sie gibt den Verbindungscode nur an die Erweiterung aus ihrem eigenen Ordner heraus, nichts muss eingefügt werden. **⚡ Schnellantwort** startet jetzt Groq, Gemini und die Bridge (ChatGPT + Haiku) gleichzeitig; die erste brauchbare Antwort zählt. In AUTO unterscheidet das Bridge-Modell Kahoot und normalen Test selbst; Kachelnummern werden zu Farben; klarere Fehlermeldung, wenn die Bridge nicht läuft; ruhigere Fehlermeldung und gleichmäßige Rahmen in der Seitenleiste der Einstellungen. Alle Änderungen in CHANGELOG.md. Das Windows-Programm **Quick Answer Desktop 0.2.0** erscheint als eigenes Release (`desktop-v0.2.0`).

**Kompatibilität:** Manifest V3; Microsoft Edge und Google Chrome unter Windows. Die Bridge braucht Node.js und ein angemeldetes Codex CLI und/oder Claude Code; sie lauscht nur auf 127.0.0.1.

**Installation:** `QuickAnswer-Extension-1.8.4.zip` entpacken, `edge://extensions` oder `chrome://extensions` öffnen, Entwicklermodus an, **Entpackte Erweiterung laden** → `edge-quick-answer`. Beim Update die Dateien über den vorhandenen Ordner kopieren und neu laden, nicht entfernen – sonst können gespeicherte Schlüssel verloren gehen. Bridge: `edge-quick-answer/companion/START_LUNA_HIDDEN.vbs` starten; die Erweiterung holt den Verbindungscode selbst (manuelles Eintragen aus `%LOCALAPPDATA%\EdgeQuickAnswer\luna-pairing-token.txt` geht weiterhin).

**Grenzen:** Die Schnellantwort verbraucht Kontingente und Abos schneller. Antworten können falsch sein – selbst prüfen. Verfügbarkeit und Limits der Anbieter sind nicht garantiert. Fragen und Bilder gehen an den gewählten Anbieter. Keine Lizenz für den Originalcode gewählt.

**Prüfsummen:** Angehängte SHA256SUMS.txt prüfen. Statische Prüfungen (150) und simulierte Tests bestanden; der Autor nutzt die Erweiterung in Edge und Chrome.
