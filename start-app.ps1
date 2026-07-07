$log = "$PSScriptRoot\startup4.log"
$err = "$PSScriptRoot\startup4.err"
$psi = New-Object System.Diagnostics.ProcessStartInfo
$psi.FileName = "dotnet"
$psi.Arguments = "run --project `"$PSScriptRoot\PondoCycle.Web`""
$psi.WorkingDirectory = $PSScriptRoot
$psi.UseShellExecute = $false
$psi.RedirectStandardOutput = $true
$psi.RedirectStandardError = $true
$psi.EnvironmentVariables["ASPNETCORE_URLS"] = "http://localhost:5000"
$p = [System.Diagnostics.Process]::Start($psi)
$outTask = $p.StandardOutput.ReadToEndAsync()
$errTask = $p.StandardError.ReadToEndAsync()
$p.WaitForExit(30000)
[System.IO.File]::WriteAllText($log, $outTask.Result)
[System.IO.File]::WriteAllText($err, $errTask.Result)
