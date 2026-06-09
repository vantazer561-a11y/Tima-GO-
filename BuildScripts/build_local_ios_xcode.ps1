param(
    [string]$UnityExe = "C:\Program Files\Unity\Hub\Editor\2022.3.45f1\Editor\Unity.exe"
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"
$ProjectPath = "C:\Users\Administrator\Documents\Dust-Iphone-gAME"

if (-not (Test-Path $UnityExe)) {
    throw "Unity executable not found: $UnityExe. Pass -UnityExe with your installed Unity path."
}

& $UnityExe `
    -batchmode `
    -quit `
    -projectPath $ProjectPath `
    -executeMethod TimaGO.EditorTools.Build.TimaGOIOSBuild.BuildIOSXcodeProject `
    -logFile "$ProjectPath\Builds\unity-ios-build.log"

if ($LASTEXITCODE -ne 0) {
    throw "Unity iOS Xcode export failed with exit code $LASTEXITCODE"
}

Write-Host "Unity iOS Xcode project exported to Builds/iOS/Xcode"
