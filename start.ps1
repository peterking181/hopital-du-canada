# start.ps1 — Kills any running HospitalNLH instance, then starts the app.
# Usage:  .\start.ps1          (normal run)
#         .\start.ps1 -Watch   (hot-reload via dotnet watch)

param([switch]$Watch)

$appName = "HospitalNLH"
$processes = Get-Process -Name $appName -ErrorAction SilentlyContinue

if ($processes) {
    Write-Host "Stopping $($processes.Count) running instance(s) (PID: $($processes.Id -join ', '))..." -ForegroundColor Yellow
    $processes | Stop-Process -Force
    # Wait until the OS releases file handles
    $waited = 0
    while ((Get-Process -Name $appName -ErrorAction SilentlyContinue) -and $waited -lt 5000) {
        Start-Sleep -Milliseconds 200
        $waited += 200
    }
    Write-Host "Stopped.`n" -ForegroundColor Yellow
}

Write-Host "Starting HOPITAL DU CANADA..." -ForegroundColor Cyan
Write-Host "  URL  : http://localhost:5257" -ForegroundColor DarkCyan
Write-Host "  Login: admin / Admin@123`n" -ForegroundColor DarkCyan

if ($Watch) {
    dotnet watch run --launch-profile http
} else {
    dotnet run --launch-profile http
}
