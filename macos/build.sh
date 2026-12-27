#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")/.."
case "$(uname -m)" in
  arm64) rid=osx-arm64 ;;
  x86_64) rid=osx-x64 ;;
  *) exit 2 ;;
esac
export MACOSX_DEPLOYMENT_TARGET=14.2
out="$(mktemp -d)"
app="$out/XiaoBaPet.app"
exe="$app/Contents/MacOS"
res="$app/Contents/Resources"
mkdir -p "$exe" "$res" "$out/pet.iconset" macos/bin
dotnet build macos/XiaoBaPet.csproj -c Release -p:StartupObject=Verify -o "$out/check"
(cd "$out/check" && dotnet XiaoBaPet.dll)
dotnet publish macos/XiaoBaPet.csproj -c Release -r "$rid" --self-contained true -o "$exe" -p:DebugType=None -p:PublishSingleFile=true
clang -fobjc-arc -fblocks -O2 -dynamiclib macos/Host.m macos/Audio.m \
  -framework Cocoa -framework CoreAudio -framework ServiceManagement -framework QuartzCore \
  -o "$exe/libXiaoBaHost.dylib"
for size in 16 32 128 256 512; do
  sips -z "$size" "$size" images/icon.png --out "$out/pet.iconset/icon_${size}x${size}.png" >/dev/null
  sips -z "$((size*2))" "$((size*2))" images/icon.png --out "$out/pet.iconset/icon_${size}x${size}@2x.png" >/dev/null
done
iconutil -c icns "$out/pet.iconset" -o "$res/pet.icns"
cp LICENSE NOTICE "$res/"
cp macos/Info.plist "$app/Contents/"
plutil -lint "$app/Contents/Info.plist"
test -s "$exe/libSkiaSharp.dylib"
test -x "$exe/XiaoBaPet"
# Managed assemblies are bundled in the apphost. MacOS must contain only Mach-O code.
for f in "$exe"/*; do
  case "$f" in
    *.dylib|*/XiaoBaPet) ;;
    *) mv "$f" "$res/" ;;
  esac
done
lipo "$exe/XiaoBaPet" -verify_arch "$(uname -m)"
for f in "$exe"/*.dylib; do
  lipo "$f" -verify_arch "$(uname -m)"
  # Keep valid runtime signatures. Only sign unsigned or modified binaries.
  if ! codesign --verify --strict "$f" 2>/dev/null; then
    codesign -f --timestamp=none -s - "$f"
  fi
done
codesign -f --timestamp=none -s - "$app"
zip="$PWD/macos/bin/XiaoBaPet-$rid.zip"
ditto -c -k --keepParent "$app" "$zip"
ditto -x -k "$zip" "$out/unpacked"
app="$out/unpacked/XiaoBaPet.app"
codesign --verify --deep --strict "$app"
bin="$app/Contents/MacOS/XiaoBaPet"
"$bin" --desk-check "$out/desk.png"
"$bin" --sheet "$out/actions.png" 0.75 4 typing,pet,rub,startle,think,blep,celebrate,photo,smile,tear,yawn,music
"$bin" --props "$out/props.png"
for file in desk actions props; do test -s "$out/$file.png"; done
"$bin" --smoke
echo "$zip"
