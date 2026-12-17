"""Build the Quick Answer website (docs/) on the shared kit (docs/assets/kit).

Writes docs/index.html (German), index-en.html, index-ru.html, the redirect index-de.html
and Guide-{de,en,ru}.html. The look (Orange Pulse) lives in docs/assets/site.css; the
header, search, theme switch and footer come from the kit. Version and links come from
public-release.json. Run from the repository root:  python tools/build_site.py
Check without writing:                                python tools/build_site.py --check
"""
from pathlib import Path
from html import escape as e
import json
import sys

import site_images

ROOT = Path(__file__).resolve().parents[1]
DOCS = ROOT / 'docs'
LANGS = ('ru', 'de', 'en')
SITE = 'https://popovantondev.github.io/'
PROFILE = SITE + 'popovantondev/'
GITHUB = 'https://github.com/popovantondev/QuickAnswer'
LANDING = {'de': 'index.html', 'en': 'index-en.html', 'ru': 'index-ru.html'}
GUIDE = {l: 'Guide-%s.html' % l for l in LANGS}
CATALOG = {l: PROFILE + LANDING[l] for l in LANGS}
STACK = 'C# · JavaScript'
RELEASE_TAG = 'v1.9.0'
RELEASE_PAGE = GITHUB + '/releases'
EDGE_ZIP = GITHUB + '/releases/download/' + RELEASE_TAG + '/QuickAnswer-Extension-1.9.0.zip'
# Quick Answer Desktop has its own release; the old PowerShell Desktop 0.1 preview stays in v1.7.8-desktop-0.1-preview.
DESKTOP_TAG = 'desktop-v0.3.0'
DESKTOP_ZIP = GITHUB + '/releases/download/' + DESKTOP_TAG + '/QuickAnswerDesktop-0.3.0-windows.zip'
CSS_REV = 'd1'

# Interface strings of the site chrome.
UI = {
    'de': dict(skip='Zum Inhalt', nav='Hauptnavigation', all='Alle Programme', search='Suchen', kbd='Strg K',
               search_label='Programme durchsuchen', theme='Farbschema wechseln', legal='Rechtliches', new='NEU',
               pill='Version {v} ist da', more='Was ist neu →', rights='Rechte'),
    'en': dict(skip='Skip to content', nav='Main navigation', all='All programs', search='Search', kbd='Ctrl K',
               search_label='Search programs', theme='Switch colour scheme', legal='Legal', new='NEW',
               pill='Version {v} is out', more="What's new →", rights='Rights'),
    'ru': dict(skip='К содержимому', nav='Основная навигация', all='Все программы', search='Поиск', kbd='Ctrl K',
               search_label='Поиск по программам', theme='Сменить тему', legal='Правовая информация', new='НОВОЕ',
               pill='Вышла версия {v}', more='Что нового →', rights='Права'),
}

