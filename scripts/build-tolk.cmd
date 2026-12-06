@echo off
rem Builds Tolk.dll (x64) from a pinned commit of github.com/dkager/tolk into
rem build\tolk\, with the NVDA controller client and the licenses from the
rem same commit. The x64 line of Tolk's src\Makefile without /D_WITH_JNI and
rem TolkJNI.cpp, so no JDK is needed (plan tool/st-02, D4). /Brepro drops
rem timestamps, so the same compiler gives the same Tolk.dll, byte for byte.
rem
rem Needs, on Windows: Visual Studio Build Tools with the C++ x64 tools
rem (workload Microsoft.VisualStudio.Workload.VCTools), curl and tar (both
rem ship with Windows). Run it from any folder; third_party\tolk\README.md
rem says what to copy from build\tolk\ and how to check it.
setlocal

set TOLK_COMMIT=e5149f0cb6ef9b941673017e0e7b7c409e485fbe

rem cmd can't use a \\wsl.localhost\ folder as current directory; pushd maps it to a drive.
pushd "%~dp0.." || exit /b 1
set OUT=%CD%\build\tolk
set SRC=%OUT%\tolk-%TOLK_COMMIT%

set VSWHERE=%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe
if not exist "%VSWHERE%" (
    echo Visual Studio Build Tools are not installed. See third_party\tolk\README.md.
    goto :fail
)
for /f "usebackq delims=" %%i in (`"%VSWHERE%" -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath`) do set VSINSTALL=%%i
if not defined VSINSTALL (
    echo The Build Tools have no C++ x64 tools. See third_party\tolk\README.md.
    goto :fail
)
call "%VSINSTALL%\VC\Auxiliary\Build\vcvars64.bat" >nul || goto :fail

if exist "%OUT%" rmdir /s /q "%OUT%"
mkdir "%OUT%" || goto :fail
curl -sSfL -o "%OUT%\tolk.zip" "https://github.com/dkager/tolk/archive/%TOLK_COMMIT%.zip" || goto :fail
tar -xf "%OUT%\tolk.zip" -C "%OUT%" || goto :fail

pushd "%SRC%\src" || goto :fail
rc /nologo /fo Tolk.res Tolk.rc || goto :failsrc
cl /nologo /O2 /EHsc /LD /Gw /W4 /WL /D_EXPORTING /DUNICODE /Fe:"%OUT%\Tolk.dll" ^
    Tolk.cpp ^
    ScreenReaderDriverJAWS.cpp ScreenReaderDriverNVDA.cpp ^
    ScreenReaderDriverSA.cpp ScreenReaderDriverSNova.cpp ^
    ScreenReaderDriverWE.cpp ScreenReaderDriverZT.cpp ^
    ScreenReaderDriverSAPI.cpp ^
    fsapi.c wineyes.c zt.c Tolk.res ^
    User32.lib Ole32.lib OleAut32.lib /Brepro /link /Brepro || goto :failsrc
popd

copy /y "%SRC%\libs\x64\nvdaControllerClient64.dll" "%OUT%\" >nul || goto :fail
copy /y "%SRC%\LICENSE.txt" "%OUT%\" >nul || goto :fail
copy /y "%SRC%\LICENSE-NVDA.txt" "%OUT%\" >nul || goto :fail

echo Built %OUT%\Tolk.dll from dkager/tolk %TOLK_COMMIT%
cl 2>&1 | findstr /c:"Version"
certutil -hashfile "%OUT%\Tolk.dll" SHA256 | findstr /v ":"
certutil -hashfile "%OUT%\nvdaControllerClient64.dll" SHA256 | findstr /v ":"
popd
exit /b 0

:failsrc
popd
:fail
echo Tolk build failed.
popd
exit /b 1
