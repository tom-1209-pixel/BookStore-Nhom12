# Chay Web API + Web + ung dung quan tri chi bang mot lenh.
#   .\chay-het.ps1          build, bat Api va Web chay ngam, mo trinh duyet va ung dung quan tri
#   .\chay-het.ps1 -Tat     tat het
param([switch]$Tat)

$goc = $PSScriptRoot
$ten = "BookStore.Api", "BookStore.Web", "BookStore.Admin"

function Tat-Het { foreach ($t in $ten) { Get-Process $t -ErrorAction SilentlyContinue | Stop-Process -Force } }

Tat-Het
if ($Tat) { Write-Host "Da tat het."; return }

Write-Host "Dang build..."
dotnet build "$goc\BookStore.slnx" --nologo -v q
if ($LASTEXITCODE -ne 0) { Write-Host "Build loi, dung lai."; return }

$log = Join-Path $goc "logs"
New-Item -ItemType Directory -Force $log | Out-Null
foreach ($p in "Api", "Web") {
    Start-Process dotnet -WindowStyle Hidden -WorkingDirectory $goc `
        -ArgumentList "run --project src/BookStore.$p --launch-profile http --no-build" `
        -RedirectStandardOutput "$log\$p.log" -RedirectStandardError "$log\$p.err.log"
}

Write-Host "Cho Web khoi dong (lan dau tao CSDL nen co the lau)..."
$ok = $false
for ($i = 0; $i -lt 60 -and -not $ok; $i++) {
    Start-Sleep 2
    try { $ok = (Invoke-WebRequest "http://localhost:5159" -UseBasicParsing -TimeoutSec 3).StatusCode -eq 200 } catch { }
}
if (-not $ok) { Write-Host "Web chua len. Xem logs\Web.err.log"; return }

Start-Process "http://localhost:5159"
$exe = Get-ChildItem "$goc\src\BookStore.Admin\bin" -Recurse -Filter BookStore.Admin.exe | Select-Object -First 1
Start-Process $exe.FullName
Write-Host "Xong. Web: http://localhost:5159   Swagger: http://localhost:5171/swagger   Tat het: .\chay-het.ps1 -Tat"
