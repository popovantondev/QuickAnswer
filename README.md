<!-- ppk-readme:head:start -->
<a href="https://popovantondev.github.io/QuickAnswer/index.html"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/header-de-dark.a3ace8ab.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/header-de-light.664ea5a2.svg" width="880" alt="Quick Answer — Lernassistent für Edge, Chrome und Windows. Edge · Chrome · Windows, Release 1.9.0"></picture></a>
<!-- ppk-readme:head:end -->

# Quick Answer

[Русский](README.ru.md) · **Deutsch** · [English](README.en.md)

<!-- ppk-readme:body:start -->
<p>
<a href="https://github.com/popovantondev/QuickAnswer/releases/tag/v1.9.0"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-download-de-dark.9c7857c4.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-download-de-light.7fff30c6.svg" width="171" alt="Herunterladen"></picture></a>
<a href="https://popovantondev.github.io/QuickAnswer/index.html"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-website-de-dark.ddcf64ba.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-website-de-light.64ff632c.svg" width="129" alt="Webseite"></picture></a>
<a href="https://popovantondev.github.io/QuickAnswer/Guide-de.html"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-guide-de-dark.0ab02f09.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-guide-de-light.a8ac155c.svg" width="134" alt="Anleitung"></picture></a>
<a href="https://github.com/popovantondev/QuickAnswer/issues/new"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-bug-de-dark.022c2586.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/btn-bug-de-light.562bafed.svg" width="168" alt="Fehler melden"></picture></a>
</p>

<p><a href="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/assets/screenshots/popup-de.png"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/preview-de-dark.faeb9804.webp"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/preview-de-light.c9f8f9e6.webp" width="880" alt="Oberfläche von Quick Answer"></picture></a><br>
<sub><a href="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/assets/screenshots/popup-de.png">Ganzer Screenshot</a></sub></p>

<picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/divider-dark.187dbbf7.svg"><img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/readme/divider-light.1cc7ffb8.svg" width="880" alt="Trennlinie"></picture>
<!-- ppk-readme:body:end -->

**Quick Answer ist ein Lernassistent für Selbstkontrolle und Prüfungsvorbereitung. Es gelten die Regeln Ihrer Schule oder Hochschule: Der Einsatz in Prüfungen, Klausuren und benoteten Tests ist untersagt.**

**Erweiterung für Edge und Chrome 1.9.0 (beim Projektautor im Einsatz) · Quick Answer Desktop 0.3.0 für Windows (vom Autor auf einem PC ausprobiert)**

*Der Screenshot zeigt die Oberfläche 1.9.0 mit Demodaten; Schlüssel und private Seiten sind nicht zu sehen.*

Die Erweiterung für Edge und Chrome liest Text oder Screenshot einer Seite, fragt ein KI-Modell (Groq → Gemini mit eigenem Schlüssel → ChatGPT → Claude Haiku über eine lokale Bridge per Abo; danach das schlauere ChatGPT und Claude Opus sowie ein optionales lokales Modell ohne Internet) und zeigt eine kurze Antwort mit Begründung zum Nachprüfen. **Quick Answer Desktop** ist ein kleines Windows-Programm, das dasselbe aus jedem Fenster tut. Keines von beiden klickt Antworten automatisch an.

| Erweiterung Edge / Chrome | Quick Answer Desktop (Windows) |
|---|---|
| Sichtbaren Seitentext lesen, Tab als Screenshot erfassen oder einen Seitenbereich markieren | Gesamten Text eines beliebigen Fensters lesen, ganzen Bildschirm, markierten Text oder einen selbst gezogenen Bereich |
| Strg+Umschalt+1 / 2 / 3 / 4 (Text / Screenshot / Modus / Bereich) | Strg+Umschalt+1 / 2 / 3 / 4 (Fenstertext / Bildschirm / Markierung / Bereich); in Edge und Chrome überlässt es die Tasten der Erweiterung |
| Speicherung im Browserprofil, Export mit Passwort | Schlüssel beim ersten Start aus der Erweiterung übernommen, mit DPAPI in `%LOCALAPPDATA%\QuickAnswerDesktop` |
| RU / DE / EN, hell/dunkel | RU / DE / EN, kompaktes dunkles Antwortfenster, unsichtbar für Screenshots und Bildschirmfreigabe |

## Neu

### Quick Answer Desktop 0.3.0 — ein Programm für jedes Fenster

<details>
<summary>Antwortfenster — Screenshot (Beispieldaten)</summary>

<img src="https://raw.githubusercontent.com/popovantondev/QuickAnswer/main/docs/assets/screenshots/desktop-answer.png" width="300" alt="Antwortfenster von Quick Answer Desktop: Antwort mit Begründung und Kahoot-Farbkacheln (Beispieldaten)">

