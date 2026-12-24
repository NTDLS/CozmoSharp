@echo off
rem Packs Cozmos.Cockpit and Cozmos.Chat into the folder "Publish", ready to share.
rem Nobody needs to install .NET to use them. Everything that was in "Publish" is replaced.

setlocal
cd /d "%~dp0"

if exist Publish rmdir /s /q Publish
if exist Publish (
    echo The old Publish folder can't be removed. Close the programs that you started from it.
    goto failed
)

call :publish Cozmos.Cockpit || goto failed
call :publish Cozmos.Chat || goto failed

rem Some packages also bring files for programmers and for other processors.
del Publish\*.lib Publish\*.xml
rmdir /s /q Publish\runtimes\win-arm64 Publish\runtimes\win-x86

rem Chat only finds this file if it is next to the program.
move Publish\runtimes\win-x64\native\WebView2Loader.dll Publish\ >nul || goto failed
rmdir Publish\runtimes\win-x64\native

rem Microsoft's Visual C++ files, for speech and for recognizing visitors. Not every PC has them.
rem The part for speech only looks in its own folder, so they are needed in both.
for %%f in (msvcp140 msvcp140_1 vcruntime140 vcruntime140_1 vcomp140) do (
    copy "%SystemRoot%\System32\%%f.dll" Publish\ >nul || goto failed
    copy "%SystemRoot%\System32\%%f.dll" Publish\runtimes\win-x64\ >nul || goto failed
)

copy README.md Publish\ >nul || goto failed
copy THIRD-PARTY-NOTICES.md Publish\ >nul || goto failed

echo.
echo Done. The programs are in %cd%\Publish
pause
exit /b 0

:publish
echo.
echo Building %1...
dotnet publish %1 -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -p:DebugType=none -o Publish
exit /b %errorlevel%

:failed
echo.
echo It didn't work. The reason is above.
pause
exit /b 1
