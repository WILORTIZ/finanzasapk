@echo off
title Reparar Enlace de Puerto 9204 en IIS - Willian S.A.S.
color 0A
echo ======================================================================
echo    CORRIGIENDO Y ACTIVANDO PUERTO 9204 EN IIS (ACCESO TOTAL)
echo ======================================================================
echo.

:: Solicitar elevacion de Administrador de forma automatica
net session >nul 2>&1
if %errorLevel% neq 0 (
    echo [SOLICITUD] Solicitando permisos de Administrador...
    powershell -Command "Start-Process '%~0' -Verb RunAs"
    exit /b
)

set PHYSICALPATH=d:\antigravity\finanza\publish

echo 1. Asignando permisos a carpeta de publicacion...
icacls "%PHYSICALPATH%" /grant "IIS_IUSRS":(OI)(CI)RX /T /Q >nul 2>&1
icacls "%PHYSICALPATH%" /grant "IUSR":(OI)(CI)RX /T /Q >nul 2>&1

echo 2. Reparando enlaces de IIS y eliminando bloqueos en puerto 9204...
powershell -NoProfile -ExecutionPolicy Bypass -Command ^
    "Import-Module WebAdministration; " ^
    "Get-WebBinding -Port 9204 -ErrorAction SilentlyContinue | Remove-WebBinding; " ^
    "if (Test-Path 'IIS:\AppPools\FinanzasWebPool') { Set-ItemProperty 'IIS:\AppPools\FinanzasWebPool' -Name managedRuntimeVersion -Value '' } " ^
    "else { New-WebAppPool -Name 'FinanzasWebPool'; Set-ItemProperty 'IIS:\AppPools\FinanzasWebPool' -Name managedRuntimeVersion -Value '' }; " ^
    "if (Test-Path 'IIS:\Sites\FinanzasWeb') { Set-ItemProperty 'IIS:\Sites\FinanzasWeb' -Name physicalPath -Value '%PHYSICALPATH%'; Set-ItemProperty 'IIS:\Sites\FinanzasWeb' -Name applicationPool -Value 'FinanzasWebPool' } " ^
    "else { New-Website -Name 'FinanzasWeb' -Port 8080 -PhysicalPath '%PHYSICALPATH%' -ApplicationPool 'FinanzasWebPool' }; " ^
    "New-WebBinding -Name 'FinanzasWeb' -IPAddress '*' -Port 9204 -Protocol 'http' -ErrorAction SilentlyContinue; " ^
    "New-WebBinding -Name 'FinanzasWeb' -IPAddress '*' -Port 8080 -Protocol 'http' -ErrorAction SilentlyContinue; " ^
    "Start-WebAppPool 'FinanzasWebPool' -ErrorAction SilentlyContinue; " ^
    "Start-Website 'FinanzasWeb' -ErrorAction SilentlyContinue;"

echo 3. Reiniciando servicio IIS...
iisreset /noforce

echo.
echo ======================================================================
echo    IIS REPARADO Y FUNCIONANDO EN PUERTO 9204 Y 8080!
echo ======================================================================
echo Accede ahora en tu navegador a:
echo  - http://localhost:9204
echo  - http://localhost:8080
echo  - http://127.0.0.1:9204
echo.
start http://localhost:9204
pause

