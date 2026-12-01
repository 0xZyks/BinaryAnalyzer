# Fixtures .NET pour odnlib

Corpus de binaires .NET qui sert de base de test pour la lecture (puis l'écriture) de métadonnées.
Régénération : `./build.sh` (il faut .NET SDK 8+ et Mono pour `ilasm`/`csc`).

| Binaire | Produit par | Intérêt |
|---|---|---|
| `Kitchensink.release.dll` | Roslyn, net8.0, AnyCPU | **Fixture principale** : PE32, PDB portable séparé, IL optimisé |
| `Kitchensink.debug.dll` | idem, Debug | IL non optimisé (`nop`, plus de locals, method bodies fat) |
| `Kitchensink.x64.dll` | idem, x64 | **PE32+**, PDB *embarqué* (debug directory + données compressées) |
| `ExternalLib.dll` | Roslyn, strong-name | Signé (PublicKey, AssemblyRef avec token), **ExportedType** (type forwarders) |
| `IlOnly.dll` | Mono ilasm | Ce que C# ne sait pas faire : membres globaux de `<Module>`, `fault`, `.override` renommé, `modopt`, `.other`/`.fire`, `jmp`, `tail.`, `ckfinite`… |
| `Legacy.exe` | Mono csc, mscorlib | Corlib = `mscorlib` (style .NET Framework), **DeclSecurity** binaire |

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
- `Kitchensink.x64.dll` vs `.release.dll` : mêmes métadonnées, header PE différent → bon test d'isolation du parseur PE.
