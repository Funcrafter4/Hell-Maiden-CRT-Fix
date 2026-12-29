@echo off
setlocal
title Hell Maiden - 4:3 CRT Patch 1.0
powershell.exe -NoProfile -STA -ExecutionPolicy RemoteSigned -File "%~dp0Menu.ps1"
set "result=%errorlevel%"
echo.
pause
exit /b %result%
