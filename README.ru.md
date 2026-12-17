<!-- ppk-readme:head:start -->
<a href="https://popovantondev.github.io/QuickAnswer/index-ru.html"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/header-ru-dark.4bef75ae.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/header-ru-light.0b2ad4bd.svg" width="880" alt="Quick Answer — Учебный помощник для Edge, Chrome и Windows. Edge · Chrome · Windows, Выпуск 1.9.0"></picture></a>
<!-- ppk-readme:head:end -->

# Quick Answer

**Русский** · [Deutsch](README.md) · [English](README.en.md)

<!-- ppk-readme:body:start -->
<p>
<a href="https://github.com/popovantondev/QuickAnswer/releases/tag/v1.9.0"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-download-ru-dark.ac4ea463.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-download-ru-light.32c7dfc5.svg" width="120" alt="Скачать"></picture></a>
<a href="https://popovantondev.github.io/QuickAnswer/index-ru.html"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-website-ru-dark.05d60367.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-website-ru-light.6b5748a6.svg" width="92" alt="Сайт"></picture></a>
<a href="https://popovantondev.github.io/QuickAnswer/Guide-ru.html"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-guide-ru-dark.4cac85bd.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-guide-ru-light.ac2d868f.svg" width="161" alt="Руководство"></picture></a>
<a href="https://github.com/popovantondev/QuickAnswer/issues/new"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-bug-ru-dark.f4f157ad.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-bug-ru-light.f5142a78.svg" width="234" alt="Сообщить об ошибке"></picture></a>
</p>

<p><a href="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/assets/screenshots/popup-ru.png"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/preview-ru-dark.b87c06d7.webp"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/preview-ru-light.d2560b62.webp" width="880" alt="Интерфейс программы Quick Answer"></picture></a><br>
<sub><a href="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/assets/screenshots/popup-ru.png">Снимок целиком</a></sub></p>

<picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/divider-dark.187dbbf7.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/divider-light.1cc7ffb8.svg" width="880" alt="Разделитель"></picture>
<!-- ppk-readme:body:end -->

**Quick Answer — учебный помощник для самопроверки и подготовки. Соблюдайте правила своего учебного заведения: использовать его на экзаменах, контрольных работах и оценочных тестах запрещено.**

**Расширение для Edge и Chrome — 1.9.0 (используется автором проекта). Quick Answer Desktop 0.3.0 для Windows — проверено автором на одном ПК.**

*На снимке — интерфейс 1.9.0 с демонстрационными данными; ключи и личные страницы не видны.*

Расширение для Edge и Chrome читает текст или снимок страницы, спрашивает ИИ-модель (Groq → Gemini по своему ключу → ChatGPT → Claude Haiku через локальный мост по подписке; затем более умные ChatGPT и Claude Opus и необязательная локальная модель без интернета) и показывает короткий ответ с обоснованием, которое можно проверить. **Quick Answer Desktop** — небольшая программа для Windows, которая делает то же из любого окна. Ни то, ни другое ничего не нажимает автоматически.

| Расширение Edge / Chrome | Quick Answer Desktop (Windows) |
|---|---|
| Читать видимый текст страницы, снимать вкладку или выделять область страницы | Читать весь текст любого окна, весь экран, выделенный текст или обведённую мышью область |
| Ctrl+Shift+1 / 2 / 3 / 4 (текст / снимок / режим / область) | Ctrl+Shift+1 / 2 / 3 / 4 (текст окна / экран / выделенное / область); в Edge и Chrome уступает клавиши расширению |
| Ключи в профиле браузера, экспорт с паролем | Ключи копируются из расширения при первом запуске и хранятся под DPAPI в `%LOCALAPPDATA%\QuickAnswerDesktop` |
| RU / DE / EN, светлая/тёмная тема | RU / DE / EN, компактное тёмное окно ответа, не видно на скриншотах и в показе экрана |

## Что нового

### Quick Answer Desktop 0.3.0 — программа для любого окна

