
@echo off
echo =====================================
echo   Umodzi Bank ATM - Building...
echo =====================================

dotnet msbuild UmodziBankATM48.csproj /p:Configuration=Debug

if errorlevel 1 (
    echo.
    echo BUILD FAILED!
    pause
    exit /b 1
)

echo.
echo BUILD SUCCESSFUL!
echo Starting ATM...

bin\Debug\UmodziBankATM48.exe
