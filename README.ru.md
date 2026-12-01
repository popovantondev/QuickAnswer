<!-- ppk-readme:head:start -->
<a href="https://popovantondev.github.io/QuickAnswer/index-ru.html"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/header-ru-dark.af92b6bd.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/header-ru-light.64f5edf3.svg" width="880" alt="Quick Answer — Учебный помощник для Edge, Chrome и Windows. Edge · Chrome · Windows, Выпуск 1.8.4"></picture></a>
<!-- ppk-readme:head:end -->

# Quick Answer

**Русский** · [Deutsch](README.md) · [English](README.en.md)

<!-- ppk-readme:body:start -->
<p>
<a href="https://github.com/popovantondev/QuickAnswer/releases/tag/v1.8.4"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-download-ru-dark.ac4ea463.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-download-ru-light.32c7dfc5.svg" width="120" alt="Скачать"></picture></a>
<a href="https://popovantondev.github.io/QuickAnswer/index-ru.html"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-website-ru-dark.05d60367.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-website-ru-light.6b5748a6.svg" width="92" alt="Сайт"></picture></a>
<a href="https://popovantondev.github.io/QuickAnswer/Guide-ru.html"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-guide-ru-dark.4cac85bd.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-guide-ru-light.ac2d868f.svg" width="161" alt="Руководство"></picture></a>
<a href="https://github.com/popovantondev/QuickAnswer/issues/new"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-bug-ru-dark.f4f157ad.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-bug-ru-light.f5142a78.svg" width="234" alt="Сообщить об ошибке"></picture></a>
</p>

<p><a href="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/assets/screenshots/popup-ru.png"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/preview-ru-dark.187e41dc.webp"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/preview-ru-light.5ba2e830.webp" width="880" alt="Интерфейс программы Quick Answer"></picture></a><br>
<sub><a href="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/assets/screenshots/popup-ru.png">Снимок целиком</a></sub></p>

<picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/divider-dark.187dbbf7.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/divider-light.1cc7ffb8.svg" width="880" alt="Разделитель"></picture>
<!-- ppk-readme:body:end -->

**Quick Answer — учебный помощник для самопроверки и подготовки. Соблюдайте правила своего учебного заведения: использовать его на экзаменах, контрольных работах и оценочных тестах запрещено.**

**Расширение для Edge и Chrome — 1.8.4 (используется автором проекта). Quick Answer Desktop 0.2.0 для Windows — проверено автором на одном ПК.**

*На снимке — интерфейс 1.8.4 с демонстрационными данными; ключи и личные страницы не видны.*

Расширение для Edge и Chrome читает текст или снимок страницы, спрашивает ИИ-модель (Groq → Gemini по своему ключу → ChatGPT → Claude Haiku через локальный мост по подписке) и показывает короткий ответ с обоснованием, которое можно проверить. **Quick Answer Desktop** — небольшая программа для Windows в трее, которая делает то же из любого окна. Ни то, ни другое ничего не нажимает автоматически.

| Расширение Edge / Chrome | Quick Answer Desktop (Windows) |
|---|---|
| Читать видимый текст страницы, снимать вкладку или выделять область страницы | Читать весь текст любого окна, весь экран, выделенный текст или обведённую мышью область |
| Ctrl+Shift+1 / 2 / 3 / 4 (текст / снимок / режим / область) | Ctrl+Shift+1 / 2 / 3 / 4 (текст окна / экран / выделенное / область); в Edge и Chrome уступает клавиши расширению |
| Ключи в профиле браузера, экспорт с паролем | Ключи копируются из расширения при первом запуске и хранятся под DPAPI в `%LOCALAPPDATA%\QuickAnswerDesktop` |
| RU / DE / EN, светлая/тёмная тема | RU / DE / EN, компактное тёмное окно ответа |

## Что нового

### Quick Answer Desktop 0.2.0 — программа для любого окна

<details>
<summary>Окно ответа — снимок (пример данных)</summary>

<img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/assets/screenshots/desktop-answer.png" width="300" alt="Окно ответа Quick Answer Desktop: ответ с обоснованием и цветные плитки Kahoot (пример данных)">

</details>

- **Один EXE, без установки.** Написан на C# для .NET Framework 4.8, который входит в Windows 10/11; права администратора не нужны. Исходники — в [`desktop/`](desktop/), сборка — `desktop/build.cmd`. EXE **не подписан цифровой подписью**, SmartScreen может предупредить.
- **Четыре клавиши в любом окне:** Ctrl+Shift+1 читает весь текст окна, 2 снимает экран, 3 берёт выделенный текст, 4 — область, обведённую мышью.
- **Те же модели:** Groq, Gemini, ChatGPT и Claude Haiku через мост расширения; ⚡ быстрый режим спрашивает всех сразу.
- **Окно ответа** справа сверху, поверх всех, фокус не забирает; ответы Kahoot — цветными плитками. На снимке — примеры из режима `--demo` самой программы.
- **Меню в трее:** модель, режим, язык, настройки, автозапуск. Мост программа запускает сама.

