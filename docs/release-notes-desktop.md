## English

**Quick Answer Desktop 0.3.0** — a Windows program that answers test questions from any window with the same models and keys as the Quick Answer extension. One `QuickAnswerDesktop.exe`, no installation, no administrator rights.

**Changes:** The answer window, region selection, settings window and menu are hidden from screenshots, recordings and screen sharing (`SetWindowDisplayAffinity`, Windows 10 version 2004 or later); no more Windows balloon notifications (the program's own window is used) and no taskbar button for Settings. The program runs **without a tray icon by default**: **Ctrl+Shift+0** opens the menu at the cursor, also in Edge and Chrome; the menu item “No tray icon” switches the icon on or off. New models through the bridge: ChatGPT smart (gpt-6.3-astra), GPT Sol, GPT Terra, Claude Sonnet, Claude Opus and the optional local Qwen3-VL; AUTO tries them after the fast ones. Time limit up to 180 s. `QuickAnswerDesktop.exe --selftest out.txt [--image shot.png] <model ids…>` checks models without any window.

**Compatibility:** Windows 10/11 with .NET Framework 4.8 (built in); hiding from capture needs Windows 10 version 2004 or later. The EXE is **not code-signed**: SmartScreen may warn, and a school or company policy can block it.

**Installation:** Extract the ZIP and run `QuickAnswerDesktop.exe`; press Ctrl+Shift+0 for the menu and Settings. Keys are copied from the extension on the first start. For ChatGPT, Claude and the offline model keep the program next to the extension folder `edge-quick-answer` (offline model: run `companion/get-local-models.ps1` there once).

**Limitations:** Run by the author on one Windows 11 PC. Hiding from capture was checked with a plain screen copy on that PC, not with every recording or conferencing program; some capture tools may ignore it. Not tested: Word and Teams, every tray-menu item and the settings dialog, autostart in the real Startup folder, monitors with different scaling. No answer cache and no “other model” key yet. Answers can be wrong — check them yourself. Questions and screenshots go to the selected provider (not for the offline model). No original-code license has been selected.

**Checksums:** `QuickAnswerDesktop-SHA256SUMS.txt` lists the SHA-256 of the ZIP and of the EXE inside. Source: `desktop/` in the repository (build with `desktop/build.cmd`).

## Русский

**Quick Answer Desktop 0.3.0** — программа для Windows: отвечает на вопросы теста из любого окна, с теми же моделями и ключами, что у расширения Quick Answer. Один файл `QuickAnswerDesktop.exe`, без установки и прав администратора.

**Изменения:** Окно ответа, выбор области, окно настроек и меню скрыты от скриншотов, записи и показа экрана (`SetWindowDisplayAffinity`, Windows 10 версии 2004 и новее); больше нет всплывающих уведомлений Windows (используется собственное окно программы), у настроек нет кнопки в панели задач. По умолчанию программа работает **без значка в трее**: **Ctrl+Shift+0** открывает меню у курсора, в том числе в Edge и Chrome; пункт «Без значка в трее» включает и выключает значок. Новые модели через мост: ChatGPT умный (gpt-6.3-astra), GPT Sol, GPT Terra, Claude Sonnet, Claude Opus и необязательная локальная Qwen3-VL; АВТО пробует их после быстрых. Лимит времени до 180 с. `QuickAnswerDesktop.exe --selftest out.txt [--image shot.png] <id моделей…>` проверяет модели без окон.

**Совместимость:** Windows 10/11 с .NET Framework 4.8 (встроен); для скрытия от захвата нужна Windows 10 версии 2004 или новее. EXE **не подписан цифровой подписью**: SmartScreen может предупредить, а политика школы или фирмы — запретить запуск.

**Установка:** Распакуйте ZIP и запустите `QuickAnswerDesktop.exe`; Ctrl+Shift+0 — меню и настройки. Ключи берутся из расширения при первом запуске. Для ChatGPT, Claude и офлайн-модели держите программу рядом с папкой расширения `edge-quick-answer` (офлайн-модель: один раз запустите там `companion/get-local-models.ps1`).

**Ограничения:** Автор запускал программу на одном ПК с Windows 11. Скрытие от захвата проверено простым снимком экрана на этом ПК, а не каждой программой записи или конференций; некоторые средства захвата могут его игнорировать. Не проверялись: Word и Teams, каждый пункт меню трея и окно настроек, автозапуск в настоящей «Автозагрузке», мониторы с разным масштабом. Кэша ответов и клавиши «другая модель» пока нет. Ответы могут быть неверными — проверяйте сами. Вопросы и снимки уходят выбранному провайдеру (кроме офлайн-модели). Лицензия на собственный код не выбрана.

**Контрольные суммы:** `QuickAnswerDesktop-SHA256SUMS.txt` содержит SHA-256 ZIP и EXE внутри него. Исходники — папка `desktop/` в репозитории (сборка — `desktop/build.cmd`).

## Deutsch

**Quick Answer Desktop 0.3.0** — ein Windows-Programm, das Testfragen aus jedem Fenster beantwortet, mit denselben Modellen und Schlüsseln wie die Erweiterung Quick Answer. Eine `QuickAnswerDesktop.exe`, keine Installation, keine Administratorrechte.

**Änderungen:** Antwortfenster, Bereichsauswahl, Einstellungsfenster und Menü sind für Screenshots, Aufnahmen und Bildschirmfreigabe unsichtbar (`SetWindowDisplayAffinity`, Windows 10 ab Version 2004); keine Windows-Sprechblasen mehr (stattdessen das eigene Fenster des Programms) und keine Taskleisten-Schaltfläche für die Einstellungen. Das Programm läuft standardmäßig **ohne Symbol im Infobereich**: **Strg+Umschalt+0** öffnet das Menü am Mauszeiger, auch in Edge und Chrome; der Menüpunkt „Ohne Tray-Symbol“ schaltet das Symbol ein oder aus. Neue Modelle über die Bridge: ChatGPT schlau (gpt-6.3-astra), GPT Sol, GPT Terra, Claude Sonnet, Claude Opus und das optionale lokale Qwen3-VL; AUTO probiert sie nach den schnellen. Zeitlimit bis 180 s. `QuickAnswerDesktop.exe --selftest out.txt [--image shot.png] <Modell-IDs…>` prüft Modelle ohne Fenster.

**Kompatibilität:** Windows 10/11 mit .NET Framework 4.8 (eingebaut); das Ausblenden aus Aufnahmen braucht Windows 10 ab Version 2004. Die EXE ist **nicht code-signiert**: SmartScreen kann warnen, Schul- oder Firmenrichtlinien können den Start verbieten.

**Installation:** ZIP entpacken und `QuickAnswerDesktop.exe` starten; Strg+Umschalt+0 öffnet Menü und Einstellungen. Die Schlüssel werden beim ersten Start aus der Erweiterung übernommen. Für ChatGPT, Claude und das Offline-Modell das Programm neben den Erweiterungsordner `edge-quick-answer` legen (Offline-Modell: dort einmal `companion/get-local-models.ps1` ausführen).

**Grenzen:** Vom Autor auf einem Windows-11-PC ausprobiert. Das Ausblenden wurde dort mit einer einfachen Bildschirmkopie geprüft, nicht mit jedem Aufnahme- oder Konferenzprogramm; manche Capture-Werkzeuge ignorieren es womöglich. Nicht getestet: Word und Teams, jeder Menüpunkt und der Einstellungsdialog, Autostart im echten Autostart-Ordner, Monitore mit unterschiedlicher Skalierung. Noch kein Antwort-Cache und keine Taste „anderes Modell“. Antworten können falsch sein – selbst prüfen. Fragen und Screenshots gehen an den gewählten Anbieter (nicht beim Offline-Modell). Keine Lizenz für den Originalcode gewählt.

**Prüfsummen:** `QuickAnswerDesktop-SHA256SUMS.txt` enthält die SHA-256-Summen des ZIP und der EXE darin. Quelltext: `desktop/` im Repository (Build mit `desktop/build.cmd`).
