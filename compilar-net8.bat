@echo off
chcp 65001 >nul
cd /d "%~dp0"
where dotnet >nul 2>nul
if errorlevel 1 (
  echo El SDK de .NET 8 no está instalado.
  echo Instálalo con:  winget install Microsoft.DotNet.SDK.8
  exit /b 1
)
echo Compilando Xerife Dock (.NET 8, archivo único, incluye .NET)...
dotnet publish XerifeDock.csproj -c Release -r win-x64 --self-contained true ^
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true ^
  -p:PublishReadyToRun=true -o bin-net8
if errorlevel 1 (
  echo *** Error de compilación ***
  exit /b 1
)
echo Listo: bin-net8\XerifeDock.exe
