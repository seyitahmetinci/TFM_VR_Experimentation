@echo off
rem Double-click this to make summary.xlsx from the logs in this folder and open it.
rem It runs summarize_logs.py, which needs Python 3.
rem The window closes by itself, and stays open only if something went wrong.

set "PYTHON=py -3"
%PYTHON% --version >nul 2>nul
if not errorlevel 1 goto run

set "PYTHON=python"
%PYTHON% --version >nul 2>nul
if not errorlevel 1 goto run

echo Python is needed to make the spreadsheet, and it was not found on this computer.
echo Install it from https://www.python.org/downloads/ and double-click this file again.
goto end

:run
%PYTHON% "%~dp0summarize_logs.py"
if errorlevel 1 goto end

start "" "%~dp0summary.xlsx"
exit /b

:end
echo.
pause