Подробнее — [desktop/README.md](desktop/README.md). Программа заменяет неиспытанное PowerShell-превью «Desktop 0.1», оно остаётся в [старом релизе](https://github.com/popovantondev/QuickAnswer/releases/tag/v1.7.8-desktop-0.1-preview).

### Расширение 1.8.4

- **Мост подключается сам.** Он отдаёт код подключения только расширению из своей же папки; настройки и фоновая часть берут его автоматически. Вставить код руками по-прежнему можно.
- **⚡ Быстрый ответ = все четыре сразу.** Groq, Gemini и мост (ChatGPT + Haiku) стартуют вместе, берётся первый годный ответ, остальные отменяются.
- **АВТО в мосте:** модель сама отличает Kahoot от обычного теста; понятнее ошибка, когда мост не запущен.
- Боковая панель настроек с ровными рамками, спокойнее цвет окна ошибки.

Полный список — в [CHANGELOG.md](CHANGELOG.md).

## Первые шаги

**Edge или Chrome:** Скачайте `QuickAnswer-Extension-1.8.4.zip` из [Releases](https://github.com/popovantondev/QuickAnswer/releases), распакуйте, откройте `edge://extensions` или `chrome://extensions`, включите режим разработчика и нажмите **Загрузить распакованное**. Выберите папку `edge-quick-answer`. Для обновления существующей версии копируйте файлы в ту же папку и нажмите **Перезагрузить**, не удаляя расширение. Ключи хранятся в профиле браузера и не входят в ZIP.

**ChatGPT и Claude Haiku (по желанию):** нужны Node.js и вход по подписке в Codex CLI (`codex login`) и/или Claude Code (`claude /login`). Запустите `companion/START_LUNA_HIDDEN.vbs`; расширение возьмёт код подключения само (если не взяло — вставьте код из `%LOCALAPPDATA%\EdgeQuickAnswer\luna-pairing-token.txt` в настройки). Если Node.js портативный, впишите его папку одной строкой в `companion/node-path.txt`.

Горячие клавиши расширения: `Ctrl+Shift+1` — текст, `Ctrl+Shift+2` — JPEG, `Ctrl+Shift+3` — формат вопроса, `Ctrl+Shift+4` — выделение области.

**Desktop:** Скачайте `QuickAnswerDesktop-0.2.0-windows.zip` из [релиза Desktop](https://github.com/popovantondev/QuickAnswer/releases/tag/desktop-v0.2.0), сверьте SHA-256 с `QuickAnswerDesktop-SHA256SUMS.txt`, распакуйте и запустите `QuickAnswerDesktop.exe` (Windows 10/11, без установки). Появится значок в трее; двойной щелчок — настройки. Для ChatGPT и Claude Haiku держите программу рядом с папкой `edge-quick-answer` (или укажите `bridgeDir` в `%LOCALAPPDATA%\QuickAnswerDesktop\settings.json`). Политика школы или фирмы всё равно может запретить неподписанные программы или глобальный перехват клавиш.

## Руководства и распространение

[Руководство](https://popovantondev.github.io/QuickAnswer/Guide-ru.html) · [Deutsche Anleitung](https://popovantondev.github.io/QuickAnswer/Guide-de.html) · [English guide](https://popovantondev.github.io/QuickAnswer/Guide-en.html) · [Сайт](https://popovantondev.github.io/QuickAnswer/index-ru.html) · [Права и конфиденциальность](docs/RIGHTS.ru.md)

Снимок и текст вопроса отправляются выбранному провайдеру. Не загружайте в публичный репозиторий ключи, токены моста, резервные копии, журналы диагностики и личные снимки. Снимки Desktop остаются в памяти; в его журнале — только события и коды статусов.

## Ограничения

Расширение отвечает только на доступных вкладках и может ошибаться; доступность моделей провайдеров и бесплатных квот не гарантируется. Desktop 0.2.0 автор запускал на одном ПК с Windows 11 (все четыре клавиши в Блокноте, ChatGPT/Haiku через мост, перенос ключей); **не проверено:** Word и Teams, каждый пункт меню трея и окно настроек, автозапуск в настоящей «Автозагрузке», мониторы с разным масштабом. В некоторых программах весь текст окна прочитать не удаётся — тогда нажмите Ctrl+Shift+2 или 4. В Desktop пока нет кэша ответов и клавиши «другая модель».

## Права

Лицензия на собственный код не выбрана; он опубликован для просмотра, подробности — в [RIGHTS.ru.md](docs/RIGHTS.ru.md) ([English](docs/RIGHTS.md) · [Deutsch](docs/RIGHTS.de.md)). Названия ИИ-сервисов используются описательно; их владельцы проект не поддерживают.
