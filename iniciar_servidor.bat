@echo off
title Sistema Finanzas Willian S.A.S. - Servidor de Desarrollo
color 0B
echo ======================================================================
echo    Iniciando Servidor Web (Modo Desarrollo / Kestrel)
echo    Base de Datos: FinanzasPersonalesDB
echo                     Willian S.A.S. (c) 2026
echo ======================================================================
echo.
cd /d "%~dp0FinanzasWeb"
echo [OK] Servidor activo en: http://localhost:5164
echo.
echo Presiona Ctrl + C para detener el servidor cuando lo desees.
echo.
start http://localhost:5164
dotnet run --urls "http://localhost:5164"
pause


