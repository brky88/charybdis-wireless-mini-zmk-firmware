@echo off
setlocal
set "app=%~dp0LayerPeek.exe"
set "compiler=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%compiler%" set "compiler=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if exist "%app%" goto launch
if not exist "%compiler%" (
  echo The Windows .NET Framework compiler could not be found.
  pause
  exit /b 1
)
"%compiler%" /nologo /target:winexe /platform:anycpu /r:System.Drawing.dll /r:System.Web.Extensions.dll /r:System.Windows.Forms.dll /out:"%app%" "%~dp0LayerPeek.cs"
if errorlevel 1 (
  echo Layer Peek could not be built.
  pause
  exit /b 1
)
:launch
start "" "%app%"
