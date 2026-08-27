$urls = @(
    "https://download.visualstudio.microsoft.com/download/pr/97f6c384-5f11-4f16-95fa-9ec8c6c21406/4d7c04e2ebc7820a4b64e5ebcfd6ea56/dotnet-hosting-8.0.7-win.exe",
    "https://download.visualstudio.microsoft.com/download/pr/297a7833-2895-46ff-b485-2e63cb738a9d/98a3dc594dc6e828d16d004fb0f98fa4/dotnet-hosting-8.0.8-win.exe",
    "https://dotnetcli.azureedge.net/dotnet/Runtime/8.0.8/dotnet-hosting-8.0.8-win.exe"
)

$dest = "d:\antigravity\finanza\dotnet-hosting-bundle.exe"

foreach ($u in $urls) {
    try {
        Write-Host "Intentando descargar desde: $u"
        $wc = New-Object System.Net.WebClient
        $wc.DownloadFile($u, $dest)
        if ((Test-Path $dest) -and ((Get-Item $dest).Length -gt 10MB)) {
            $mb = [math]::Round((Get-Item $dest).Length / 1MB, 2)
            Write-Host "DESCARGA EXITOSA: $mb MB"
            break
        }
    } catch {
        Write-Host "Fallo: $_"
    }
}
