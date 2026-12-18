@echo off
cd /d "%~dp0"
dotnet build Api_Nagieva.sln || (pause & exit /b 1)
dotnet Api_Nagieva/bin/Debug/net9.0/Api_Nagieva.dll --demo=true
if errorlevel 1 pause
