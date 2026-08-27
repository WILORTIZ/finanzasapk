$appcmd = "$env:windir\system32\inetsrv\appcmd.exe"
$logFile = "d:\antigravity\finanza\iis_setup.log"

"--- INICIO CONFIGURACION IIS PUERTO 9204 ---" | Out-File -FilePath $logFile -Encoding utf8

# Obtener sitios existentes
& $appcmd list site | Out-File -FilePath $logFile -Append -Encoding utf8

# Si existe un sitio usando 9204 que no sea FinanzasWeb, reconfigurarlo o actualizar FinanzasWeb
# Asignar binding http/*:9204: a FinanzasWeb
& $appcmd set site /site.name:"FinanzasWeb" /bindings:"http/*:9204:,http/*:8080:" | Out-File -FilePath $logFile -Append -Encoding utf8

# Asegurar Application Pool en Sin Código Administrado
& $appcmd set apppool /apppool.name:"FinanzasWebPool" /managedRuntimeVersion:"" | Out-File -FilePath $logFile -Append -Encoding utf8

# Iniciar AppPool y Sitio
& $appcmd start apppool /apppool.name:"FinanzasWebPool" | Out-File -FilePath $logFile -Append -Encoding utf8
& $appcmd start site /site.name:"FinanzasWeb" | Out-File -FilePath $logFile -Append -Encoding utf8

# Verificar estado
& $appcmd list site | Out-File -FilePath $logFile -Append -Encoding utf8

"--- FIN CONFIGURACION ---" | Out-File -FilePath $logFile -Append -Encoding utf8
