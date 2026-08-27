@echo off
title Configurar Auto-Inicio y Rendimiento Permanente IIS
echo ========================================================
echo   CONFIGURANDO IIS PARA AUTO-INICIO Y EVITAR CAIDAS
echo ========================================================
echo.

:: Verificar permisos de administrador
net session >nul 2>&1
if %errorLevel% neq 0 (
    echo [ERROR] Este script requiere ejecutarse como Administrador.
    echo Haz clic derecho sobre este archivo y selecciona 'Ejecutar como administrador'.
    echo.
    pause
    exit /b 1
)

echo 1. Configurando servicios de Windows a inicio automatico...
sc.exe config WAS start= auto
sc.exe config W3SVC start= auto

echo 2. Configurando Application Pools de IIS (AlwaysRunning e IdleTimeout=0)...
for /f "tokens=*" %%a in ('%windir%\system32\inetsrv\appcmd.exe list apppool /text:name') do (
    echo Configurando AppPool: %%a
    %windir%\system32\inetsrv\appcmd.exe set config /section:applicationPools /[name='%%a'].startMode:AlwaysRunning /commit:apphost
    %windir%\system32\inetsrv\appcmd.exe set config /section:applicationPools /[name='%%a'].processModel.idleTimeout:00:00:00 /commit:apphost
    %windir%\system32\inetsrv\appcmd.exe set config /section:applicationPools /[name='%%a'].recycling.periodicRestart.time:00:00:00 /commit:apphost
)

echo 3. Configurando Sitios Web para precarga automatica (PreloadEnabled)...
for /f "tokens=*" %%s in ('%windir%\system32\inetsrv\appcmd.exe list site /text:name') do (
    echo Configurando Sitio: %%s
    %windir%\system32\inetsrv\appcmd.exe set site "%%s" /applicationDefaults.preloadEnabled:true
)

echo.
echo 4. Reiniciando IIS para aplicar cambios...
iisreset

echo.
echo ========================================================
echo   CONFIGURACION EXITOSA: IIS NUNCA SE DORMIRA NI SE CAERA
echo ========================================================
echo.
pause
