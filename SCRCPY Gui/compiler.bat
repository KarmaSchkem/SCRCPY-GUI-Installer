@echo off
cd /d "%~dp0"
set CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
if not exist "%CSC%" set CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe
"%CSC%" /nologo /codepage:65001 /target:winexe /win32icon:app.ico /resource:logo.png,logo.png /out:ScrcpyGui.exe /r:System.Windows.Forms.dll /r:System.Drawing.dll ScrcpyGui.cs
if errorlevel 1 (pause & exit /b)
ScrcpyGui.exe
echo Code de sortie : %errorlevel%
pause
