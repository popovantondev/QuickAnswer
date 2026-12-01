@echo off
rem Builds Quick Answer Desktop into ONE file: QuickAnswerDesktop.exe. No installation, no admin rights.
rem Needs only .NET Framework 4.8 (built into Windows 11): the compiler csc.exe from Windows itself.
setlocal
cd /d "%~dp0"
set "FW=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319"
set "GAC=%WINDIR%\Microsoft.NET\assembly\GAC_MSIL"
set "UIA1=%GAC%\UIAutomationClient\v4.0_4.0.0.0__31bf3856ad364e35\UIAutomationClient.dll"
set "UIA2=%GAC%\UIAutomationTypes\v4.0_4.0.0.0__31bf3856ad364e35\UIAutomationTypes.dll"
set "HTTP=%GAC%\System.Net.Http\v4.0_4.0.0.0__b03f5f7f11d50a3a\System.Net.Http.dll"
rem Optional argument: another output path (for trial builds while the main exe is running).
set "OUT=%~1"
if "%OUT%"=="" set "OUT=QuickAnswerDesktop.exe"
if exist "%OUT%" del "%OUT%"
if not exist "%~dp1" if not "%~1"=="" mkdir "%~dp1"
"%FW%\csc.exe" /nologo /target:winexe /platform:anycpu /optimize+ /codepage:65001 /out:"%OUT%" ^
  /win32icon:app.ico /win32manifest:app.manifest ^
  /r:System.dll /r:System.Core.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:System.Security.dll /r:Microsoft.VisualBasic.dll ^
  /r:"%FW%\System.Web.Extensions.dll" /r:"%HTTP%" /r:"%UIA1%" /r:"%UIA2%" ^
  src\*.cs
if errorlevel 1 (
  echo.
  echo === BUILD FAILED ===
  exit /b 1
)
echo.
echo Done: %OUT%
endlocal
