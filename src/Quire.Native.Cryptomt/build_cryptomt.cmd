@echo off
setlocal
for %%I in ("%~dp0..\..") do set "ROOT=%%~fI"
set "OUTDIR=%~1"
if "%OUTDIR:~-1%"=="\" set "OUTDIR=%OUTDIR:~0,-1%"
for %%I in ("%~2") do set "INTDIR=%%~fI"
if "%INTDIR:~-1%"=="\" set "INTDIR=%INTDIR:~0,-1%"
set "SOURCE=%ROOT%\.mirror-cache\third-party\openssl-3.5.7\openssl-3.5.7"
if defined QUIRE_NATIVE_TOOLCHAIN (
  set "NASM_HOME=%QUIRE_NATIVE_TOOLCHAIN%\nasm-3.02"
  set "PERL_HOME=%QUIRE_NATIVE_TOOLCHAIN%\strawberry\perl\bin"
) else (
  set "NASM_HOME=%ROOT%\.mirror-cache\toolchain\nasm-3.02"
  set "PERL_HOME=%ROOT%\.mirror-cache\toolchain\strawberry\perl\bin"
)
set "VCTOOLS=C:\BuildTools\VS18.6-msvc\VC\Auxiliary\Build\vcvarsall.bat"
python "%ROOT%\tools\native\extract_third_party.py" "OpenSSL"
if errorlevel 1 exit /b %errorlevel%
if not exist "%NASM_HOME%\nasm.exe" (
  echo NASM 3.02 is required at "%NASM_HOME%\nasm.exe" 1>&2
  exit /b 1
)
call "%VCTOOLS%" amd64 -vcvars_ver=14.51
if errorlevel 1 exit /b %errorlevel%
set "PATH=%PERL_HOME%;%NASM_HOME%;%PATH%"
set "CFLAGS=/W3 /wd4090 /nologo /O2"
set "CL=/GL"
set "LDFLAGS=/nologo /debug /LTCG /OPT:REF /OPT:ICF /MAP:%OUTDIR%\candidate.map"
if not exist "%OUTDIR%" mkdir "%OUTDIR%"
pushd "%SOURCE%"
python "%~dp0prepare_cryptomt.py" prepare "%SOURCE%"
if errorlevel 1 exit /b %errorlevel%
if not exist "%SOURCE%\.quire-cryptomt-configured" (
  perl Configure VC-WIN64A no-tests no-makedepend
  if errorlevel 1 (popd & exit /b %errorlevel%)
  nmake build_generated
  if errorlevel 1 (popd & exit /b %errorlevel%)
  echo OpenSSL 3.5.7 configured > "%SOURCE%\.quire-cryptomt-configured"
  echo CFLAGS=/W3 /wd4090 /nologo /O2; CL=/GL; LDFLAGS=/LTCG /OPT:REF /OPT:ICF; Configure=no-shared > "%SOURCE%\.quire-cryptomt-build-flags"
)
rem OpenSSL regenerates libcrypto.def from util/libcrypto.num as a target prerequisite.
nmake libcrypto.def
if errorlevel 1 (popd & exit /b %errorlevel%)
python "%~dp0prepare_cryptomt.py" install-def "%SOURCE%" "%~dp0Quire.Native.Cryptomt.def"
if errorlevel 1 (popd & exit /b %errorlevel%)
if exist "%SOURCE%\libcrypto-3-x64.dll" del /q "%SOURCE%\libcrypto-3-x64.dll"
nmake /E libcrypto_static.lib providers\libcommon.lib providers\libdefault.lib
if errorlevel 1 (popd & exit /b %errorlevel%)
link /nologo /debug /LTCG /OPT:REF /OPT:ICF /MAP:"%OUTDIR%\candidate.map" /dll /def:"%SOURCE%\libcrypto.def" /out:"%SOURCE%\libcrypto-3-x64.dll" /pdb:"%SOURCE%\ossl_static.pdb" "%SOURCE%\libcrypto_static.lib" "%SOURCE%\providers\libdefault.lib" "%SOURCE%\providers\libcommon.lib" ws2_32.lib crypt32.lib bcrypt.lib user32.lib advapi32.lib
if errorlevel 1 (popd & exit /b %errorlevel%)
if not exist "%SOURCE%\libcrypto-3-x64.dll" (
  echo OpenSSL did not produce libcrypto-3-x64.dll 1>&2
  popd
  exit /b 1
)
if not exist "%INTDIR%" mkdir "%INTDIR%"
copy /y "%SOURCE%\libcrypto-3-x64.dll" "%OUTDIR%\cryptomt.dll" >nul
if errorlevel 1 (popd & exit /b %errorlevel%)
popd
exit /b 0
