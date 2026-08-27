@echo off
title Configurar Sitio FinanzasWeb en IIS Local
color 0A
echo ======================================================================
echo    CONFIGURACION AUTOMATIZADA DE IIS - SITIO WEB FINANZAS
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
set PHYSICALPATH=d:\antigravity\finanza\SITIO_WEB_IIS

echo 1. Asignando permisos de seguridad a IIS_IUSRS e IUSR...
icacls "%PHYSICALPATH%" /grant "IIS_IUSRS":(OI)(CI)RX /T /Q >nul 2>&1
icacls "%PHYSICALPATH%" /grant "IUSR":(OI)(CI)RX /T /Q >nul 2>&1

echo 2. Configurando Sitio 'PROYECTO' en IIS...
%APPCMD% add apppool /name:"PROYECTOPool" /managedRuntimeVersion:"" >nul 2>&1
%APPCMD% set apppool "PROYECTOPool" /managedRuntimeVersion:"" >nul 2>&1
%APPCMD% set vdir "PROYECTO/" -physicalPath:"%PHYSICALPATH%" >nul 2>&1
%APPCMD% set site "PROYECTO" /[path='/'].applicationPool:"PROYECTOPool" >nul 2>&1

echo 3. Configurando Sitio 'FinanzasWeb' en puerto 9204...
%APPCMD% add apppool /name:"FinanzasWebPool" /managedRuntimeVersion:"" >nul 2>&1
%APPCMD% set apppool "FinanzasWebPool" /managedRuntimeVersion:"" >nul 2>&1
%APPCMD% delete site "FinanzasWeb" >nul 2>&1
%APPCMD% add site /name:"FinanzasWeb" /bindings:http/*:9204:,http/*:8080: /physicalPath:"%PHYSICALPATH%" >nul 2>&1
%APPCMD% set site "FinanzasWeb" /[path='/'].applicationPool:"FinanzasWebPool" >nul 2>&1
%APPCMD% set vdir "FinanzasWeb/" -physicalPath:"%PHYSICALPATH%" >nul 2>&1

echo 4. Iniciando sitios...
%APPCMD% start site "PROYECTO" >nul 2>&1
%APPCMD% start site "FinanzasWeb" >nul 2>&1
%APPCMD% start apppool "PROYECTOPool" >nul 2>&1
%APPCMD% start apppool "FinanzasWebPool" >nul 2>&1
iisreset /noforce >nul 2>&1

echo.
echo ======================================================================
echo    IIS CONFIGURADO CON EXITO EN PUERTO 9204!
echo ======================================================================
echo Puedes ingresar en tu navegador a:
echo - http://localhost:9204
echo - http://localhost:8080
echo - http://localhost
echo.
pause
