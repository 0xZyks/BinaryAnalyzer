#!/usr/bin/env bash
# Régénère le corpus de binaires .NET de test dans tests/fixtures/bin/.
# Prérequis : .NET SDK 8+ (dotnet) et Mono (ilasm, csc) pour IlOnly/Legacy.
set -euo pipefail
cd "$(dirname "$0")"
OUT="$PWD/bin"
rm -rf "$OUT" && mkdir -p "$OUT"

build_cs() { # $1=config $2=suffix $3..=extra args
  local cfg=$1 suffix=$2; shift 2
  dotnet build src/Kitchensink/Kitchensink.csproj -c "$cfg" -nologo -v q \
    -o "$OUT/.tmp" "$@" >/dev/null
  cp "$OUT/.tmp/Kitchensink.dll" "$OUT/Kitchensink.$suffix.dll"
  [ -f "$OUT/.tmp/Kitchensink.pdb" ] && cp "$OUT/.tmp/Kitchensink.pdb" "$OUT/Kitchensink.$suffix.pdb"
  cp "$OUT/.tmp/Kitchensink.runtimeconfig.json" "$OUT/Kitchensink.$suffix.runtimeconfig.json"
  cp -n "$OUT/.tmp/ExternalLib.dll" "$OUT/ExternalLib.dll" 2>/dev/null || true
  rm -rf "$OUT/.tmp" src/Kitchensink/obj src/ExternalLib/obj
}

echo "[1/4] Kitchensink Release (AnyCPU, PE32, PDB portable séparé)"
build_cs Release release
echo "[2/4] Kitchensink Debug (IL non optimisé, nops, locals nommés)"
build_cs Debug debug
echo "      Kitchensink Release x64 (PE32+) avec PDB embarqué"
build_cs Release x64 -p:PlatformTarget=x64 -p:DebugType=embedded

echo "[3/4] IlOnly.dll (Mono ilasm)"
ilasm /dll /quiet /output:"$OUT/IlOnly.dll" src/IlOnly/IlOnly.il >/dev/null

echo "[4/4] Legacy.exe (Mono csc, mscorlib / .NET Framework)"
csc -nologo -nowarn:618 -target:exe -debug:portable -out:"$OUT/Legacy.exe" src/Legacy/Legacy.cs >/dev/null

rm -rf src/*/bin src/*/obj
echo "Smoke test:" && dotnet "$OUT/Kitchensink.release.dll" | tail -1
(cd "$OUT" && shasum -a 256 *.dll *.exe *.pdb > SHA256SUMS)
ls -la "$OUT"
