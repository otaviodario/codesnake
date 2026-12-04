@echo off
setlocal
cd /d "%~dp0"
rem Compila o CodeSnake.exe usando o compilador que ja vem no Windows (.NET Framework 4). Nao precisa instalar nada.
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
  echo Compilador do .NET Framework 4 nao encontrado.
  pause
  exit /b 1
)
set "ICON="
if exist "assets\icon.ico" set "ICON=/win32icon:assets\icon.ico"
"%CSC%" /nologo /target:winexe /optimize+ /codepage:65001 /out:CodeSnake.exe %ICON% /reference:System.dll,System.Core.dll,System.Drawing.dll,System.Windows.Forms.dll src\Program.cs src\GameForm.cs src\GameForm.Draw.cs src\Skin.cs src\Typer.cs src\Loc.cs
if errorlevel 1 (
  echo.
  echo Erro ao compilar.
  pause
  exit /b 1
)
echo CodeSnake.exe gerado com sucesso.
timeout /t 2 >nul
