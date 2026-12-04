@echo off
rem Bam doi vao de chay Web API + Web + ung dung quan tri
cd /d "%~dp0"
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0chay-het.ps1"
echo.
pause