</details>

- **Eine EXE, keine Installation.** Geschrieben in C# für das .NET Framework 4.8, das zu Windows 10/11 gehört; keine Administratorrechte. Quelltext in [`desktop/`](desktop/), gebaut mit `desktop/build.cmd`. Die EXE ist **nicht code-signiert**, SmartScreen kann warnen.
- **Vier Tasten in jedem Fenster:** Strg+Umschalt+1 liest den gesamten Fenstertext, 2 erfasst den Bildschirm, 3 nimmt den markierten Text, 4 lässt Sie einen Bereich ziehen.
- **Dieselben Modelle:** Groq, Gemini, ChatGPT und Claude Haiku über die Bridge der Erweiterung; ⚡ Schnellmodus fragt alle gleichzeitig.
- **Antwortfenster** oben rechts, immer im Vordergrund, ohne Fokus; Kahoot-Antworten als Farbkacheln. Der Screenshot zeigt Beispieldaten aus dem `--demo`-Modus des Programms.
- **Menü im Infobereich:** Modell, Modus, Sprache, Einstellungen, Autostart. Das Programm startet die Bridge selbst.
- **Unsichtbar für Screenshots.** Antwortfenster, Bereichsauswahl, Einstellungen und Menü werden aus Screenshots, Aufnahmen und Bildschirmfreigabe ausgenommen (`SetWindowDisplayAffinity`, Windows 10 ab Version 2004). Keine Windows-Sprechblasen mehr: Meldungen erscheinen im eigenen Fenster; das Einstellungsfenster hat keine Schaltfläche in der Taskleiste.
- **Standardmäßig ohne Symbol im Infobereich.** **Strg+Umschalt+0** öffnet das Menü am Mauszeiger, auch in Edge und Chrome; der Menüpunkt „Ohne Tray-Symbol“ blendet das Symbol wieder ein. Beim Start zeigt eine kurze Meldung die Tasten.
- **Schlauere Modelle:** ChatGPT schlau, GPT Sol, GPT Terra, Claude Sonnet, Claude Opus und das optionale lokale Qwen3-VL — im Menü wählbar; AUTO probiert sie nach den schnellen. Zeitlimit bis 180 Sekunden. `QuickAnswerDesktop.exe --selftest out.txt [--image shot.png] <Modell-IDs…>` prüft Modelle ohne Fenster.

