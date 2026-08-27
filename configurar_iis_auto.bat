@echo off
set APPCMD=%windir%\system32\inetsrv\appcmd.exe
set PHYSICALPATH=d:\antigravity\finanza\publish

echo Concediendo permisos...
icacls "%PHYSICALPATH%" /grant "IIS_IUSRS":(OI)(CI)RX /T /Q >nul 2>&1
icacls "%PHYSICALPATH%" /grant "IUSR":(OI)(CI)RX /T /Q >nul 2>&1

echo Reconfigurando PROYECTO...
%APPCMD% set vdir "PROYECTO/" -physicalPath:"%PHYSICALPATH%"
%APPCMD% add apppool /name:"PROYECTOPool" /managedRuntimeVersion:"" >nul 2>&1
%APPCMD% set apppool "PROYECTOPool" /managedRuntimeVersion:""
%APPCMD% set site "PROYECTO" /[path='/'].applicationPool:"PROYECTOPool"

echo Reconfigurando FinanzasWeb...
%APPCMD% add apppool /name:"FinanzasWebPool" /managedRuntimeVersion:"" >nul 2>&1
%APPCMD% set apppool "FinanzasWebPool" /managedRuntimeVersion:""
%APPCMD% add site /name:"FinanzasWeb" /bindings:http/*:8080: /physicalPath:"%PHYSICALPATH%" >nul 2>&1
%APPCMD% set site "FinanzasWeb" /[path='/'].applicationPool:"FinanzasWebPool"
%APPCMD% set vdir "FinanzasWeb/" -physicalPath:"%PHYSICALPATH%"

echo Reiniciando IIS...
%APPCMD% start site "PROYECTO" >nul 2>&1
%APPCMD% start site "FinanzasWeb" >nul 2>&1
iisreset /noforce >nul 2>&1
