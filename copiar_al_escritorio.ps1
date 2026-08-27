$installer = Get-ChildItem -Path "D:\antigravity\finanza" -Filter "*Hosting Bundle*.exe" | Select-Object -First 1
if ($installer) {
    Copy-Item -Path $installer.FullName -Destination "D:\antigravity\finanza\INSTALAR_MODULO_IIS_ASPNETCORE.exe" -Force
    Copy-Item -Path $installer.FullName -Destination "C:\Users\ANDRES\Desktop\INSTALAR_MODULO_IIS_ASPNETCORE.exe" -Force
    Write-Host "Instalador copiado con exito al Escritorio: C:\Users\ANDRES\Desktop\INSTALAR_MODULO_IIS_ASPNETCORE.exe"
}
