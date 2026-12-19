@echo off

REM Set configuration based on argument
if "%1"=="installer" (
    set CONFIG=Release
) else if "%1"=="publish" (
    set CONFIG=Release
) else if "%1"=="release" (
    set CONFIG=Release
) else (
    set CONFIG=Debug
)

REM Get version from git describe, similar to Makefile
for /f "usebackq delims=" %%v in (`git describe --tags --abbrev^=4 --always --dirty 2^>nul`) do set FULL_VERSION=%%v
if "%FULL_VERSION%"=="" set FULL_VERSION=unknown

echo Full Version: %FULL_VERSION%

for /f "tokens=3 delims=<>" %%a in ('findstr /c:"<NetTfm>" Directory.Build.props') do set NET_TFM=%%a
for /f "tokens=1 delims=." %%a in ("%NET_TFM:net=%") do set DOTNET_MAJOR=%%a

echo Building VisualME7Logger.sln using dotnet (%CONFIG%, %FULL_VERSION%)...
dotnet build VisualME7Logger.sln --configuration %CONFIG% --verbosity minimal -p:FullVersion=%FULL_VERSION%
if errorlevel 1 exit /b %ERRORLEVEL%

if "%1"=="publish" goto publish
if "%1"=="installer" goto publish
goto done

:publish
echo Publishing to publish\VisualME7Logger %FULL_VERSION%
if exist publish\VisualME7Logger rmdir /s /q publish\VisualME7Logger
dotnet publish VisualME7Logger/VisualME7Logger.csproj --configuration Release --self-contained false -p:PublishSingleFile=false -p:FullVersion=%FULL_VERSION% -o publish/VisualME7Logger --verbosity minimal
if errorlevel 1 exit /b %ERRORLEVEL%
dotnet publish LDRPIDTool/LDRPIDTool.csproj --configuration Release --self-contained false -p:PublishSingleFile=false -p:FullVersion=%FULL_VERSION% -o publish/VisualME7Logger --verbosity minimal
if errorlevel 1 exit /b %ERRORLEVEL%
if not exist publish\VisualME7Logger\VisualME7Logger.exe (
    echo error: VisualME7Logger.exe missing from publish\VisualME7Logger
    exit /b 1
)
if not exist publish\VisualME7Logger\LDRPIDTool.exe (
    echo error: LDRPIDTool.exe missing from publish\VisualME7Logger
    exit /b 1
)
if exist publish\VisualME7Logger\ME7Logger.exe (
    echo error: ME7Logger.exe must not be shipped
    exit /b 1
)

if "%1"=="installer" (
    set PublishDir=publish/VisualME7Logger/
    powershell.exe -NoProfile -ExecutionPolicy Bypass -File Installer\installer.ps1
    if errorlevel 1 exit /b %ERRORLEVEL%
)

:done
echo Done!
exit /b 0