# Page texts. The rules paragraph (`rules`) is always the first paragraph under the heading.
TXT = {
    'de': dict(
        title='Quick Answer — Lernassistent für Edge, Chrome und Windows',
        h1a='Quick Answer —', h1b='Lernassistent in Edge, Chrome und Windows',
        desc='Quick Answer ist ein Lernassistent für Selbstkontrolle und Prüfungsvorbereitung in Microsoft Edge, Google Chrome und als Windows-Programm.',
        rules='Quick Answer ist ein Lernassistent für Selbstkontrolle und Prüfungsvorbereitung. Es gelten die Regeln Ihrer Schule oder Hochschule: Der Einsatz in Prüfungen, Klausuren und benoteten Tests ist untersagt.',
        lead='Die Browser-Erweiterung liest Text oder Screenshot einer Seite, fragt ein KI-Modell – mit eigenem Schlüssel (Groq, Gemini) oder über Ihr ChatGPT- bzw. Claude-Abo – und zeigt eine kurze Antwort mit Begründung zum Nachprüfen. Das Windows-Programm Quick Answer Desktop macht dasselbe in jedem Fenster. Nichts wird automatisch angeklickt.',
        status='Browser-Erweiterung', platform='Edge · Chrome · Windows',
        download='Erweiterung herunterladen', source='Quellcode', guide='Anleitung', desktop='Windows-Programm',
        req_title='Vor dem Start', req='Microsoft Edge oder Google Chrome und eigene Groq- oder Gemini-Schlüssel. Für ChatGPT und Claude Haiku: die lokale Bridge mit Node.js, Codex CLI bzw. Claude Code und Ihrem Abo. Desktop: Windows 10/11 mit .NET Framework 4.8, ohne Installation. Fragen und Bilder gehen an den gewählten Anbieter.',
        shot_alt='Popup von Quick Answer 1.9.0 (Demo-Oberfläche ohne Schlüssel)',
        caption='Demo-Oberfläche 1.9.0 ohne Schlüssel oder private Seiten, gerendert mit simulierten Browser-APIs.',
        browser='Edge / Chrome · Quick Answer',
        bento='Was drin steckt', bento_sub='Installation, Funktionen, Datenschutz, Prüfung.',
        inst='Installation', inst_sub='Wie in der Anleitung: ZIP laden, entpacken, im Browser einbinden.',
        term=[('ps', '1  ZIP aus den Releases laden und ganz entpacken'),
              ('ps', '2  edge:// bzw. chrome://extensions, Entwicklermodus an'),
              ('ps', '3  „Entpackte Erweiterung laden“ → Ordner edge-quick-answer'),
              ('ok', '✓ Quick Answer erscheint im Browser'),
              ('dim', '   Strg+Umschalt+1 Text · 2 Screenshot · 4 Bereich')],
        feat='Funktionen',
        chips=['Seitentext lesen', 'Screenshot (JPEG)', 'Bereich markieren', 'Anderes Fenster', 'Kurzantwort mit Begründung', 'Modell-Kette mit Fallback', 'Schnellantwort: alle vier Modelle parallel', 'Bridge verbindet sich selbst', 'Kluge Modelle (Sol, Terra, Opus)', 'Optionales Offline-Modell', 'Windows-Programm, unsichtbar für Screenshots', 'Schlüssel-Export mit Passwort', 'Diagnose'],
        data_title='Ihre Daten und Verbindung',
        data_text='Fragen und Bilder gehen an den gewählten KI-Anbieter. Groq und Gemini brauchen eigene Schlüssel; ChatGPT und Claude Haiku laufen über eine lokale Bridge mit Ihrem Abo. Erweiterung und Programm sammeln keine Statistik; das Programm speichert Schlüssel mit Windows DPAPI. Optional läuft ein lokales Modell (Qwen3-VL 4B) auf Ihrem PC ohne Internet; dann verlassen Frage und Bild den Rechner nicht.',
        data_chips=['Groq', 'Gemini', 'ChatGPT (Bridge)', 'Claude Haiku (Bridge)', 'Lokal (optional)'],
        checked='Geprüft',
        checks=['Mehr als 130 automatische Prüfungen in GitHub Actions (Manifest, Oberfläche, Sprachen RU/DE/EN)',
                'Schlüssel-Export, Antwortzuordnung und simulierter Ablauf werden im CI geprüft',
                'Veröffentlichte Dateien werden auf Schlüssel und private Pfade durchsucht',
                'SHA-256-Prüfsummen im Release (SHA256SUMS.txt)',
                'Version 1.9.0 und Desktop 0.3.0 mit Änderungsprotokoll'],
        status_title='Browser-Erweiterung und Windows-Programm', status_sub='Zwei Programme mit unterschiedlichem Prüfstand.',
        edge_title='Browser-Erweiterung 1.9.0', edge_text='Als entpackte Erweiterung in Edge und Chrome ladbar und beim Projektautor im Einsatz. Tests mit allen Anbietern und Schulseiten wurden nicht durchgeführt.',
        desk_title='Quick Answer Desktop 0.3.0 — Windows-Programm',
        desk_text='Beantwortet Testfragen aus jedem Fenster, mit denselben Modellen und Schlüsseln wie die Erweiterung: Strg+Umschalt+1 liest den Fenstertext, 2 den Bildschirm, 3 den markierten Text, 4 einen mit der Maus gezogenen Bereich. In Edge und Chrome überlässt es die Tasten der Erweiterung. Antwortfenster, Bereichsauswahl, Einstellungen und Menü sind für Screenshots, Aufnahmen und Bildschirmfreigabe unsichtbar (Windows 10 ab Version 2004); ohne Symbol im Infobereich, das Menü öffnet Strg+Umschalt+0. Eine EXE, keine Installation, keine Administratorrechte; Windows 10/11 mit .NET Framework 4.8. Die Schlüssel der Erweiterung werden beim ersten Start übernommen und mit DPAPI gespeichert. Fragen und Bilder gehen an den gewählten Anbieter.',
        desk_strong='Auf einem PC vom Autor getestet; Word, Teams und Mehrmonitor-Setups ungeprüft; die EXE ist nicht code-signiert (SmartScreen kann warnen).', desk_dl='Desktop herunterladen (ZIP)', desk_alt='Antwortfenster von Quick Answer Desktop: Antwort mit Begründung und Kahoot-Farbkacheln (Beispieldaten)',
        flow_title='So funktioniert es', flow=['Frage erfassen: Text, Screenshot oder Bereich', 'Der Anbieter antwortet kurz, mit Begründung', 'Sie prüfen die Antwort selbst'],
        start_title='Erste Schritte', start_text='Die Anleitung führt in sechs Schritten von der Installation bis zu Schlüsseln, Diagnose und dem Windows-Programm.',
        # guide
        g_title='Quick Answer — Anleitung', g_h1='Anleitung', g_toc='Dokumentation', g_home='← Zur Programmseite', g_dl='Alle Downloads (Releases)',
        g_start='Loslegen →',
        steps=[('Installation', 'Laden Sie das ZIP aus den Releases herunter und entpacken Sie den vollständigen Ordner. Öffnen Sie edge://extensions oder chrome://extensions, aktivieren Sie den Entwicklermodus und wählen Sie „Entpackte Erweiterung laden“. Wählen Sie den Ordner edge-quick-answer. Entfernen Sie die Erweiterung bei Updates nicht, sondern laden Sie sie neu: Eine neue Erweiterungs-ID kann den Zugriff auf gespeicherte Schlüssel kosten.'),
               ('Schnellstart', 'Ctrl+Shift+1 liest den Text, Ctrl+Shift+2 erstellt ein JPEG, Ctrl+Shift+4 wählt einen Bereich. Ctrl+Shift+3 wechselt das Frageformat. Für andere Fenster gibt es die Bildschirmfreigabe des Browsers.'),
               ('Frageformate', 'AUTO versucht das Format zu erkennen. Bei Mehrfachauswahl zeigt Quick Answer Nummern und eine kurze Begründung, bei Aufgaben mit reiner Farbauswahl nur die Farbe. Prüfen Sie jede Antwort selbst.'),
               ('Modelle und Schlüssel', 'Hinterlegen Sie Ihre Groq- und Gemini-Schlüssel in den Einstellungen. Bei bestimmten Fehlern versucht die Erweiterung den nächsten Schlüssel oder Anbieter. ChatGPT und Claude Haiku laufen über die lokale Bridge (companion/START_LUNA_HIDDEN.vbs; Node.js mit Codex CLI bzw. Claude Code, angemeldet mit Ihrem Abo). Tragen Sie den Verbindungscode aus %LOCALAPPDATA%\\EdgeQuickAnswer\\luna-pairing-token.txt in den Einstellungen ein. „⚡ Schnellantwort“ fragt ChatGPT und Haiku gleichzeitig und nimmt die erste Antwort; das verbraucht die Abos doppelt so schnell. Klügere Modelle über dieselbe Bridge: „ChatGPT schlau“ (gpt-6.3-astra), GPT Sol, GPT Terra, Claude Sonnet und Claude Opus; sie denken länger (Zeitlimit bis 180 Sekunden). AUTO: Groq → Gemini → ChatGPT → Haiku → ChatGPT schlau → Opus → lokales Qwen; Sol, Terra und Sonnet nur auf ausdrückliche Wahl. Ohne Internet hilft ein optionales lokales Modell: companion/get-local-models.ps1 lädt Qwen3-VL 4B (llama.cpp, SHA-256-geprüft) nach companion/local/; die Bridge startet es bei Bedarf, es ist langsamer und schwächer als die Cloud-Modelle.'),
               ('Diagnose und Grenzen', 'Sehen Sie sich Anfragezahl und Antwortzeit an. Bewahren Sie Schlüssel nur im Browserprofil oder in einem verschlüsselten Backup auf. Fragen und Bilder werden an den ausgewählten Anbieter gesendet. Eine Antwortzeit ist nicht garantiert.'),
               ('Windows-Programm', 'Laden Sie das Desktop-ZIP aus den Releases (Release desktop-v0.3.0), prüfen Sie die SHA-256-Summe, entpacken Sie es und starten Sie QuickAnswerDesktop.exe. Das Programm läuft standardmäßig ohne Symbol im Infobereich: Strg+Umschalt+0 öffnet das Menü am Mauszeiger (Einstellungen, Modell, „Ohne Tray-Symbol“ zum Umschalten); die Schlüssel der Erweiterung werden beim ersten Start übernommen. Strg+Umschalt+1 liest das Fenster, 2 den Bildschirm, 3 den markierten Text, 4 einen Bereich. Die Antwort erscheint oben rechts und verschwindet nach etwa 20 Sekunden. Für ChatGPT und Claude Haiku legen Sie das Programm neben den Ordner edge-quick-answer: Es startet die Bridge selbst.')],
        g_notice='Vorabversion. Prüfen Sie die Antworten des Modells, schützen Sie vertrauliche Daten und beachten Sie die Regeln Ihrer Bildungseinrichtung.',
    ),
    'en': dict(
        title='Quick Answer — study assistant for Edge, Chrome and Windows',
        h1a='Quick Answer —', h1b='Study assistant in Edge, Chrome and Windows',
        desc='Quick Answer is a study assistant for self-checking and exam preparation in Microsoft Edge, Google Chrome and as a Windows program.',
        rules='Quick Answer is a study assistant for self-checking and exam preparation. The rules of your school or university apply: using it in exams, written tests or graded assessments is prohibited.',
        lead='The browser extension reads the text or a screenshot of a page, asks an AI model – with your own key (Groq, Gemini) or through your ChatGPT or Claude subscription – and shows a short answer with a reason you can check. The Windows program Quick Answer Desktop does the same in any window. It never clicks anything automatically.',
        status='Browser extension', platform='Edge · Chrome · Windows',
        download='Download the extension', source='Source code', guide='User guide', desktop='Windows program',
        req_title='Before you start', req='Microsoft Edge or Google Chrome and your own Groq or Gemini keys. For ChatGPT and Claude Haiku: the local bridge with Node.js, Codex CLI or Claude Code and your subscription. Desktop: Windows 10/11 with .NET Framework 4.8, no installation. Questions and images go to the selected provider.',
        shot_alt='Quick Answer 1.9.0 popup (demo interface without keys)',
        caption='Demo interface of 1.9.0 without keys or private pages, rendered with simulated browser APIs.',
        browser='Edge / Chrome · Quick Answer',
        bento="What's inside", bento_sub='Installation, features, privacy, checks.',
        inst='Installation', inst_sub='As in the guide: download the ZIP, extract it, load it in your browser.',
        term=[('ps', '1  Download the ZIP from Releases and extract it fully'),
              ('ps', '2  edge:// or chrome://extensions, Developer mode on'),
              ('ps', '3  “Load unpacked” → folder edge-quick-answer'),
              ('ok', '✓ Quick Answer appears in the browser'),
              ('dim', '   Ctrl+Shift+1 text · 2 screenshot · 4 region')],
        feat='Features',
        chips=['Read page text', 'Screenshot (JPEG)', 'Select a region', 'Another window', 'Short answer with a reason', 'Model chain with fallback', 'Fast answer: all four models in parallel', 'Bridge connects by itself', 'Smart models (Sol, Terra, Opus)', 'Optional offline model', 'Windows program, invisible to screenshots', 'Password-protected key export', 'Diagnostics'],
        data_title='Your data and connection',
        data_text='Questions and images go to the selected AI provider. Groq and Gemini need your own keys; ChatGPT and Claude Haiku run through a local bridge with your subscription. The extension and the program collect no statistics; the program stores keys with Windows DPAPI. An optional local model (Qwen3-VL 4B) runs on your PC without internet; then the question and image do not leave the computer.',
        data_chips=['Groq', 'Gemini', 'ChatGPT (bridge)', 'Claude Haiku (bridge)', 'Local (optional)'],
        checked='Checked',
        checks=['More than 130 automatic checks in GitHub Actions (manifest, interface, RU/DE/EN languages)',
                'Key export, answer mapping and a simulated run are checked in CI',
                'Published files are scanned for keys and private paths',
                'SHA-256 checksums in the release (SHA256SUMS.txt)',
                'Version 1.9.0 and Desktop 0.3.0 with a changelog'],
        status_title='Browser extension and Windows program', status_sub='Two programs with different levels of testing.',
        edge_title='Browser extension 1.9.0', edge_text='Can be loaded as an unpacked extension in Edge and Chrome and is in use by the project author. It has not been tested against every provider and school website.',
        desk_title='Quick Answer Desktop 0.3.0 — Windows program',
        desk_text='Answers test questions from any window with the same models and keys as the extension: Ctrl+Shift+1 reads the text of the window, 2 the screen, 3 the selected text, 4 a region you draw with the mouse. In Edge and Chrome it leaves the keys to the extension. The answer window, region selection, settings and menu are hidden from screenshots, recordings and screen sharing (Windows 10 version 2004 or later); no tray icon by default, Ctrl+Shift+0 opens the menu. One EXE, no installation, no administrator rights; Windows 10/11 with .NET Framework 4.8. The extension’s keys are copied on the first start and stored with DPAPI. Questions and images go to the selected provider.',
        desk_strong='Run by the author on one PC; Word, Teams and multi-monitor setups are untested; the EXE is not code-signed (SmartScreen may warn).', desk_dl='Download Desktop (ZIP)', desk_alt='Answer window of Quick Answer Desktop: an answer with a reason and Kahoot colour tiles (sample data)',
        flow_title='How it works', flow=['Capture the question: text, screenshot or region', 'The provider answers briefly, with a reason', 'You check the answer yourself'],
        start_title='First steps', start_text='The guide takes you in six steps from installation to keys, diagnostics and the Windows program.',
        g_title='Quick Answer — User guide', g_h1='User guide', g_toc='Documentation', g_home='← Program page', g_dl='All downloads (Releases)',
        g_start='Get started →',
        steps=[('Installation', 'Download the ZIP from Releases and extract the whole folder. Open edge://extensions or chrome://extensions, enable Developer mode, choose Load unpacked, and select the edge-quick-answer folder. Do not remove the extension when updating, reload it instead: a new extension ID can lose access to saved keys.'),
               ('Quick launch', 'Ctrl+Shift+1 reads page text, Ctrl+Shift+2 captures JPEG, Ctrl+Shift+4 selects a region, and Ctrl+Shift+3 cycles the question mode. For another window use the browser’s permission-based screen picker.'),
               ('Question formats', 'AUTO attempts to detect the type. For multiple choice, Quick Answer returns numbers and a brief reason; for tasks that only pick a colour it returns just the colour. Always verify the answer yourself.'),
               ('Models and keys', 'Enter your Groq and Gemini keys in Settings. On applicable failures, the extension tries the next available key or provider. ChatGPT and Claude Haiku run through the local bridge (companion/START_LUNA_HIDDEN.vbs; Node.js with Codex CLI or Claude Code, signed in with your subscription). Paste the connection code from %LOCALAPPDATA%\\EdgeQuickAnswer\\luna-pairing-token.txt into Settings. “⚡ Fast answer” asks ChatGPT and Haiku at once and takes the first answer; it uses the subscriptions twice as fast. Smarter models through the same bridge: “ChatGPT smart” (gpt-6.3-astra), GPT Sol, GPT Terra, Claude Sonnet and Claude Opus; they think longer (time limit up to 180 seconds). AUTO: Groq → Gemini → ChatGPT → Haiku → ChatGPT smart → Opus → local Qwen; Sol, Terra and Sonnet only when picked explicitly. Without internet an optional local model helps: companion/get-local-models.ps1 downloads Qwen3-VL 4B (llama.cpp, SHA-256 checked) into companion/local/; the bridge starts it on demand, and it is slower and weaker than the cloud models.'),
               ('Diagnostics and limitations', 'Watch request counts and response time. Keep keys in your browser profile or a password-encrypted backup. Text and screenshots are sent to the chosen provider; latency cannot be guaranteed.'),
               ('Windows program', 'Download the Desktop ZIP from Releases (release desktop-v0.3.0), check the SHA-256, extract it and run QuickAnswerDesktop.exe. By default it runs without a tray icon: Ctrl+Shift+0 opens the menu at the cursor (settings, model, “No tray icon” to switch); the extension’s keys are taken on the first start. Ctrl+Shift+1 reads the window, 2 the screen, 3 the selected text, 4 a region. The answer opens top right and closes after about 20 seconds. For ChatGPT and Claude Haiku put the program next to the edge-quick-answer folder: it starts the bridge itself.')],
        g_notice='Preview release. Verify model responses, protect confidential content, and follow the rules of your school or university.',
    ),
    'ru': dict(
        title='Quick Answer — учебный помощник для Edge, Chrome и Windows',
        h1a='Quick Answer —', h1b='Учебный помощник в Edge, Chrome и Windows',
        desc='Quick Answer — учебный помощник для самопроверки и подготовки в Microsoft Edge, Google Chrome и как программа для Windows.',
        rules='Quick Answer — учебный помощник для самопроверки и подготовки. Соблюдайте правила своего учебного заведения: использовать его на экзаменах, контрольных работах и оценочных тестах запрещено.',
        lead='Расширение для браузера читает текст или снимок страницы, спрашивает ИИ-модель — по своему ключу (Groq, Gemini) или через вашу подписку ChatGPT или Claude — и показывает короткий ответ с обоснованием, которое можно проверить. Программа для Windows Quick Answer Desktop делает то же в любом окне. Ничего не нажимается автоматически.',
        status='Расширение для браузера', platform='Edge · Chrome · Windows',
        download='Скачать расширение', source='Исходный код', guide='Руководство', desktop='Программа для Windows',
        req_title='Перед запуском', req='Microsoft Edge или Google Chrome и собственные ключи Groq или Gemini. Для ChatGPT и Claude Haiku — локальный мост с Node.js, Codex CLI или Claude Code и вашей подпиской. Desktop: Windows 10/11 с .NET Framework 4.8, без установки. Вопросы и снимки отправляются выбранному провайдеру.',
        shot_alt='Окно Quick Answer 1.9.0 (демонстрационный интерфейс без ключей)',
        caption='Демонстрационный интерфейс версии 1.9.0 без ключей и личных страниц, рендер с имитацией API браузера.',
        browser='Edge / Chrome · Quick Answer',
        bento='Что внутри', bento_sub='Установка, функции, данные, проверка.',
        inst='Установка', inst_sub='Как в руководстве: скачать ZIP, распаковать, подключить в браузере.',
        term=[('ps', '1  Скачать ZIP из Releases и распаковать целиком'),
              ('ps', '2  edge:// или chrome://extensions, режим разработчика'),
              ('ps', '3  «Загрузить распакованное» → папка edge-quick-answer'),
              ('ok', '✓ Quick Answer появляется в браузере'),
              ('dim', '   Ctrl+Shift+1 текст · 2 снимок · 4 область')],
        feat='Функции',
        chips=['Текст страницы', 'Снимок (JPEG)', 'Выделение области', 'Другое окно', 'Краткий ответ с обоснованием', 'Цепочка моделей с резервом', 'Быстрый ответ: все четыре модели сразу', 'Мост подключается сам', 'Умные модели (Sol, Terra, Opus)', 'Необязательная офлайн-модель', 'Программа для Windows, невидимая для скриншотов', 'Экспорт ключей с паролем', 'Диагностика'],
        data_title='Ваши данные и соединение',
        data_text='Вопросы и снимки отправляются выбранному ИИ-провайдеру. Для Groq и Gemini нужны собственные ключи; ChatGPT и Claude Haiku работают через локальный мост по вашей подписке. Расширение и программа не собирают статистику; программа хранит ключи под Windows DPAPI. Необязательная локальная модель (Qwen3-VL 4B) работает на вашем ПК без интернета; тогда вопрос и снимок не покидают компьютер.',
        data_chips=['Groq', 'Gemini', 'ChatGPT (мост)', 'Claude Haiku (мост)', 'Локально (по желанию)'],
        checked='Проверено',
        checks=['Более 130 автоматических проверок в GitHub Actions (манифест, интерфейс, языки RU/DE/EN)',
                'Экспорт ключей, сопоставление ответов и имитация работы проверяются в CI',
                'Опубликованные файлы проверяются на ключи и личные пути',
                'Контрольные суммы SHA-256 в релизе (SHA256SUMS.txt)',
                'Версия 1.9.0 и Desktop 0.3.0 с журналом изменений'],
        status_title='Расширение для браузера и программа для Windows', status_sub='Две программы с разной степенью проверки.',
        edge_title='Расширение 1.9.0', edge_text='Загружается как распакованное расширение в Edge и Chrome и используется автором проекта. С каждым провайдером и школьным сайтом не проверялось.',
        desk_title='Quick Answer Desktop 0.3.0 — программа для Windows',
        desk_text='Отвечает на вопросы теста из любого окна, с теми же моделями и ключами, что у расширения: Ctrl+Shift+1 читает текст окна, 2 — экран, 3 — выделенный текст, 4 — область, обведённую мышью. В Edge и Chrome уступает клавиши расширению. Окно ответа, выбор области, настройки и меню скрыты от скриншотов, записи и показа экрана (Windows 10 версии 2004 и новее); по умолчанию без значка в трее, меню открывает Ctrl+Shift+0. Один EXE, без установки и прав администратора; Windows 10/11 с .NET Framework 4.8. Ключи расширения копируются при первом запуске и хранятся под DPAPI. Вопросы и снимки отправляются выбранному провайдеру.',
        desk_strong='Проверено автором на одном ПК; Word, Teams и несколько мониторов не проверялись; EXE не подписан цифровой подписью (SmartScreen может предупредить).', desk_dl='Скачать Desktop (ZIP)', desk_alt='Окно ответа Quick Answer Desktop: ответ с обоснованием и цветные плитки Kahoot (пример данных)',
        flow_title='Как это работает', flow=['Захватить вопрос: текст, снимок или область', 'Провайдер коротко отвечает и объясняет', 'Вы сами проверяете ответ'],
        start_title='Первые шаги', start_text='Руководство за шесть шагов проведёт от установки до ключей, диагностики и программы для Windows.',
        g_title='Quick Answer — Руководство', g_h1='Руководство', g_toc='Документация', g_home='← На страницу программы', g_dl='Все загрузки (Releases)',
        g_start='Начать работу →',
        steps=[('Установка', 'Скачайте ZIP из Releases, распакуйте всю папку. Откройте edge://extensions или chrome://extensions, включите режим разработчика и нажмите «Загрузить распакованное». Выберите папку edge-quick-answer. При обновлении не удаляйте расширение, а перезагрузите его: новый ID расширения может лишить доступа к сохранённым ключам.'),
               ('Быстрый запуск', 'Нажимайте Ctrl+Shift+1 для текста страницы, Ctrl+Shift+2 для JPEG, Ctrl+Shift+4 для выделения. Ctrl+Shift+3 переключает формат. В другом окне используйте отдельную кнопку захвата с разрешением браузера.'),
               ('Типы вопросов', 'В АВТО расширение пытается определить формат. Для вопросов с выбором выводятся номера ответов и краткое обоснование, для заданий только с выбором цвета — цвет. Каждый ответ проверяйте сами.'),
               ('Модели и ключи', 'В настройках добавьте собственные ключи Groq и Gemini. Последовательное резервирование использует следующий ключ/провайдер при доступных ошибках. ChatGPT и Claude Haiku работают через локальный мост (companion/START_LUNA_HIDDEN.vbs; Node.js с Codex CLI или Claude Code, вход по вашей подписке). Код подключения из %LOCALAPPDATA%\\EdgeQuickAnswer\\luna-pairing-token.txt вставьте в настройки. «⚡ Быстрый ответ» спрашивает ChatGPT и Haiku одновременно и берёт первый ответ; подписки тратятся вдвое быстрее. Умнее модели через тот же мост: «ChatGPT умный» (gpt-6.3-astra), GPT Sol, GPT Terra, Claude Sonnet и Claude Opus; они думают дольше (лимит времени до 180 секунд). АВТО: Groq → Gemini → ChatGPT → Haiku → ChatGPT умный → Opus → локальная Qwen; Sol, Terra и Sonnet — только если выбраны явно. Без интернета выручит необязательная локальная модель: companion/get-local-models.ps1 скачивает Qwen3-VL 4B (llama.cpp, SHA-256 проверяется) в companion/local/; мост запускает её при необходимости, она медленнее и слабее облачных.'),
               ('Диагностика и ограничения', 'Следите за количеством запросов и временем ответа. Сохраняйте ключи только в профиле браузера или в зашифрованной резервной копии. Данные вопросов передаются выбранному провайдеру. Время ответа не гарантируется.'),
               ('Программа для Windows', 'Скачайте ZIP с Desktop из Releases (релиз desktop-v0.3.0), сверьте SHA-256, распакуйте и запустите QuickAnswerDesktop.exe. По умолчанию программа работает без значка в трее: Ctrl+Shift+0 открывает меню у курсора (настройки, модель, «Без значка в трее» — переключатель); ключи расширения берутся при первом запуске. Ctrl+Shift+1 читает окно, 2 — экран, 3 — выделенный текст, 4 — область. Ответ появляется справа сверху и пропадает примерно через 20 секунд. Для ChatGPT и Claude Haiku положите программу рядом с папкой edge-quick-answer: мост она запустит сама.')],
        g_notice='Предварительная версия. Проверяйте ответы модели, не передавайте конфиденциальные материалы и соблюдайте правила своего учебного заведения.',
    ),
}


