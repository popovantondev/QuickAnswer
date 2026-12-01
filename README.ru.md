<!-- ppk-readme:head:start -->
<a href="https://popovantondev.github.io/QuickAnswer/index-ru.html"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/header-ru-dark.f6668885.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/header-ru-light.1479b0cf.svg" width="880" alt="Quick Answer — Учебный помощник для Edge и Chrome. Edge · Chrome · Windows, Выпуск 1.8.3"></picture></a>
<!-- ppk-readme:head:end -->

# Quick Answer

**Русский** · [Deutsch](README.md) · [English](README.en.md)

<!-- ppk-readme:body:start -->
<p>
<a href="https://github.com/popovantondev/QuickAnswer/releases/tag/v1.8.3"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-download-ru-dark.ac4ea463.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-download-ru-light.32c7dfc5.svg" width="120" alt="Скачать"></picture></a>
<a href="https://popovantondev.github.io/QuickAnswer/index-ru.html"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-website-ru-dark.05d60367.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-website-ru-light.6b5748a6.svg" width="92" alt="Сайт"></picture></a>
<a href="https://popovantondev.github.io/QuickAnswer/Guide-ru.html"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-guide-ru-dark.4cac85bd.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-guide-ru-light.ac2d868f.svg" width="161" alt="Руководство"></picture></a>
<a href="https://github.com/popovantondev/QuickAnswer/issues/new"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-bug-ru-dark.f4f157ad.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-bug-ru-light.f5142a78.svg" width="234" alt="Сообщить об ошибке"></picture></a>
</p>

<p><a href="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/assets/screenshots/popup-ru.png"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/preview-ru-dark.e8074f2e.webp"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/preview-ru-light.d4a2fa72.webp" width="880" alt="Интерфейс программы Quick Answer"></picture></a><br>
<sub><a href="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/assets/screenshots/popup-ru.png">Снимок целиком</a></sub></p>

<picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/divider-dark.187dbbf7.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/divider-light.1cc7ffb8.svg" width="880" alt="Разделитель"></picture>
<!-- ppk-readme:body:end -->

**Quick Answer — учебный помощник для самопроверки и подготовки. Соблюдайте правила своего учебного заведения: использовать его на экзаменах, контрольных работах и оценочных тестах запрещено.**

**Расширение для Edge и Chrome — 1.8.3 (используется автором проекта). ПК-клиент — 0.1 Preview, ещё не проверен в Windows.**

*На снимке — интерфейс 1.8.3 с демонстрационными данными; ключи и личные страницы не видны.*

Расширение для Edge и Chrome читает текст или снимок страницы, спрашивает ИИ-модель (Groq → Gemini по своему ключу → ChatGPT → Claude Haiku через локальный мост по подписке) и показывает короткий ответ с обоснованием, которое можно проверить. Есть и desktop-превью для Windows. Приложение ничего не нажимает автоматически.

| Расширение Edge / Chrome | Windows-превью для ПК |
|---|---|
| Читать видимый текст страницы, снимать вкладку или выделять область страницы | Снимать все мониторы, активное окно приложения или выбранную область экрана |
| Ctrl+Shift+1 / 2 / 3 / 4 | Ctrl+Alt+1 (экран), 2 (окно), 4 (область) |
| Хранение в профиле браузера, экспорт с паролем | Ключи, зашифрованные DPAPI, в `%LOCALAPPDATA%\QuickAnswerDesktop` |
| RU / DE / EN, светлая/тёмная тема | RU / DE / EN, компактный тёмный интерфейс |

## Что нового в 1.8.3

- **Chrome.** Та же папка расширения работает и в Google Chrome; кнопка «Клавиши» открывает страницу клавиш нужного браузера.
- **ChatGPT и Claude Haiku по подписке.** Локальный мост `companion/luna-bridge.js` отправляет вопрос в Codex CLI (ChatGPT) или Claude Code (Haiku) — без API-ключей. Мост запускается без окна: `companion/START_LUNA_HIDDEN.vbs` (ярлык можно положить в `shell:startup`), остановка — `STOP_LUNA.vbs`.
- **⚡ Быстрый ответ.** Галочка в окне и в настройках: ChatGPT и Haiku спрашиваются одновременно, берётся первый ответ (по замеру автора ~1,8 с вместо ~2,5 с). Подписки тратятся вдвое быстрее, поэтому по умолчанию выключено.
- **Сопоставления точнее.** Ответ на задания «соотнеси» сверяется с пунктами выпадающих списков на странице.
- **Интерфейс.** Версия берётся из манифеста, новые надписи переведены на RU/DE/EN, исправлены «кракозябры» в описаниях горячих клавиш.

