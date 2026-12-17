# Portable desktop client

`desktop/` holds **Quick Answer Desktop 0.3.0**: C# for .NET Framework 4.8 (part of Windows 10/11), compiled by the `csc.exe` that ships with Windows through `desktop/build.cmd`. One EXE, no installer, no administrator rights, no third-party runtime. Secrets are protected using CurrentUser DPAPI and stored outside the public folder (`%LOCALAPPDATA%\QuickAnswerDesktop`). Its windows and menus are excluded from screen capture with `SetWindowDisplayAffinity`; by default it runs without a tray icon (Ctrl+Shift+0 opens the menu).

The earlier PowerShell/WinForms source preview 0.1 was replaced by it; it stays in the old release `v1.7.8-desktop-0.1-preview`.

Still open: Authenticode signing (needs a certificate) and an installer. Execution on centrally managed school computers cannot be guaranteed: policies may block unsigned EXEs, global keyboard hooks or screen capture.