Einzelheiten: [desktop/README.md](desktop/README.md). Es ersetzt die ungetestete PowerShell-Vorschau „Desktop 0.1“, die in ihrem [alten Release](https://github.com/popovantondev/QuickAnswer/releases/tag/v1.7.8-desktop-0.1-preview) bleibt.

### Erweiterung 1.9.0

- **Schlauere Modelle über die Bridge.** „ChatGPT schlau“ (gpt-6.3-astra, Effort high), GPT Sol (gpt-6.2-sol), GPT Terra (gpt-6.1-terra), Claude Sonnet und Claude Opus. AUTO: Groq → Gemini → ChatGPT → Claude Haiku → ChatGPT schlau → Claude Opus → lokales Qwen; Sol, Terra und Sonnet nur bei ausdrücklicher Wahl.
- **Optionales Offline-Modell.** Qwen3-VL 4B über llama.cpp `llama-server`, geladen von `companion/get-local-models.ps1` (SHA-256 geprüft) nach `companion/local/` (nicht im ZIP). Die Bridge startet es beim ersten Gebrauch verborgen auf 127.0.0.1:8766, hält nur ein Modell und beendet es nach 15 Minuten Leerlauf. Langsamer und schwächer als die Cloud-Modelle — eine Reserve ohne Internet.
- **Längeres Zeitlimit:** 15 s → bis 180 s, weil kluge Modelle lange nachdenken (Bridge-Limit 170 s).

Alle Änderungen: [CHANGELOG.md](CHANGELOG.md).

## Erste Schritte

**Edge oder Chrome:** Laden Sie `QuickAnswer-Extension-1.9.0.zip` aus den [Releases](https://github.com/popovantondev/QuickAnswer/releases) herunter, entpacken Sie es, öffnen Sie `edge://extensions` oder `chrome://extensions`, aktivieren Sie den Entwicklermodus und wählen Sie **Entpackte Erweiterung laden** → `edge-quick-answer`. Bei einem Update kopieren Sie die neuen Dateien über den vorhandenen entpackten Ordner und laden dieselbe Erweiterung neu. **Entfernen Sie die Erweiterung nicht**: Eine neue Erweiterungs-ID kann den Zugriff auf die Daten des bisherigen Browserprofils kosten.

**ChatGPT und Claude Haiku (optional):** Node.js und die Anmeldung per Abo in Codex CLI (`codex login`) und/oder Claude Code (`claude /login`). Starten Sie `companion/START_LUNA_HIDDEN.vbs`; die Erweiterung übernimmt den Verbindungscode selbst (falls nicht, tragen Sie den Code aus `%LOCALAPPDATA%\EdgeQuickAnswer\luna-pairing-token.txt` in den Einstellungen ein). Bei portablem Node.js den Ordner als eine Zeile in `companion/node-path.txt` eintragen. Die klügeren Modelle und das optionale Offline-Modell nutzen dieselbe Bridge; für das Offline-Modell einmal `powershell -ExecutionPolicy Bypass -File companion/get-local-models.ps1` ausführen (Download von einigen GB) und die Bridge neu starten.

**Desktop:** Laden Sie `QuickAnswerDesktop-0.3.0-windows.zip` aus dem [Desktop-Release](https://github.com/popovantondev/QuickAnswer/releases/tag/desktop-v0.3.0), vergleichen Sie die SHA-256-Summe mit `QuickAnswerDesktop-SHA256SUMS.txt`, entpacken Sie es und starten Sie `QuickAnswerDesktop.exe` (Windows 10/11, ohne Installer). Standardmäßig gibt es kein Symbol im Infobereich: Strg+Umschalt+0 öffnet das Menü am Mauszeiger (Einstellungen, Modell, „Ohne Tray-Symbol“ blendet das Symbol wieder ein). Für ChatGPT und Claude Haiku lassen Sie das Programm neben dem Ordner `edge-quick-answer` liegen (oder setzen `bridgeDir` in `%LOCALAPPDATA%\QuickAnswerDesktop\settings.json`). Eine Schul- oder Firmenrichtlinie kann unsignierte Programme oder globale Tastaturhaken dennoch sperren.

## Anleitung und Verteilung

[Deutsche Anleitung](https://popovantondev.github.io/QuickAnswer/Guide-de.html) · [English guide](https://popovantondev.github.io/QuickAnswer/Guide-en.html) · [Руководство](https://popovantondev.github.io/QuickAnswer/Guide-ru.html) · [Website](https://popovantondev.github.io/QuickAnswer/index.html) · [Rechte und Datenschutz](docs/RIGHTS.de.md)

Lokal gespeicherte Schlüssel gelangen nie in das Repository. Screenshots und ausgelesene Fragen **werden bei der Anfrage an den gewählten Anbieter gesendet**. Halten Sie API-Schlüssel und passwortgeschützte Sicherungen aus der Versionsverwaltung heraus. Desktop-Screenshots bleiben im Arbeitsspeicher; das Protokoll enthält nur Ereignisse und Statuscodes. Für ChatGPT und Claude Haiku muss die lokale Bridge laufen und Codex CLI bzw. Claude Code mit Ihrem Abo angemeldet sein; die Bridge lauscht nur auf 127.0.0.1.

## Grenzen

Die Erweiterung antwortet nur auf zugänglichen Tabs, kann Antworten falsch erkennen und kann die Verfügbarkeit von Anbieter-Modellen oder kostenlosen Kontingenten nicht garantieren. Desktop 0.3.0 wurde vom Autor auf einem einzigen Windows-11-PC ausprobiert (alle vier Tasten im Editor, ChatGPT/Haiku über die Bridge, Schlüsselübernahme); **nicht getestet:** Word und Teams, jeder Menüpunkt und der Einstellungsdialog, Autostart im echten Autostart-Ordner, Monitore mit unterschiedlicher Skalierung. Das Lesen des gesamten Fenstertexts kann in manchen Programmen scheitern — dann Strg+Umschalt+2 oder 4 drücken. Das Ausblenden aus Screenshots nutzt die Windows-Einstellung „Display Affinity“ und wurde auf einem PC mit einer einfachen Bildschirmkopie geprüft, nicht mit jedem Aufnahme- oder Konferenzprogramm; manche Capture-Werkzeuge ignorieren sie womöglich. Ein Genauigkeitsvergleich der klugen und lokalen Modelle liegt nicht vor: Sie sind langsamer als die schnellen, und das lokale Qwen3-VL 4B ist deutlich schwächer als die Cloud-Modelle. Desktop hat noch keinen Antwort-Cache und keine Taste „anderes Modell“.

## Rechte

Für den ursprünglichen Quelltext wurde keine Lizenz gewählt; er ist zur Einsicht veröffentlicht. Einzelheiten stehen in [RIGHTS.de.md](docs/RIGHTS.de.md) ([English](docs/RIGHTS.md) · [Русский](docs/RIGHTS.ru.md)). Namen von KI-Diensten werden beschreibend verwendet; das Projekt wird von deren Betreibern nicht unterstützt.
