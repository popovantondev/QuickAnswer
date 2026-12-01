<!-- ppk-readme:head:start -->
<a href="https://popovantondev.github.io/QuickAnswer/index.html"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/header-de-dark.f0790b60.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/header-de-light.835a2119.svg" width="880" alt="Quick Answer — Lernassistent für Edge und Chrome. Edge · Chrome · Windows, Release 1.8.3"></picture></a>
<!-- ppk-readme:head:end -->

# Quick Answer

[Русский](README.ru.md) · **Deutsch** · [English](README.en.md)

<!-- ppk-readme:body:start -->
<p>
<a href="https://github.com/popovantondev/QuickAnswer/releases/tag/v1.8.3"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-download-de-dark.9c7857c4.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-download-de-light.7fff30c6.svg" width="171" alt="Herunterladen"></picture></a>
<a href="https://popovantondev.github.io/QuickAnswer/index.html"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-website-de-dark.ddcf64ba.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-website-de-light.64ff632c.svg" width="129" alt="Webseite"></picture></a>
<a href="https://popovantondev.github.io/QuickAnswer/Guide-de.html"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-guide-de-dark.0ab02f09.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-guide-de-light.a8ac155c.svg" width="134" alt="Anleitung"></picture></a>
<a href="https://github.com/popovantondev/QuickAnswer/issues/new"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-bug-de-dark.022c2586.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-bug-de-light.562bafed.svg" width="168" alt="Fehler melden"></picture></a>
</p>

<p><a href="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/assets/screenshots/popup-de.png"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/preview-de-dark.79318534.webp"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/preview-de-light.b0840754.webp" width="880" alt="Oberfläche von Quick Answer"></picture></a><br>
<sub><a href="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/assets/screenshots/popup-de.png">Ganzer Screenshot</a></sub></p>

<picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/divider-dark.187dbbf7.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/divider-light.1cc7ffb8.svg" width="880" alt="Trennlinie"></picture>
<!-- ppk-readme:body:end -->

**Quick Answer ist ein Lernassistent für Selbstkontrolle und Prüfungsvorbereitung. Es gelten die Regeln Ihrer Schule oder Hochschule: Der Einsatz in Prüfungen, Klausuren und benoteten Tests ist untersagt.**

**Erweiterung für Edge und Chrome 1.8.3 (beim Projektautor im Einsatz) · Desktop 0.1 Source Preview (unter Windows noch nicht getestet)**

*Der Screenshot zeigt die Oberfläche 1.8.3 mit Demodaten; Schlüssel und private Seiten sind nicht zu sehen.*

Die Erweiterung für Edge und Chrome liest Text oder Screenshot einer Seite, fragt ein KI-Modell (Groq → Gemini mit eigenem Schlüssel → ChatGPT → Claude Haiku über eine lokale Bridge per Abo) und zeigt eine kurze Antwort mit Begründung zum Nachprüfen. Zusätzlich gibt es eine Desktop-Vorschau für Windows. Die Anwendung klickt keine Antworten automatisch an.

| Erweiterung Edge / Chrome | Windows-Desktop-Vorschau |
|---|---|
| Sichtbaren Seitentext lesen, Tab als Screenshot erfassen oder einen Seitenbereich markieren | Alle Monitore, aktives Anwendungsfenster oder einen Bildschirmbereich erfassen |
| Ctrl+Shift+1 / 2 / 3 / 4 | Ctrl+Alt+1 (Bildschirm), 2 (Fenster), 4 (Bereich) |
| Speicherung im Browserprofil, Export mit Passwort | Mit DPAPI verschlüsselte Schlüssel in `%LOCALAPPDATA%\QuickAnswerDesktop` |
| RU / DE / EN, hell/dunkel | RU / DE / EN, kompakte dunkle Oberfläche |

## Neu in 1.8.3

- **Chrome.** Derselbe Erweiterungsordner läuft auch in Google Chrome; „Tastenkürzel“ öffnet die Seite des jeweiligen Browsers.
- **ChatGPT und Claude Haiku per Abo.** Die lokale Bridge `companion/luna-bridge.js` schickt die Frage an Codex CLI (ChatGPT) oder Claude Code (Haiku) – ohne API-Schlüssel. Start ohne Fenster: `companion/START_LUNA_HIDDEN.vbs` (Verknüpfung in `shell:startup` möglich), Stopp: `STOP_LUNA.vbs`.
- **⚡ Schnellantwort.** Häkchen im Popup und in den Einstellungen: ChatGPT und Haiku werden gleichzeitig gefragt, die erste Antwort zählt (Messung des Autors: ~1,8 s statt ~2,5 s). Verbraucht die Abos doppelt so schnell, daher standardmäßig aus.
- **Genauere Zuordnungen.** Antworten auf Zuordnungsaufgaben werden mit den Einträgen der Auswahllisten auf der Seite abgeglichen.
- **Oberfläche.** Die Version kommt aus dem Manifest, neue Texte auf RU/DE/EN, kaputte Zeichen in den Tastenkürzel-Beschreibungen behoben.

