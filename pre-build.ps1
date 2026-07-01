# pre-build.ps1 — called by Directory.Build.targets before every Web project build.
# Uses taskkill /F /T which reliably force-kills the process tree on Windows.

$processName = "CommunityEventManagement.Web"

$procs = Get-Process $processName -ErrorAction SilentlyContinue
if ($procs) {
    $pids = ($procs | ForEach-Object { $_.Id }) -join ", "
    Write-Host "[PreBuild] Stopping $processName (PID: $pids)..."
    taskkill /F /T /IM "$processName.exe" 2>$null
    Start-Sleep -Seconds 2
    Write-Host "[PreBuild] Process stopped. File handles released."
} else {
    Write-Host "[PreBuild] No running $processName process found."
}
