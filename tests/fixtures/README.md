# Fixtures .NET pour odnlib

Corpus de binaires .NET qui sert de base de test pour la lecture (puis l'écriture) de métadonnées.
C'est une solution .NET classique (`Fixtures.sln`) : seul le **.NET SDK 8+** est requis (plus besoin de Mono,
`ilasm` et les reference assemblies net48 sont récupérés via NuGet).

## Build

Tout le corpus, à plat dans `bin/`, nommé `<Assembly>.<variante>.<archi>.<ext>` :

```sh
./build.sh              # anycpu + x64 + x86
./build.sh x64          # une seule plateforme
./build.sh anycpu x86
```

À la main, avec la plateforme de ton choix :

```sh
dotnet build Fixtures.sln -c Release -p:Platform=x64
dotnet build Fixtures.sln -c Debug   -p:Platform=x86
dotnet build Fixtures.sln -c Release -p:Platform="Any CPU"     # nom de plateforme côté .sln
dotnet build src/Kitchensink/Kitchensink.csproj -p:Platform=AnyCPU   # nom côté projet
```

Sorties : `src/<Projet>/bin/<plateforme>/<config>/<tfm>/<Assembly>.<config>.<archi>.<ext>`
(ex. `Kitchensink.release.x64.dll`), via `TargetName` dans `Directory.Build.targets`.
`-p:FixtureVariant=embedded` remplace `<config>` dans le nom.

- Seul le **nom de fichier** change, `AssemblyName` reste `Kitchensink`, etc. Mais le compilateur écrit le
  nom du fichier dans la table **Module** (`#Strings`) et dans la version info Win32 : entre archis, ces
  chaînes diffèrent en plus du header PE.
- `ExternalLib` garde son nom au build (`FixtureKeepFileName`) : c'est une dépendance de Kitchensink,
  résolue par nom de fichier. `build.sh` la renomme en la copiant dans `bin/`. Pour exécuter un
  `Kitchensink.*.dll` depuis `bin/`, il faut une copie `ExternalLib.dll` à côté.

La plateforme est gérée dans `Directory.Build.props` ; pour `IlOnly` elle est traduite en options `ilasm`
dans `IlOnly.ilproj` (le SDK IL ignore `PlatformTarget`).

| Plateforme | Format | Machine | CorFlags |
|---|---|---|---|
| AnyCPU | PE32 | `0x14c` (I386) | `ILONLY` |
| x86 | PE32 | `0x14c` (I386) | `ILONLY \| 32BITREQUIRED` |
| x64 | **PE32+** | `0x8664` (AMD64) | `ILONLY` |

(`ExternalLib.dll` a en plus `STRONGNAMESIGNED`.)

## Binaires (`<archi>` = `anycpu` | `x64` | `x86`)

| Binaire | Projet | Intérêt |
|---|---|---|
| `Kitchensink.release.<archi>.dll` | `Kitchensink.csproj`, net8.0 | **Fixture principale** : PDB portable séparé, IL optimisé |
| `Kitchensink.debug.<archi>.dll` | idem, Debug | IL non optimisé (`nop`, plus de locals, method bodies fat) |
| `Kitchensink.embedded.<archi>.dll` | idem, Release `DebugType=embedded` | PDB *embarqué* (debug directory + données compressées) |
| `ExternalLib.<config>.<archi>.dll` | `ExternalLib.csproj` | Signé (PublicKey, AssemblyRef avec token), **ExportedType** (type forwarders) |
| `IlOnly.<config>.<archi>.dll` | `IlOnly.ilproj` (ilasm CoreCLR) | Ce que C# ne sait pas faire : membres globaux de `<Module>`, `fault`, `.override` renommé, `modopt`, `.other`/`.fire`, `jmp`, `tail.`, `ckfinite`… (debug = release, ilasm sans `-DEBUG`) |
| `Legacy.<config>.<archi>.exe` | `Legacy.csproj`, net48 | Corlib = `mscorlib` (style .NET Framework), **DeclSecurity** binaire |

