#!/usr/bin/env bash
# Régénère le corpus de binaires .NET de test dans tests/fixtures/bin/.
# Prérequis : .NET SDK 8+ uniquement (ilasm et les reference assemblies net48 viennent de NuGet).
#
# Usage : ./build.sh                 -> anycpu + x64 + x86
#         ./build.sh x64             -> seulement x64
#         ./build.sh anycpu x86
#
# Noms produits : <Assembly>.<variante>.<archi>.<ext>   (cf. Directory.Build.targets)
#   ex. Kitchensink.release.x64.dll, Kitchensink.embedded.x86.dll, Legacy.debug.anycpu.exe
set -euo pipefail
cd "$(dirname "$0")"
OUT="$PWD/bin"
PLATFORMS=("$@")
[ ${#PLATFORMS[@]} -eq 0 ] && PLATFORMS=(anycpu x64 x86)

# Copie les binaires d'un build dans bin/ (ExternalLib garde son nom au build -> renommé ici)
collect() { # $1=variante $2=archi
  find src -path '*/bin/*' -type f \( -name '*.dll' -o -name '*.exe' -o -name '*.pdb' \
       -o -name '*.runtimeconfig.json' \) ! -name 'ExternalLib.*' -exec cp {} "$OUT/" \;
  local e; e=$(find src/ExternalLib/bin -name ExternalLib.dll | head -1)
  [ -n "$e" ] && cp "$e" "$OUT/ExternalLib.$1.$2.dll" && cp "${e%.dll}.pdb" "$OUT/ExternalLib.$1.$2.pdb"
  rm -rf src/*/bin src/*/obj
}

mkdir -p "$OUT"
rm -rf src/*/bin src/*/obj
for arg in "${PLATFORMS[@]}"; do
  case "${arg,,}" in
    anycpu|any) plat=AnyCPU; slnplat="Any CPU"; arch=anycpu ;;
    x64)        plat=x64;    slnplat=x64;       arch=x64 ;;
    x86)        plat=x86;    slnplat=x86;       arch=x86 ;;
    *) echo "Plateforme inconnue : $arg (anycpu|x64|x86)" >&2; exit 1 ;;
  esac
  rm -f "$OUT"/*."$arch".*

  for cfg in Release Debug; do
    echo "[$arch] $cfg"
    dotnet build Fixtures.sln -c "$cfg" -p:Platform="$slnplat" -nologo -v q >/dev/null
    collect "${cfg,,}" "$arch"
  done

  echo "[$arch] Release, PDB embarqué (Kitchensink seulement)"
  dotnet build src/Kitchensink/Kitchensink.csproj -c Release -p:Platform="$plat" \
    -p:DebugType=embedded -p:FixtureVariant=embedded -nologo -v q >/dev/null
  find src/Kitchensink/bin -name 'Kitchensink.embedded.*.dll' -exec cp {} "$OUT/" \;
  rm -rf src/*/bin src/*/obj
done

(cd "$OUT" && sha256sum *.dll *.exe *.pdb > SHA256SUMS)
if [ -f "$OUT/Kitchensink.release.anycpu.dll" ]; then
  # ExternalLib.dll doit être à côté sous son vrai nom pour l'exécution
  T=$(mktemp -d); cp "$OUT"/Kitchensink.release.anycpu.* "$T/"; cp "$OUT/ExternalLib.release.anycpu.dll" "$T/ExternalLib.dll"
  echo "Smoke test :" && { DOTNET_ROLL_FORWARD=Major dotnet "$T/Kitchensink.release.anycpu.dll" | tail -1 || echo "(échec du smoke test, binaires quand même générés)"; }
  rm -rf "$T"
fi
ls -la "$OUT"
