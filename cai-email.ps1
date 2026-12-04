# Khai Gmail gui thu cho Web va Api (luu bang dotnet user-secrets, ngoai thu muc do an).
$mail = (Read-Host "Gmail nguoi gui").Trim()
$bi = Read-Host "Mat khau ung dung 16 ky tu (go se bi che)" -AsSecureString
$mk = (New-Object System.Net.NetworkCredential("", $bi)).Password -replace "\s", ""
if (-not $mail -or $mk.Length -ne 16) { Write-Host "Thieu Gmail hoac mat khau khong du 16 ky tu. Chua luu gi."; return }

foreach ($p in "Web", "Api") {
    $duAn = Join-Path $PSScriptRoot "src\BookStore.$p"
    $cauHinh = @{ "Email:MayChuSmtp" = "smtp.gmail.com"; "Email:TenDangNhap" = $mail; "Email:MatKhau" = $mk; "Email:DiaChiGui" = $mail }
    foreach ($k in $cauHinh.Keys) {
        dotnet user-secrets set $k $cauHinh[$k] --project $duAn | Out-Null
        if ($LASTEXITCODE -ne 0) { Write-Host "Loi khi luu $k cho $p."; return }
    }
    Write-Host "Da luu cho BookStore.$p"
}
Write-Host "Xong. Chay lai chay-het.bat de ap dung."
