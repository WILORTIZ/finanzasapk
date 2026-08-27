@echo off
title Configurar Acceso http://finanzas:9204 en IIS - Willian S.A.S.
color 0A
echo ======================================================================
echo    CONFIGURANDO NOMBRE 'finanzas' Y PUERTO 9204 EN IIS
echo                     Willian S.A.S. (c) 2026
echo ======================================================================
echo.

:: Solicitar elevacion de Administrador
net session >nul 2>&1
if %errorLevel% neq 0 (
    echo [SOLICITUD] Solicitando permisos de Administrador...
    powershell -Command "Start-Process '%~0' -Verb RunAs"
    exit /b
)

set PHYSICALPATH=d:\antigravity\finanza\publish

echo 1. Agregando 'finanzas' al archivo hosts de Windows...
powershell -NoProfile -ExecutionPolicy Bypass -Command ^
    "$hostsPath = '$env:windir\System32\drivers\etc\hosts'; " ^
    "$hostsContent = Get-Content $hostsPath -Raw -ErrorAction SilentlyContinue; " ^
    "if ($hostsContent -notmatch '127\.0\.0\.1\s+finanzas') { " ^
    "   Add-Content -Path $hostsPath -Value \"`n127.0.0.1       finanzas\" -Force; " ^
    "   Write-Output '[OK] Nombre finanzas registrado en hosts.'; " ^
    "} else { Write-Output '[OK] El nombre finanzas ya existia en hosts.' }"

echo.
echo 2. Configurando permisos NTFS...
icacls "%PHYSICALPATH%" /grant "IIS_IUSRS":(OI)(CI)RX /T /Q >nul 2>&1
icacls "%PHYSICALPATH%" /grant "IUSR":(OI)(CI)RX /T /Q >nul 2>&1

echo.
echo 3. Configurando IIS (AppPool, Sitio Finanzas y Enlaces 9204)...
powershell -NoProfile -ExecutionPolicy Bypass -Command ^
    "Import-Module WebAdministration -ErrorAction SilentlyContinue; " ^
    "Get-WebBinding -Port 9204 -ErrorAction SilentlyContinue | Remove-WebBinding; " ^
    "if (-not (Test-Path 'IIS:\AppPools\FinanzasWebPool')) { New-WebAppPool -Name 'FinanzasWebPool' }; " ^
    "Set-ItemProperty 'IIS:\AppPools\FinanzasWebPool' -Name managedRuntimeVersion -Value ''; " ^
    "if (Test-Path 'IIS:\Sites\FinanzasWeb') { Remove-Website -Name 'FinanzasWeb' }; " ^
    "if (Test-Path 'IIS:\Sites\Finanzas') { Remove-Website -Name 'Finanzas' }; " ^
    "New-Website -Name 'Finanzas' -Port 9204 -PhysicalPath '%PHYSICALPATH%' -ApplicationPool 'FinanzasWebPool' -IPAddress '*'; " ^
    "New-WebBinding -Name 'Finanzas' -IPAddress '*' -Port 9204 -HostHeader 'finanzas' -Protocol 'http' -ErrorAction SilentlyContinue; " ^
    "New-WebBinding -Name 'Finanzas' -IPAddress '*' -Port 8080 -Protocol 'http' -ErrorAction SilentlyContinue; " ^
    "Start-WebAppPool 'FinanzasWebPool' -ErrorAction SilentlyContinue; " ^
    "Start-Website 'Finanzas' -ErrorAction SilentlyContinue;"

echo.
echo 4. Reiniciando servicio IIS...
iisreset /noforce

echo.
echo ======================================================================
echo    CONFIGURACION COMPLETADA CON EXITO!
echo ======================================================================
echo Ya puedes acceder en tu navegador a:
echo  -> http://finanzas:9204
echo  -> http://localhost:9204
echo  -> http://localhost:8080
echo.
echo Abriendo navegador en http://finanzas:9204 ...
start http://finanzas:9204
pause
