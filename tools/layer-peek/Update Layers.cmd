@echo off
setlocal
set "SRC=%~dp0..\..\keymap-drawer\stacked\stacked-combos-dark.png"
set "TARGET=%~1"
if "%TARGET%"=="" set "TARGET=D:\Programs\Layer-Peek-Half-Screen"

if not exist "%SRC%" (
  echo Source image not found: "%SRC%"
  pause
  exit /b 1
)
if not exist "%TARGET%\LayerPeek.exe" (
  echo LayerPeek.exe not found in: "%TARGET%"
  echo Pass the install directory as an argument, or run "Start Layer Peek.cmd" there first.
  pause
  exit /b 1
)

taskkill /IM LayerPeek.exe /F >nul 2>&1
timeout /t 1 /nobreak >nul
copy /Y "%SRC%" "%TARGET%\layers.png" >nul
if errorlevel 1 (
  echo Failed to copy layers.png to "%TARGET%".
  pause
  exit /b 1
)
start "" /D "%TARGET%" "%TARGET%\LayerPeek.exe"
echo Updated "%TARGET%\layers.png" and restarted Layer Peek.
