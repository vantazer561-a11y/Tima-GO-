# GitHub unsigned IPA build

This project includes a GitHub Actions workflow that exports the Unity iOS Xcode project and then creates an unsigned IPA artifact.

Workflow file:

```text
.github/workflows/build-ios-unsigned.yml
```

Unsigned artifact:

```text
Artifacts/iOS/TimaGO-unsigned.ipa
```

## Important

An unsigned IPA is not App Store ready and normally cannot be installed on a stock iPhone without signing. It is useful as a CI artifact for later signing, resigning, or internal automation.

## GitHub setup

Add these repository secrets if using GameCI Unity Builder:

- `UNITY_LICENSE`
- `UNITY_EMAIL`
- `UNITY_PASSWORD`

Recommended path:

1. Push this project to GitHub.
2. Open Actions.
3. Run `Build Tima GO unsigned iOS IPA` manually or push to `main`.
4. Download artifact `TimaGO-unsigned-ipa`.

## Local git commands

```bash
cd "C:/Users/Administrator/Documents/Dust-Iphone-gAME"
git init
git add .
git commit -m "Initial Tima GO Unity iOS MVP"
git branch -M main
git remote add origin https://github.com/YOUR_ACCOUNT/YOUR_REPOSITORY.git
git push -u origin main
```

## What CI does

1. Checks out the repository.
2. Uses Unity 2022.3.45f1.
3. Runs `TimaGO.EditorTools.Build.TimaGOIOSBuild.BuildIOSXcodeProject`.
4. This method generates MVP assets and scenes automatically.
5. Unity exports an iOS Xcode project to `Builds/iOS/Xcode`.
6. macOS runner runs `xcodebuild` with signing disabled.
7. The `.app` is packed into `Payload` and zipped as `TimaGO-unsigned.ipa`.
