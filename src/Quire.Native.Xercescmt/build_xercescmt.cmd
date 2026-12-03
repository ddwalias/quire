@echo off
setlocal
for %%I in ("%~dp0..\..") do set "ROOT=%%~fI"
set "OUTDIR=%~1"
if "%OUTDIR:~-1%"=="\" set "OUTDIR=%OUTDIR:~0,-1%"
for %%I in ("%~2") do set "INTDIR=%%~fI"
set "CMAKE=C:\BuildTools\VS18.6-msvc\Common7\IDE\CommonExtensions\Microsoft\CMake\CMake\bin\cmake.exe"
set "SOURCE=%ROOT%\.mirror-cache\third-party\xerces-c-3.3.0\xerces-c-3.3.0"
set "BUILD=%INTDIR%cmake\xercescmt"
set "DEF=%~dp0Quire.Native.Xercescmt.def"
python "%ROOT%\tools\native\extract_third_party.py" "Xerces-C++"
if errorlevel 1 exit /b %errorlevel%
"%CMAKE%" -S "%SOURCE%" -B "%BUILD%" -C "%~dp0xercescmt-windows-cache.cmake" -G "Visual Studio 18 2026" -A x64 -T v145,host=x64,version=14.51.36231 -DCMAKE_PROJECT_INCLUDE:FILEPATH="%~dp0xercescmt-override.cmake" -DCMAKE_RUNTIME_OUTPUT_DIRECTORY:PATH="%OUTDIR%" -DCMAKE_RUNTIME_OUTPUT_DIRECTORY_RELEASE:PATH="%OUTDIR%" -DCMAKE_LIBRARY_OUTPUT_DIRECTORY:PATH="%OUTDIR%" -DCMAKE_LIBRARY_OUTPUT_DIRECTORY_RELEASE:PATH="%OUTDIR%" -DCMAKE_SHARED_LINKER_FLAGS_RELEASE:STRING="/DEF:%DEF% /MAP:%OUTDIR%candidate.map" -Dnetwork:BOOL=ON -Dnetwork-accessor:STRING=winsock -Dtranscoder:STRING=windows -Dmessage-loader:STRING=inmemory -Dthreads:BOOL=ON -Dxmlch-type:STRING=wchar_t -Dsse2:BOOL=ON -Dmfc-debug:BOOL=ON
if errorlevel 1 exit /b %errorlevel%
python "%~dp0configure_xercescmt.py" "%BUILD%"
if errorlevel 1 exit /b %errorlevel%
"%CMAKE%" --build "%BUILD%" --config Release --target xerces-c --parallel 8
if errorlevel 1 exit /b %errorlevel%
python "%~dp0trim_xercescmt_exports.py" "%OUTDIR%\xercescmt.dll" "%DEF%"
if errorlevel 1 exit /b %errorlevel%
exit /b %errorlevel%
