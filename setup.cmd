@echo off
setlocal
pushd "%~dp0" || exit /b 1
powershell.exe -NoLogo -NoProfile -ExecutionPolicy Bypass -File ".\apps\windows\setup.ps1" %*
set "result=%errorlevel%"
popd
if "%~1"=="" pause
exit /b %result%