<details>
<summary>Окно ответа — снимок (пример данных)</summary>

<img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/assets/screenshots/desktop-answer.png" width="300" alt="Окно ответа Quick Answer Desktop: ответ с обоснованием и цветные плитки Kahoot (пример данных)">

</details>

- **Один EXE, без установки.** Написан на C# для .NET Framework 4.8, который входит в Windows 10/11; права администратора не нужны. Исходники — в [`desktop/`](desktop/), сборка — `desktop/build.cmd`. EXE **не подписан цифровой подписью**, SmartScreen может предупредить.
- **Четыре клавиши в любом окне:** Ctrl+Shift+1 читает весь текст окна, 2 снимает экран, 3 берёт выделенный текст, 4 — область, обведённую мышью.
- **Те же модели:** Groq, Gemini, ChatGPT и Claude Haiku через мост расширения; ⚡ быстрый режим спрашивает всех сразу.
- **Окно ответа** справа сверху, поверх всех, фокус не забирает; ответы Kahoot — цветными плитками. На снимке — примеры из режима `--demo` самой программы.
- **Меню в трее:** модель, режим, язык, настройки, автозапуск. Мост программа запускает сама.
- **Не видно на скриншотах.** Окно ответа, выбор области, настройки и меню исключены из скриншотов, записи и показа экрана (`SetWindowDisplayAffinity`, Windows 10 версии 2004 и новее). Всплывающих уведомлений Windows больше нет: сообщения — в собственном окне; у окна настроек нет кнопки в панели задач.
- **По умолчанию без значка в трее.** **Ctrl+Shift+0** открывает меню у курсора, в том числе в Edge и Chrome; пункт «Без значка в трее» возвращает значок. При запуске короткое сообщение напоминает клавиши.
- **Умные модели:** ChatGPT умный, GPT Sol, GPT Terra, Claude Sonnet, Claude Opus и необязательная локальная Qwen3-VL — выбираются в меню; АВТО пробует их после быстрых. Лимит времени — до 180 секунд. `QuickAnswerDesktop.exe --selftest out.txt [--image shot.png] <id моделей…>` проверяет модели без окон.