def load():
    return json.loads((ROOT / 'public-release.json').read_text(encoding='utf-8'))


def kit_version():
    return (DOCS / 'assets/kit/KIT_VERSION').read_text(encoding='utf-8').strip()


def head(lang, title, desc, version, depth=''):
    return ('<meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">'
            '<meta name="color-scheme" content="light dark"><meta name="description" content="%s"><title>%s</title>\n'
            '<link rel="icon" href="assets/app-icon.png">\n'
            '<script src="assets/kit/kit-theme.js"></script>\n'
            '<link rel="stylesheet" href="assets/kit/kit.css?v=%s">\n'
            '<link rel="stylesheet" href="assets/site.css?v=%s-' + CSS_REV + '">\n'
            '<script src="assets/kit/programs.js?v=%s" defer></script>\n'
            '<script src="assets/kit/kit.js?v=%s" defer></script>') % (e(desc), e(title), version, version, version, version)


def header(lang, pages):
    u = UI[lang]
    langs = ''.join('<a href="%s" lang="%s" hreflang="%s"%s>%s</a>' % (
        pages[x], x, x, ' aria-current="page"' if x == lang else '', x.upper()) for x in LANGS)
    return ('<div class="ppk-nav-wrap" id="ppk-nav-wrap">\n<nav class="ppk-nav" aria-label="%s">'
            '<a class="ppk-brand" href="%s"><img src="assets/app-icon.png" alt="" width="34" height="34"><span>Quick Answer</span></a>'
            '<span class="ppk-spacer"></span><a class="ppk-back" href="%s">← %s</a>'
            '<button class="ppk-search-btn" type="button" data-ppk-open-search aria-label="%s"><span>%s</span><kbd>%s</kbd></button>'
            '<div class="ppk-langs">%s</div>'
            '<button class="ppk-icon-btn ppk-theme-btn" type="button" data-ppk-theme aria-label="%s"></button>'
            '<a class="ppk-icon-btn ppk-gh-btn" href="%s" aria-label="GitHub"></a></nav>\n</div>') % (
        u['nav'], LANDING[lang], CATALOG[lang], u['all'], u['search_label'], u['search'], u['kbd'], langs, u['theme'], GITHUB)


