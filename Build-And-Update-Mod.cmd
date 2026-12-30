@echo off
setlocal DisableDelayedExpansion
title Wicked Tools - Build and update Mods\WickedTools.dll
pushd "%~dp0" || (
    echo Cannot open the WickedTools project folder.
    pause
    exit /b 1
)
set "log=Build-And-Update-Mod.log"
echo Building Wicked Tools and updating the installed DLL. Keep the game closed.
echo Build log: "%CD%\%log%"
> "%log%" echo Build started %DATE% %TIME%
if errorlevel 1 (
    echo Cannot write the build log. Check the project folder permissions.
    popd
    pause
    exit /b 1
)
"%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe" -NoLogo -NoProfile -File ".\Build-Mod.ps1" -TargetFramework net6.0 -UpdateInstalledCopy >> "%log%" 2>&1
if errorlevel 1 (
    type "%log%"
    echo Update failed. See Build-And-Update-Mod.log in the project folder.
    popd
    pause
    exit /b 1
)
type "%log%"
popd
pause
exit /b 0
