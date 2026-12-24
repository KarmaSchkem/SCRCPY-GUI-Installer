@echo off
title Compilation de l'installateur autonome SCRCPY

if not exist "ScrcpyGui.exe" (
    echo [ERREUR] ScrcpyGui.exe doit etre present dans ce dossier.
    pause
    exit /b 1
)

if not exist "admin.manifest" (
    echo [ERREUR] admin.manifest est introuvable.
    pause
    exit /b 1
)

if not exist "scrcpy.ico" (
    echo [ERREUR] scrcpy.ico est introuvable. Convertis scrcpy.png en scrcpy.ico d'abord.
    pause
    exit /b 1
)

set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"

"%CSC%" /nologo /target:winexe /out:ScrcpyInstaller.exe /win32manifest:admin.manifest /win32icon:scrcpy.ico /r:System.IO.Compression.FileSystem.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll /resource:ScrcpyGui.exe,ScrcpyGui.exe Installer.cs

if errorlevel 1 (
    echo [ERREUR] La compilation a echoue.
) else (
    echo [OK] ScrcpyInstaller.exe compile avec l'icone !
)
pause