Полный список — в [CHANGELOG.md](CHANGELOG.md).

## Первые шаги

**Edge или Chrome:** Скачайте `QuickAnswer-Extension-1.8.3.zip` из [Releases](https://github.com/popovantondev/QuickAnswer/releases), распакуйте, откройте `edge://extensions` или `chrome://extensions`, включите режим разработчика и нажмите **Загрузить распакованное**. Выберите папку `edge-quick-answer`. Для обновления существующей версии копируйте файлы в ту же папку и нажмите **Перезагрузить**, не удаляя расширение. Ключи хранятся в профиле браузера и не входят в ZIP.

**ChatGPT и Claude Haiku (по желанию):** нужны Node.js и вход по подписке в Codex CLI (`codex login`) и/или Claude Code (`claude /login`). Запустите `companion/START_LUNA_HIDDEN.vbs`; код подключения из `%LOCALAPPDATA%\EdgeQuickAnswer\luna-pairing-token.txt` вставьте в настройки расширения. Если Node.js портативный, впишите его папку одной строкой в `companion/node-path.txt`.

Горячие клавиши: `Ctrl+Shift+1` — текст, `Ctrl+Shift+2` — JPEG, `Ctrl+Shift+3` — формат вопроса, `Ctrl+Shift+4` — выделение области.

**Desktop (Windows, без администратора):** Распакуйте папку `desktop`, запустите `START_QuickAnswer.cmd`. Используются встроенные PowerShell 5.1, WinForms, .NET. Установка Python или Node.js не требуется. Политика организации может запретить запуск скриптов. Введите ключи Groq / Gemini в кнопке **Ключи API**.

`Ctrl+Alt+1` — экран, `Ctrl+Alt+2` — активное окно (предварительно переключитесь на него), `Ctrl+Alt+4` — область мышью. Файлы изображений не сохраняются. Ключи для ПК шифруются Windows DPAPI и лежат отдельно от папки программы, в `%LOCALAPPDATA%\QuickAnswerDesktop`.

**Пока это исходный Preview, а не проверенный EXE.** На Windows необходимо проверить запуск, доступ к экрану, хоткеи и настоящие ответы. При недоступности сервиса ожидание может выйти за 15 секунд.

## Руководства и распространение

[Руководство](https://popovantondev.github.io/QuickAnswer/Guide-ru.html) · [Deutsche Anleitung](https://popovantondev.github.io/QuickAnswer/Guide-de.html) · [English guide](https://popovantondev.github.io/QuickAnswer/Guide-en.html) · [Сайт](https://popovantondev.github.io/QuickAnswer/index-ru.html) · [Права и конфиденциальность](docs/RIGHTS.ru.md)

Снимок и текст вопроса отправляются выбранному провайдеру. Не загружайте в публичный репозиторий ключи, токены Bridge, резервные копии, журналы диагностики и личные снимки.

## Ограничения

Desktop пока несовместим с вложенным браузерным Bridge из-за проверки Origin. Для оценки desktop используйте Groq/Gemini. Запросы, захват, DPI и хоткеи не проверены. Окно ключей и часть ошибок на английском; RU/DE/EN локализация частичная. Расширение отвечает только на доступных вкладках и может ошибаться; доступность моделей провайдеров и бесплатных квот не гарантируется.

## Права

Лицензия на собственный код не выбрана; он опубликован для просмотра, подробности — в [RIGHTS.ru.md](docs/RIGHTS.ru.md) ([English](docs/RIGHTS.md) · [Deutsch](docs/RIGHTS.de.md)). Названия ИИ-сервисов используются описательно; их владельцы проект не поддерживают.