Подробнее — [desktop/README.md](desktop/README.md). Программа заменяет неиспытанное PowerShell-превью «Desktop 0.1», оно остаётся в [старом релизе](https://github.com/popovantondev/QuickAnswer/releases/tag/v1.7.8-desktop-0.1-preview).

### Расширение 1.9.0

- **Умные модели через мост.** «ChatGPT умный» (gpt-6.3-astra, effort high), GPT Sol (gpt-6.2-sol), GPT Terra (gpt-6.1-terra), Claude Sonnet и Claude Opus. АВТО: Groq → Gemini → ChatGPT → Claude Haiku → ChatGPT умный → Claude Opus → локальная Qwen; Sol, Terra и Sonnet — только если выбраны явно.
- **Необязательная офлайн-модель.** Qwen3-VL 4B через llama.cpp `llama-server`; `companion/get-local-models.ps1` скачивает её (SHA-256 проверяется) в `companion/local/` (в ZIP не входит). Мост запускает её скрыто на 127.0.0.1:8766 при первом обращении, держит одну модель за раз и останавливает после 15 минут простоя. Медленнее и слабее облачных — запасной вариант без интернета.
- **Дольше лимит времени:** 15 с → до 180 с, потому что умные модели думают долго (лимит моста — 170 с).

Полный список — в [CHANGELOG.md](CHANGELOG.md).

## Первые шаги

**Edge или Chrome:** Скачайте `QuickAnswer-Extension-1.9.0.zip` из [Releases](https://github.com/popovantondev/QuickAnswer/releases), распакуйте, откройте `edge://extensions` или `chrome://extensions`, включите режим разработчика и нажмите **Загрузить распакованное**. Выберите папку `edge-quick-answer`. Для обновления существующей версии копируйте файлы в ту же папку и нажмите **Перезагрузить**, не удаляя расширение. Ключи хранятся в профиле браузера и не входят в ZIP.

**ChatGPT и Claude Haiku (по желанию):** нужны Node.js и вход по подписке в Codex CLI (`codex login`) и/или Claude Code (`claude /login`). Запустите `companion/START_LUNA_HIDDEN.vbs`; расширение возьмёт код подключения само (если не взяло — вставьте код из `%LOCALAPPDATA%\EdgeQuickAnswer\luna-pairing-token.txt` в настройки). Если Node.js портативный, впишите его папку одной строкой в `companion/node-path.txt`. Умные модели и офлайн-модель работают через тот же мост; для офлайн-модели один раз запустите `powershell -ExecutionPolicy Bypass -File companion/get-local-models.ps1` (загрузка в несколько ГБ) и перезапустите мост.

Горячие клавиши расширения: `Ctrl+Shift+1` — текст, `Ctrl+Shift+2` — JPEG, `Ctrl+Shift+3` — формат вопроса, `Ctrl+Shift+4` — выделение области.

**Desktop:** Скачайте `QuickAnswerDesktop-0.3.0-windows.zip` из [релиза Desktop](https://github.com/popovantondev/QuickAnswer/releases/tag/desktop-v0.3.0), сверьте SHA-256 с `QuickAnswerDesktop-SHA256SUMS.txt`, распакуйте и запустите `QuickAnswerDesktop.exe` (Windows 10/11, без установки). По умолчанию значка в трее нет: Ctrl+Shift+0 открывает меню у курсора (настройки, модель, «Без значка в трее» возвращает значок). Для ChatGPT и Claude Haiku держите программу рядом с папкой `edge-quick-answer` (или укажите `bridgeDir` в `%LOCALAPPDATA%\QuickAnswerDesktop\settings.json`). Политика школы или фирмы всё равно может запретить неподписанные программы или глобальный перехват клавиш.

## Руководства и распространение

[Руководство](https://popovantondev.github.io/QuickAnswer/Guide-ru.html) · [Deutsche Anleitung](https://popovantondev.github.io/QuickAnswer/Guide-de.html) · [English guide](https://popovantondev.github.io/QuickAnswer/Guide-en.html) · [Сайт](https://popovantondev.github.io/QuickAnswer/index-ru.html) · [Права и конфиденциальность](docs/RIGHTS.ru.md)

Снимок и текст вопроса отправляются выбранному провайдеру. Не загружайте в публичный репозиторий ключи, токены моста, резервные копии, журналы диагностики и личные снимки. Снимки Desktop остаются в памяти; в его журнале — только события и коды статусов.

## Ограничения

Расширение отвечает только на доступных вкладках и может ошибаться; доступность моделей провайдеров и бесплатных квот не гарантируется. Desktop 0.3.0 автор запускал на одном ПК с Windows 11 (все четыре клавиши в Блокноте, ChatGPT/Haiku через мост, перенос ключей); **не проверено:** Word и Teams, каждый пункт меню трея и окно настроек, автозапуск в настоящей «Автозагрузке», мониторы с разным масштабом. В некоторых программах весь текст окна прочитать не удаётся — тогда нажмите Ctrl+Shift+2 или 4. Скрытие от скриншотов использует настройку Windows (display affinity) и проверено на одном ПК простым снимком экрана, а не каждой программой записи или конференций; некоторые средства захвата могут её игнорировать. Сравнения точности умных и локальной моделей нет: они медленнее быстрых, а локальная Qwen3-VL 4B заметно слабее облачных. В Desktop пока нет кэша ответов и клавиши «другая модель».

## Права

Лицензия на собственный код не выбрана; он опубликован для просмотра, подробности — в [RIGHTS.ru.md](docs/RIGHTS.ru.md) ([English](docs/RIGHTS.md) · [Deutsch](docs/RIGHTS.de.md)). Названия ИИ-сервисов используются описательно; их владельцы проект не поддерживают.
