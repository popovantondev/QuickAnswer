# Rechte, Datenschutz und Weitergabe

**Nur dort einsetzen, wo es erlaubt ist.** Quick Answer ist ein Lernassistent für Selbstkontrolle und Prüfungsvorbereitung. Es gelten die Regeln Ihrer Schule oder Hochschule; der Einsatz in Prüfungen, Klausuren und benoteten Tests ist untersagt.

## Rechte und erlaubte Nutzung

Sofern der Projektautor keine separate Lizenz hinzufügt, wird der ursprüngliche Quelltext in diesem Repository ausschließlich zur öffentlichen Einsicht bereitgestellt. Es wird keine Erlaubnis erteilt, den ursprünglichen Quelltext oder geänderte Fassungen zu kopieren, zu ändern, weiterzugeben, unterzulizenzieren oder zu verkaufen. Dies ist kein Open-Source-Projekt.

Der Projektautor erlaubt Einzelpersonen, ein unverändertes veröffentlichtes Release herunterzuladen und persönlich zu nutzen.

Die Nutzungsbedingungen von GitHub können das Anzeigen und Forken auf der Plattform erlauben. Ein Fork gewährt keine zusätzlichen Rechte zur Nutzung dieses Projekts außerhalb dieser Plattformfunktionen.

Das Repository enthält keine JavaScript-Frameworks, Schriften oder Modellgewichte von Dritten. Namen und Marken von Groq, Gemini, ChatGPT, Claude, Qwen, llama.cpp, Microsoft und Kahoot werden beschreibend verwendet und bedeuten keine Billigung. Das optionale Offline-Modell wird nicht mitgeliefert: `companion/get-local-models.ps1` lädt llama.cpp (MIT) und Qwen3-VL 4B (Apache-2.0) nur auf Ihren Aufruf von deren öffentlichen Servern und prüft jede Datei per SHA-256; für diese Dateien gelten deren Lizenzen.

## Daten und Zugangsdaten

Die Edge-Erweiterung speichert Zugangsdaten im lokalen Edge-Profil; im Quellarchiv werden keine Zugangsdaten mitgeliefert. Eine separate verschlüsselte Sicherung kann vom Benutzer exportiert werden; legen Sie sie nicht in der Versionsverwaltung ab. Windows Desktop verschlüsselt einzelne Schlüssel per DPAPI CurrentUser in `%LOCALAPPDATA%\QuickAnswerDesktop\settings.json`; andere Prozesse desselben angemeldeten Benutzers können dennoch darauf zugreifen. Die Anwendung schützt nicht vor einem kompromittierten Windows-Konto. Beim ersten Start kann Windows Desktop Ihre Groq-/Gemini-Schlüssel aus dem Speicher der Erweiterung in Edge oder Chrome übernehmen (nur lesend, einmalig; danach liegen sie nur in der DPAPI-geschützten Datei). Schlüssel und der Verbindungscode der Bridge werden nie ins Protokoll geschrieben. Die Desktop-EXE ist nicht code-signiert.

Zur Beantwortung gesendete Texte und JPEG-Screenshots werden dem gewählten Drittanbieter offengelegt. Das Projekt erhebt keine Statistik und speichert Screenshots standardmäßig nicht. Beachten Sie den Datenschutz und die Regeln Ihrer Schule oder Hochschule.

Übersetzungen: [English](RIGHTS.md) · [Русский](RIGHTS.ru.md)