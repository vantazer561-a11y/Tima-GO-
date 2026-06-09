param(
    [Parameter(Mandatory=$true)]
    [string]$RemoteUrl
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"
Set-Location "C:\Users\Administrator\Documents\Dust-Iphone-gAME"

if (-not (Test-Path ".git")) {
    git init
}

git add .

$hasChanges = git status --porcelain
if ($hasChanges) {
    git commit -m "Tima GO Unity iOS MVP with unsigned IPA CI"
} else {
    Write-Host "No changes to commit."
}

git branch -M main
$remoteExists = git remote get-url origin 2>$null
if ($LASTEXITCODE -ne 0) {
    git remote add origin $RemoteUrl
} else {
    git remote set-url origin $RemoteUrl
}

git push -u origin main
