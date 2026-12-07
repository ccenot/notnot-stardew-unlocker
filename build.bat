@echo off
setlocal
set DIR=%~dp0
set CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe

if not exist "%CSC%" (
    echo [!] C# compiler not found. Install .NET Framework 4.7.2 Developer Pack.
    pause
    exit /b 1
)

"%CSC%" /nologo /target:winexe /platform:x64 /optimize+ ^
    /out:"%DIR%NOTNOT-CHEAT-UNLOCKED-STARDEW.exe" ^
    /win32icon:"%DIR%app.ico" ^
    /reference:System.dll ^
    /reference:System.Core.dll ^
    /reference:System.Drawing.dll ^
    /reference:System.Windows.Forms.dll ^
    /reference:"%DIR%lib\Steamworks.NET.dll" ^
    /resource:"%DIR%lib\steam_api64.dll",steam_api64.dll ^
    /resource:"%DIR%lib\Steamworks.NET.dll",Steamworks.NET.dll ^
    "%DIR%src\Program.cs"

if errorlevel 1 (
    echo.
    echo [X] Build failed.
    pause
    exit /b 1
)

echo.
echo [OK] Built NOTNOT-CHEAT-UNLOCKED-STARDEW.exe
pause
