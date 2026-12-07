@echo off
title Build Mausam EXE
where dotnet >nul 2>nul
if errorlevel 1 (
  echo .NET 8 SDK not found. Install it from https://dotnet.microsoft.com/download/dotnet/8.0
  echo Then run this file again.
  pause
  exit /b 1
)
echo Building Mausam.exe (first time downloads packages, 2-5 minutes)...
dotnet publish -c Release -o dist
if errorlevel 1 ( echo BUILD FAILED - copy the error above and send it to me. & pause & exit /b 1 )
echo.
echo DONE.  Your app is in the "dist" folder:  dist\Mausam.exe
echo Keep the whole dist folder together. Right-click Mausam.exe ^> Send to ^> Desktop (shortcut).
explorer dist
pause