`SHA256SUMS` permet de vérifier qu'une régénération produit les mêmes binaires (builds déterministes).

## Couverture (fichiers dans `src/Kitchensink/`)

- **Basics.cs** : enums (tous les types sous-jacents, `[Flags]`), constantes de tous les types (table *Constant*),
  visibilités (`private protected`, `protected internal`…), `.cctor`, propriétés, indexer, opérateurs, finalizer,
  ref/out/in/params/optionnels, `ref return`, tableaux SZ/jagged/multidim, FieldRVA (`InitializeArray`, `ReadOnlySpan<byte>`).
- **Inheritance.cs** : abstract/virtual/sealed/`new`, héritage cross-assembly, default interface methods,
  `static abstract`/`static virtual`, implémentations explicites (*MethodImpl*), variance `in`/`out`.
- **Generics.cs** : toutes les contraintes (*GenericParamConstraint*), CRTP, nested dans générique, méthodes génériques (*MethodSpec*),
  generic math, méthodes virtuelles génériques, instanciations imbriquées (*TypeSpec*).
- **Delegates.cs** : delegates (variance, ref/out, pointeurs), events field-like et custom (*Event*, *MethodSemantics*),
  lambdas/closures/display classes, local functions, expression trees, LINQ, **pointeurs de fonction** (`delegate*`, `calli`, conventions unmanaged).
- **Structs.cs** : readonly struct, `ref struct` + champ `ref`, record struct, `StructLayout` Sequential/Explicit/Auto, Pack/Size
  (*ClassLayout*, *FieldLayout*), `MarshalAs` (*FieldMarshal*), fixed buffers, `[InlineArray]`.
- **Unsafe.cs** : pointeurs, `fixed` (locals pinned), `stackalloc`, `sizeof`, `__arglist` (vararg), `__makeref`/`__refvalue`,
  **P/Invoke** (*ImplMap*, *ModuleRef*, import par ordinal, marshaling complexe), `LibraryImport`, `UnmanagedCallersOnly`, `MethodImplOptions`.
- **Exceptions.cs** : catch typé, **filter** (`when`), finally, catch imbriqués, rethrow, `using`/`lock`, `leave` depuis une boucle.
- **AsyncIterators.cs** : state machines `yield`, `async Task/ValueTask/void`, `IAsyncEnumerable`, `await` dans catch/finally.
- **Attributes.cs** : blobs CustomAttribute avec **tous** les types d'arguments (primitifs, string, `Type`, enum, `object` boxé, tableaux,
  named field/property, null), attributs génériques, CA sur GenericParam/return/param, pseudo-attributs, `[ModuleInitializer]`.
- **Modern.cs** : records, primary constructors, `required`, `file` types, types imbriqués sur 4 niveaux, `switch` (table de sauts),
  switch sur string (hash), pattern matching (list patterns…), `goto`, tuples (`TupleElementNames`, `TRest`), `dynamic`,
  collection expressions, strings unicode/raw/u8, string > 127 octets (longueur compressée sur 2 octets).
- **AssemblyInfo.cs** + ressources : CA sur assembly/module, `InternalsVisibleTo`, *ManifestResource* (txt, binaire, `.resources`),
  ressources Win32 (version info).

## Pistes pour les tests

- Commencer par PE → CLI header → metadata root → streams (`#~`, `#Strings`, `#US`, `#GUID`, `#Blob`) sur `IlOnly.dll` (petit).
- Comparer les comptes de lignes de chaque table avec `monodis --typedef`, `--method`, `--customattr`, etc.
  (ou `System.Reflection.Metadata` / dnSpy) pour avoir une vérité terrain.
- `X.release.x64.dll` vs `.x86` vs `.anycpu` : mêmes métadonnées (au nom de Module près), header PE différent (PE32/PE32+, Machine, CorFlags)
  → bon test d'isolation du parseur PE.
