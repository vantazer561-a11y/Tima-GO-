#!/usr/bin/env bash
set -euo pipefail

PROJECT_ROOT="$(cd "$(dirname "$0")/.." && pwd)"
XCODE_DIR="$PROJECT_ROOT/Builds/iOS/Xcode"
ARTIFACT_DIR="$PROJECT_ROOT/Artifacts/iOS"
CONFIGURATION="Release"
SDK="iphoneos"

echo "Tima GO! unsigned IPA build"
echo "Project root: $PROJECT_ROOT"
echo "Xcode dir: $XCODE_DIR"

if [ ! -d "$XCODE_DIR" ]; then
  echo "Missing Xcode project directory: $XCODE_DIR"
  exit 1
fi

cd "$XCODE_DIR"

xcodebuild \
  -project Unity-iPhone.xcodeproj \
  -scheme Unity-iPhone \
  -configuration "$CONFIGURATION" \
  -sdk "$SDK" \
  CODE_SIGNING_ALLOWED=NO \
  CODE_SIGNING_REQUIRED=NO \
  CODE_SIGN_IDENTITY="" \
  DEVELOPMENT_TEAM="" \
  build

APP_PATH="$(find "$XCODE_DIR/build" -type d -name "*.app" | head -n 1)"
if [ -z "$APP_PATH" ]; then
  echo "No .app found after xcodebuild"
  find "$XCODE_DIR/build" -maxdepth 4 -type d || true
  exit 1
fi

rm -rf "$ARTIFACT_DIR"
mkdir -p "$ARTIFACT_DIR/Payload"
cp -R "$APP_PATH" "$ARTIFACT_DIR/Payload/"
cd "$ARTIFACT_DIR"
zip -qry "TimaGO-unsigned.ipa" Payload

echo "Unsigned IPA created: $ARTIFACT_DIR/TimaGO-unsigned.ipa"
