@echo off
rem Stops the running copy, rebuilds CloseAll.exe and starts it again.
cd /d "%~dp0"
if exist CloseAll.exe (
  "%~dp0CloseAll.exe" --quit
  ping -n 4 127.0.0.1 >nul
)
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /optimize+ /out:CloseAll.exe CloseAll.cs
if errorlevel 1 (
  if not "%1"=="nostart" pause
  exit /b 1
)
if not "%1"=="nostart" start "" "%~dp0CloseAll.exe"
