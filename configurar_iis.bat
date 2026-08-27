@echo off
:: ============================================================================
:: Script de Configuración Automatizada de IIS para FinanzasWeb
:: Debe ejecutarse como Administrador (Clic derecho -> Ejecutar como Administrador)
:: ============================================================================
title Configurar Sitio FinanzasWeb en IIS - Willian S.A.S.
echo ======================================================================
echo    CONFIGURACION AUTOMATIZADA DE IIS - WILLIAN S.A.S.
echo ======================================================================
echo.

:: Verificar permisos de Administrador
net session >nul 2>&1
if %errorLevel% neq 0 (
    echo [ALERTA] Este script requiere permisos de Administrador.
    echo Solicitando elevacion de privilegios...
    powershell -Command "Start-Process '%~0' -Verb RunAs"
    exit /b
)

set APPCMD=%windir%\system32\inetsrv\appcmd.exe
set SITENAME=FinanzasWeb
set APPPOOL=FinanzasWebPool
set PORT=9204
set PHYSICALPATH=d:\antigravity\finanza\publish

echo 1. Asignando permisos de lectura y ejecucion a la carpeta de publicacion...
icacls "%PHYSICALPATH%" /grant "IIS_IUSRS":(OI)(CI)RX /T /Q
icacls "%PHYSICALPATH%" /grant "IUSR":(OI)(CI)RX /T /Q
echo [OK] Permisos asignados.
echo.

echo 2. Verificando y creando Application Pool sin codigo administrado...
%APPCMD% list apppool /apppool.name:"%APPPOOL%" >nul 2>&1
if %errorLevel% equ 0 (
    echo El AppPool '%APPPOOL%' ya existe. Actualizando configuracion...
    %APPCMD% set apppool /apppool.name:"%APPPOOL%" /managedRuntimeVersion:""
) else (
    echo Creando AppPool '%APPPOOL%'...
    %APPCMD% add apppool /name:"%APPPOOL%" /managedRuntimeVersion:""
)
echo [OK] AppPool configurado.
echo.

echo 3. Verificando y configurando Sitio Web en IIS en el puerto %PORT%...
%APPCMD% list site /name:"%SITENAME%" >nul 2>&1
if %errorLevel% equ 0 (
    echo El sitio '%SITENAME%' ya existe. Reconfigurando ruta y pool...
    %APPCMD% set site /site.name:"%SITENAME%" /[path='/'].applicationPool:"%APPPOOL%"
    %APPCMD% set vdir /vdir.name:"%SITENAME%/" /physicalPath:"%PHYSICALPATH%"
) else (
    echo Creando sitio '%SITENAME%'...
    %APPCMD% add site /name:"%SITENAME%" /bindings:http/*:%PORT%: /physicalPath:"%PHYSICALPATH%"
    %APPCMD% set site /site.name:"%SITENAME%" /[path='/'].applicationPool:"%APPPOOL%"
)
echo [OK] Sitio Web configurado.
echo.

echo 4. Iniciando AppPool y Sitio Web...
%APPCMD% start apppool /apppool.name:"%APPPOOL%" >nul 2>&1
%APPCMD% start site /site.name:"%SITENAME%" >nul 2>&1
echo.
echo ======================================================================
echo    CONFIGURACION DE IIS COMPLETADA EXITOSAMENTE!
echo ======================================================================
echo Puedes acceder al sistema en: http://localhost:%PORT%
echo.
pause
