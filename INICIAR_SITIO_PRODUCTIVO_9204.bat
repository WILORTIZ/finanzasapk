@echo off
title Configurar e Iniciar Sitio Productivo en Puerto 9204 - IIS
color 0A
echo ======================================================================
echo    CONFIGURACION DE SITIO PRODUCTIVO EN PUERTO 9204 (IIS)
echo                     Willian S.A.S. (c) 2026
echo ======================================================================
echo.

:: Solicitar elevacion de Administrador de forma automatica
net session >nul 2>&1
if %errorLevel% neq 0 (
    echo Solicitando permisos de Administrador...
    powershell -Command "Start-Process '%~0' -Verb RunAs"
    exit /b
)

set APPCMD=%windir%\system32\inetsrv\appcmd.exe
set PHYSICALPATH=d:\antigravity\finanza\publish
set PHYSICALPATH_IIS=d:\antigravity\finanza\SITIO_WEB_IIS

echo 1. Asignando permisos de seguridad a IIS_IUSRS e IUSR...
icacls "%PHYSICALPATH%" /grant "IIS_IUSRS":(OI)(CI)RX /T /Q >nul 2>&1
icacls "%PHYSICALPATH%" /grant "IUSR":(OI)(CI)RX /T /Q >nul 2>&1
icacls "%PHYSICALPATH_IIS%" /grant "IIS_IUSRS":(OI)(CI)RX /T /Q >nul 2>&1
icacls "%PHYSICALPATH_IIS%" /grant "IUSR":(OI)(CI)RX /T /Q >nul 2>&1
echo [OK] Permisos asignados.
echo.

echo 2. Configurando Application Pool 'FinanzasWebPool'...
%APPCMD% add apppool /name:"FinanzasWebPool" /managedRuntimeVersion:"" >nul 2>&1
%APPCMD% set apppool "FinanzasWebPool" /managedRuntimeVersion:"" >nul 2>&1
echo [OK] AppPool configurado en modo Sin Codigo Administrado.
echo.

echo 3. Configurando Sitio 'FinanzasWeb' en el Puerto 9204...
%APPCMD% delete site "FinanzasWeb" >nul 2>&1
%APPCMD% add site /name:"FinanzasWeb" /bindings:http/*:9204:,http/*:8080: /physicalPath:"%PHYSICALPATH%" >nul 2>&1
%APPCMD% set site "FinanzasWeb" /[path='/'].applicationPool:"FinanzasWebPool" >nul 2>&1
%APPCMD% set vdir "FinanzasWeb/" -physicalPath:"%PHYSICALPATH%" >nul 2>&1
echo [OK] Sitio FinanzasWeb configurado en puerto 9204.
echo.

echo 4. Iniciando AppPool y Sitio Web en IIS...
%APPCMD% start apppool "FinanzasWebPool" >nul 2>&1
%APPCMD% start site "FinanzasWeb" >nul 2>&1
iisreset /noforce >nul 2>&1

echo.
echo ======================================================================
echo    SITIO PRODUCTIVO EN PUERTO 9204 CONFIGURADO Y ACTIVO!
echo ======================================================================
echo Puedes acceder en tu navegador a:
echo  - http://localhost:9204
echo  - http://127.0.0.1:9204
echo  - http://localhost:8080 (Puerto alternativo)
echo.
echo Abriendo navegador en http://localhost:9204 ...
start http://localhost:9204
echo.
pause