def footer(lang, version):
    u = UI[lang]
    return ('<footer class="ppk-footer">\n<span>© 2026 Anton Popov · Quick Answer %s</span>\n'
            '<nav aria-label="%s"><a href="%simpressum.html">Impressum</a><a href="%sdatenschutz.html">Datenschutz</a>'
            '<a href="%s/blob/main/docs/RIGHTS%s.md">%s</a><a href="%s/issues/new">%s</a><a href="%s">GitHub</a></nav>\n</footer>') % (
        version, u['legal'], PROFILE, PROFILE, GITHUB, {'de': '.de', 'ru': '.ru', 'en': ''}[lang], u['rights'],
        GITHUB, {'de': 'Problem melden', 'ru': 'Сообщить об ошибке', 'en': 'Report a problem'}[lang], GITHUB)


def landing(lang, d, version):
    t, u = TXT[lang], UI[lang]
    guide = GUIDE[lang]
    pill = '<a class="ppk-pill" href="%s/blob/main/CHANGELOG.md"><span class="ppk-new">%s</span><span>%s</span> <span class="ppk-more">%s</span></a>' % (
        GITHUB, u['new'], e(u['pill'].format(v=d['version'])), u['more'])
    term = ''.join('<div class="ppk-%s">%s</div>' % (c, e(x)) for c, x in t['term'])
    chips = ''.join('<span>%s</span>' % e(x) for x in t['chips'])
    dchips = ''.join('<span>%s</span>' % e(x) for x in t['data_chips'])
    checks = ''.join('<li>%s</li>' % e(x) for x in t['checks'])
    flow = ''.join('<li>%s</li>' % e(x) for x in t['flow'])
    shot = 'assets/screenshots/popup-%s' % lang
    body = '''<body class="ppk-page">
<a class="ppk-skip" href="#main">%(skip)s</a>
%(header)s
<main class="ppk-shell" id="main">
<section class="ppk-hero"><div>
%(pill)s
<h1>%(h1a)s<br><em>%(h1b)s</em></h1>
<p class="qa-rules">%(rules)s</p>
<p class="ppk-lead">%(lead)s</p>
<span class="ppk-status">%(status)s · %(v)s</span> <span class="ppk-chip">%(platform)s</span>
<div class="ppk-actions"><a class="ppk-btn ppk-btn-primary" href="%(zip)s">%(download)s</a><a class="ppk-btn ppk-btn-gh" href="%(gh)s">%(source)s <span class="ppk-chip"><i class="ppk-dot"></i>%(stack)s</span></a><a class="ppk-btn" href="%(guide)s">%(guide_label)s ↗</a><a class="ppk-btn" href="#desktop-preview">%(desktop)s</a></div>
<p class="ppk-requirements"><strong>%(req_title)s</strong>%(req)s</p>
</div>
<figure class="ppk-preview"><div class="qa-browser-top"><i></i><i></i><i></i><span>%(browser)s</span></div><div class="ppk-stage"><div class="qa-popup"><img class="qa-dark" src="%(shot)s.png" alt="%(alt)s" decoding="async"><img class="qa-light" src="%(shot)s-light.png" alt="%(alt)s" decoding="async"></div></div><figcaption>%(caption)s</figcaption></figure>
</section>
<section class="ppk-bento-section ppk-section ppk-reveal" id="features" aria-labelledby="bento-title">
<h2 id="bento-title">%(bento)s</h2><p class="ppk-sub">%(bento_sub)s</p>
<div class="ppk-bento">
<div class="ppk-tile ppk-wide"><h3>%(inst)s</h3><p>%(inst_sub)s</p><div class="ppk-term" role="group" aria-label="Terminal"><div class="ppk-term-bar"><i></i><i></i><i></i></div><div class="ppk-term-out">%(term)s</div></div></div>
<div class="ppk-tile"><h3>%(data_title)s</h3><p>%(data_text)s</p><div class="ppk-chips">%(dchips)s</div></div>
<div class="ppk-tile"><h3>%(feat)s</h3><div class="ppk-chips">%(chips)s</div></div>
<div class="ppk-tile ppk-wide"><h3>%(checked)s</h3><ul class="ppk-checks">%(checks)s</ul></div>
</div>
</section>
<section class="ppk-section ppk-process ppk-reveal" aria-labelledby="process-title"><h2 id="process-title">%(flow_title)s</h2><ol class="ppk-flow">%(flow)s</ol></section>
<section class="ppk-section ppk-reveal" id="desktop-preview" aria-labelledby="status-title"><h2 id="status-title">%(status_title)s</h2><p class="ppk-sub">%(status_sub)s</p>
<div class="qa-status"><article class="qa-card"><h3>%(edge_title)s</h3><p>%(edge_text)s</p><div class="ppk-actions"><a class="ppk-btn ppk-btn-primary" href="%(zip)s">%(download)s</a></div></article>
<article class="qa-card qa-card-warn"><h3>%(desk_title)s</h3><p>%(desk_text)s</p><img class="qa-desk-shot" src="assets/screenshots/desktop-answer.png" alt="%(desk_alt)s" loading="lazy" decoding="async"><p><strong>%(desk_strong)s</strong></p><div class="ppk-actions"><a class="ppk-btn" href="%(dzip)s">%(desk_dl)s</a></div></article></div></section>
<section class="ppk-section ppk-reveal"><div class="qa-start"><div><h2>%(start_title)s</h2><p>%(start_text)s</p></div><div class="ppk-actions"><a class="ppk-btn ppk-btn-primary" href="%(guide)s">%(guide_label)s →</a></div></div></section>
</main>
%(footer)s
</body>''' % dict(
        skip=u['skip'], header=header(lang, LANDING), pill=pill, h1a=e(t['h1a']), h1b=e(t['h1b']), rules=e(t['rules']),
        lead=e(t['lead']), status=e(t['status']), v=e(d['version']), platform=e(t['platform']), zip=EDGE_ZIP,
        download=e(t['download']), gh=GITHUB, source=e(t['source']), stack=STACK, guide=guide, guide_label=e(t['guide']),
        desktop=e(t['desktop']), req_title=e(t['req_title']), req=e(t['req']), browser=e(t['browser']), shot=shot,
        alt=e(t['shot_alt']), caption=e(t['caption']), bento=e(t['bento']), bento_sub=e(t['bento_sub']), inst=e(t['inst']),
        inst_sub=e(t['inst_sub']), term=term, data_title=e(t['data_title']), data_text=e(t['data_text']), dchips=dchips,
        feat=e(t['feat']), chips=chips, checked=e(t['checked']), checks=checks, flow_title=e(t['flow_title']), flow=flow,
        status_title=e(t['status_title']), status_sub=e(t['status_sub']), edge_title=e(t['edge_title']),
        edge_text=e(t['edge_text']), desk_title=e(t['desk_title']), desk_text=e(t['desk_text']),
        desk_strong=e(t['desk_strong']), dzip=DESKTOP_ZIP, desk_dl=e(t['desk_dl']), desk_alt=e(t['desk_alt']), start_title=e(t['start_title']),
        start_text=e(t['start_text']), footer=footer(lang, d['version']))
    return '<!doctype html>\n<html lang="%s"><head>%s\n</head>\n%s\n</html>\n' % (
        lang, head(lang, t['title'], t['desc'], version), body)


