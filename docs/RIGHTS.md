# Rights, privacy and distribution

**Use only where it is allowed.** Quick Answer is a study assistant for self-checking and exam preparation. The rules of your school or university apply; using it in exams, written tests or graded assessments is prohibited.

## Rights and permitted use

Unless a separate license is added by the project author, the original source code in this repository is published for public viewing only. No permission is granted to copy, modify, redistribute, sublicense, or sell this project's original source code or modified versions. This is not an open-source project.

The project author permits individuals to download and run an unmodified published release for personal use.

GitHub's service terms may allow viewing and forking on its platform. A fork does not grant additional permission to use this project outside those platform functions.

The repository bundles no third-party JavaScript frameworks, fonts, or model weights. Names and trademarks of Groq, Gemini, ChatGPT, Claude, Qwen, llama.cpp, Microsoft and Kahoot are descriptive and do not imply endorsement. The optional offline model is not bundled: `companion/get-local-models.ps1` downloads llama.cpp (MIT) and Qwen3-VL 4B (Apache-2.0) from their public hosts only when you run it, and checks every file by SHA-256; the licenses of those files apply to them.

## Data and credentials

The Edge extension stores credentials in the local Edge profile; no credentials are shipped in the source archive. A separate encrypted backup can be exported by the user; do not commit it. Windows Desktop encrypts individual keys using DPAPI CurrentUser into `%LOCALAPPDATA%\QuickAnswerDesktop\settings.json`; other processes running as the same logged-in user may still have access. The application cannot protect against a compromised Windows account. On first start Windows Desktop can copy your Groq/Gemini keys from the extension's storage in Edge or Chrome (read-only, once; the keys are then kept only in the DPAPI-protected file). It never writes keys or the bridge connection code to its log. The Desktop EXE is not code-signed.

Text and JPEG screenshots sent for inference are disclosed to the selected third-party provider. The project does not collect analytics and does not save screenshots by default. Users must respect data privacy and the rules of their school or university.

Translations: [Deutsch](RIGHTS.de.md) · [Русский](RIGHTS.ru.md)