Alle Änderungen: [CHANGELOG.md](CHANGELOG.md).

## Erste Schritte

**Edge oder Chrome:** Laden Sie `QuickAnswer-Extension-1.8.3.zip` aus den [Releases](https://github.com/popovantondev/QuickAnswer/releases) herunter, entpacken Sie es, öffnen Sie `edge://extensions` oder `chrome://extensions`, aktivieren Sie den Entwicklermodus und wählen Sie **Entpackte Erweiterung laden** → `edge-quick-answer`. Bei einem Update kopieren Sie die neuen Dateien über den vorhandenen entpackten Ordner und laden dieselbe Erweiterung neu. **Entfernen Sie die Erweiterung nicht**: Eine neue Erweiterungs-ID kann den Zugriff auf die Daten des bisherigen Browserprofils kosten.

**ChatGPT und Claude Haiku (optional):** Node.js und die Anmeldung per Abo in Codex CLI (`codex login`) und/oder Claude Code (`claude /login`). Starten Sie `companion/START_LUNA_HIDDEN.vbs` und tragen Sie den Verbindungscode aus `%LOCALAPPDATA%\EdgeQuickAnswer\luna-pairing-token.txt` in den Einstellungen ein. Bei portablem Node.js den Ordner als eine Zeile in `companion/node-path.txt` eintragen.

**Desktop:** Entpacken Sie `QuickAnswer-Desktop-0.1-SourcePreview.zip` und starten Sie `START_QuickAnswer.cmd` unter Windows 10/11. Es nutzt das vorhandene Windows PowerShell 5.1, WinForms und .NET; weder Installer noch Administratorrechte sind nötig. Eine Organisationsrichtlinie kann Skripte oder Bildschirmaufnahmen trotzdem sperren. Tragen Sie Groq-/Gemini-Schlüssel über **API-Schlüssel** ein; sie werden per DPAPI für den aktuellen Windows-Benutzer gespeichert. Der Desktop-Client nutzt **andere Tastenkürzel** als die Erweiterung, um Kollisionen zu vermeiden. Für den Fenster-Screenshot fokussieren Sie zuerst das Zielfenster und drücken **Ctrl+Alt+2**.

Der **Desktop-Client ist eine experimentelle Skriptanwendung, keine kompilierte EXE**, und wurde in dieser Build-Umgebung nicht unter Windows gestartet. Die Netzwerklatenz kann bei Anbieter-Timeouts oder Wechsel des Anbieters 15 Sekunden überschreiten; eine Antwortzeit wird nicht zugesagt.

## Anleitung und Verteilung

[Deutsche Anleitung](https://popovantondev.github.io/QuickAnswer/Guide-de.html) · [English guide](https://popovantondev.github.io/QuickAnswer/Guide-en.html) · [Руководство](https://popovantondev.github.io/QuickAnswer/Guide-ru.html) · [Website](https://popovantondev.github.io/QuickAnswer/index.html) · [Rechte und Datenschutz](docs/RIGHTS.de.md)

Lokal gespeicherte Schlüssel gelangen nie in das Repository. Screenshots und ausgelesene Fragen **werden bei der Anfrage an den gewählten Anbieter gesendet**. Halten Sie API-Schlüssel und passwortgeschützte Sicherungen aus der Versionsverwaltung heraus. Desktop-Screenshots liegen im Arbeitsspeicher und werden standardmäßig nicht gespeichert. Für ChatGPT und Claude Haiku muss die lokale Bridge laufen und Codex CLI bzw. Claude Code mit Ihrem Abo angemeldet sein; die Bridge lauscht nur auf 127.0.0.1.

## Grenzen

Die Erweiterung antwortet nur auf zugänglichen Tabs, kann Antworten falsch erkennen und kann die Verfügbarkeit von Anbieter-Modellen oder kostenlosen Kontingenten nicht garantieren. Die Desktop-Vorschau liest weder per OCR noch per DOM automatisch, beantwortet nichts selbstständig, bedient keine anderen Anwendungen und ist unter Windows noch nicht getestet. Die mitgelieferte Desktop-Bridge ist derzeit nicht mit der Browser-Bridge kompatibel (Origin-Prüfung); nutzen Sie für die Desktop-Vorschau Groq/Gemini. Der Schlüsseldialog und einzelne Fehlermeldungen der Desktop-Vorschau sind englisch; RU/DE/EN sind dort teilweise lokalisiert.

## Rechte

Für den ursprünglichen Quelltext wurde keine Lizenz gewählt; er ist zur Einsicht veröffentlicht. Einzelheiten stehen in [RIGHTS.de.md](docs/RIGHTS.de.md) ([English](docs/RIGHTS.md) · [Русский](docs/RIGHTS.ru.md)). Namen von KI-Diensten werden beschreibend verwendet; das Projekt wird von deren Betreibern nicht unterstützt.