def guide(lang, d, version):
    t, u = TXT[lang], UI[lang]
    toc = ''.join('<a href="#step-%d">%d · %s</a>' % (i, i, e(s[0])) for i, s in enumerate(t['steps'], 1))
    steps = ''.join('<section class="qa-step" id="step-%d"><span class="qa-step-no">%02d</span><h2>%s</h2><p>%s</p></section>' % (
        i, i, e(s[0]), e(s[1])) for i, s in enumerate(t['steps'], 1))
    body = '''<body class="ppk-page">
<a class="ppk-skip" href="#main">%(skip)s</a>
%(header)s
<main class="ppk-shell qa-guide" id="main">
<p class="qa-guide-home"><a class="ppk-btn" href="%(home)s">%(home_label)s</a></p>
<header class="qa-guide-head"><p class="qa-kicker">Windows 11 · Edge / Chrome · %(v)s</p>
<h1>%(h1a)s<br><em>%(h1b)s</em></h1>
<p class="qa-rules">%(rules)s</p>
<div class="ppk-actions"><a class="ppk-btn ppk-btn-primary" href="#step-1">%(start)s</a><a class="ppk-btn" href="%(zip_page)s">%(dl)s</a></div></header>
<div class="qa-guide-layout"><aside class="qa-toc" aria-label="%(toc_title)s"><h2>%(toc_title)s</h2>%(toc)s</aside>
<div class="qa-steps">%(steps)s<p class="qa-note">%(notice)s</p></div></div>
<section class="ppk-section" id="desktop"><div class="qa-card qa-card-warn"><h2>%(desk_title)s</h2><p>%(desk_text)s</p><img class="qa-desk-shot" src="assets/screenshots/desktop-answer.png" alt="%(desk_alt)s" loading="lazy" decoding="async"><p><strong>%(desk_strong)s</strong></p><div class="ppk-actions"><a class="ppk-btn" href="%(dzip)s">%(desk_dl)s</a></div></div></section>
</main>
%(footer)s
</body>''' % dict(
        skip=u['skip'], header=header(lang, GUIDE), v=e(d['version']), h1a=e(t['h1a']), h1b=e(t['g_h1']), rules=e(t['rules']),
        start=e(t['g_start']), zip_page=RELEASE_PAGE, dl=e(t['g_dl']), home=LANDING[lang], home_label=e(t['g_home']),
        toc_title=e(t['g_toc']), toc=toc, steps=steps, notice=e(t['g_notice']), desk_title=e(t['desk_title']),
        desk_text=e(t['desk_text']), desk_strong=e(t['desk_strong']), desk_alt=e(t['desk_alt']), dzip=DESKTOP_ZIP, desk_dl=e(t['desk_dl']),
        footer=footer(lang, d['version']))
    page = '<!doctype html>\n<html lang="%s"><head>%s\n</head>\n%s\n</html>\n' % (
        lang, head(lang, t['g_title'], t['desc'], version), body)
    # The shared site.css gained the home-link rule: new revision for the guides only.
    return page.replace('assets/site.css?v=%s-%s' % (version, CSS_REV), 'assets/site.css?v=%s-%sg' % (version, CSS_REV))


def redirect():
    """Old address of the German landing page: forwards to index.html, keeps all language links."""
    return ('<!doctype html>\n<html lang="de"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">'
            '<script>location.replace(\'index.html\'+location.hash)</script><meta http-equiv="refresh" content="0; url=index.html"><link rel="canonical" href="%sQuickAnswer/index.html"><meta name="robots" content="noindex">'
            '<title>Quick Answer</title></head>\n<body><p><a href="index.html">Weiter zur deutschen Seite</a> · '
            '<a href="index-en.html" lang="en" hreflang="en">English</a> · <a href="index-ru.html" lang="ru" hreflang="ru">Русский</a></p></body></html>\n') % SITE


def outputs():
    d, version = load(), kit_version()
    out = {LANDING[l]: landing(l, d, version) for l in LANGS}
    out.update({GUIDE[l]: guide(l, d, version) for l in LANGS})
    out['index-de.html'] = redirect()
    return out


def main():
    check = '--check' in sys.argv
    bad = []
    for name, text in outputs().items():
        if name.endswith('.html'):
            text = site_images.optimize_page(text, DOCS, 'QuickAnswer', ROOT, name)
        path = DOCS / name
        data = text.encode('utf-8')
        if check:
            if not path.exists() or path.read_bytes() != data:
                bad.append(name)
        else:
            path.write_bytes(data)
    if check:
        if bad:
            print('Out of date (run python tools/build_site.py): ' + ', '.join(bad))
            return 1
        print('Site pages are up to date.')
    return 0


if __name__ == '__main__':
    sys.exit(main())
