# Roadmap — BinaryAnalyzer (parser PE / .NET en Rust)

Objectif : un parser de binaires PE complet (natif et .NET) en Rust, en lecture seule, façon dnlib, en se remettant au Rust étape par étape. Chaque étape associe une partie du format à des concepts Rust, avec les docs exactes à lire et un livrable à cocher.

Après chaque étape : `cargo fmt`, `cargo clippy`, puis comparaison de la sortie avec un outil de référence (PE-bear, ImHex, `pefile`, dnSpy/ILSpy).

---

## Références à garder ouvertes

- [The Rust Book](https://doc.rust-lang.org/book/) — le cours officiel
- [Rust by Example](https://doc.rust-lang.org/rust-by-example/) — les mêmes notions, par l'exemple
- [Documentation de la lib standard](https://doc.rust-lang.org/std/)
- [0xRick — A dive into the PE file format](https://0xrick.github.io/win-internals/pe1/) — la série sur le format PE
- [Microsoft — PE Format](https://learn.microsoft.com/en-us/windows/win32/debug/pe-format) — la spec officielle du PE
- [ECMA-335 (PDF)](https://www.ecma-international.org/wp-content/uploads/ECMA-335_6th_edition_june_2012.pdf) — la spec .NET, partition II pour les métadonnées (pas d'ancres : chercher les numéros de section dans le PDF)
- [dnlib](https://github.com/0xd4d/dnlib) — l'implémentation de référence en C#

---

## Architecture cible

```
BinaryAnalyzer/
├── Cargo.toml
├── IDEAS.md
├── src/
│   ├── main.rs                 // CLI : arguments, affichage
│   ├── lib.rs                  // pub mod core; pub mod pe; pub mod dotnet;
│   ├── error.rs                // enum Error commun
│   ├── core/                   // générique, ne connaît aucun format
│   │   ├── mod.rs
│   │   ├── reader.rs           // read_u8 … read_u64
│   │   ├── part.rs             // Kind, FieldDef, Value, Part, parse_part
│   │   └── display.rs          // affichage générique d'un Part
│   ├── pe/                     // PE, natif et .NET
│   │   ├── mod.rs              // PeFile : parse, rva_to_offset, section_data
│   │   ├── layouts.rs          // DOS, File, Optional 32/64, DataDirectory, Section
│   │   ├── constants.rs        // Machine, Characteristics, index des directories
│   │   └── directories/        // contenu des Data Directories (branche natif)
│   │       ├── import.rs
│   │       ├── export.rs
│   │       ├── reloc.rs
│   │       ├── tls.rs
│   │       └── debug.rs
│   └── dotnet/
│       ├── mod.rs              // DotNetFile::from_pe(&PeFile)
│       ├── cli_header.rs
│       ├── metadata.rs         // metadata root BSJB, stream headers
│       ├── heaps/              // strings.rs, blob.rs, guid.rs, us.rs
│       ├── tables/             // stream #~, coded indexes, layouts des tables
│       ├── signatures.rs       // plus tard
│       ├── il.rs               // plus tard
│       └── model/              // TypeDef, MethodDef… (plus tard)
└── tests/
    ├── fixtures/               // binaires de test
    ├── pe_tests.rs
    └── dotnet_tests.rs
```

Dépendances : `main` → `dotnet` → `pe` → `core`. Une dépendance ne remonte jamais. `error.rs` est utilisé par tous.

On ne crée les dossiers qu'au moment où une étape en a besoin.

---

## Conventions Rust (vs C#)

| Élément | C# | Rust |
|---|---|---|
| Variables, fonctions, méthodes | `camelCase` / `PascalCase` | `snake_case` |
| Types, structs, enums, traits | `PascalCase` | `PascalCase` |
| Variantes d'enum | `PascalCase` | `PascalCase` |
| Constantes | `PascalCase` | `SCREAMING_SNAKE_CASE` |
| Fichiers et modules | `PeHeader.cs` | `pe_header.rs` |
| Acronymes dans les types | `PEHeader` | `PeHeader` |

---

## Étape 0 — Setup, modules et conventions

Poser la structure du projet pour que chaque étape suivante ait déjà sa place.

**Concepts Rust :** crates (lib + bin), modules (`mod`, `pub`, `use`), arborescence des fichiers, nommage, `fmt` et `clippy`.

**À lire :**
- [Rust Book 7 — Packages, crates et modules](https://doc.rust-lang.org/book/ch07-00-managing-growing-projects-with-packages-crates-and-modules.html)
- [Rust Book 7.2 — Modules et visibilité](https://doc.rust-lang.org/book/ch07-02-defining-modules-to-control-scope-and-privacy.html)
- [Rust Book 7.5 — Séparer les modules en fichiers](https://doc.rust-lang.org/book/ch07-05-separating-modules-into-different-files.html)
- [Cargo Book — Organisation d'un projet](https://doc.rust-lang.org/cargo/guide/project-layout.html)
- [Rust API Guidelines — Nommage](https://rust-lang.github.io/api-guidelines/naming.html)
- [Clippy](https://doc.rust-lang.org/clippy/)

**Livrable :**
- [ ] Projet créé avec `main.rs` + `lib.rs`, modules `core` et `pe` déclarés
- [ ] `cargo build` et `cargo clippy` passent sans warning

---

## Étape 1 — Lire le fichier et les arguments ✅

Charger le binaire depuis le chemin passé en argument, afficher son nom et sa taille.

**Concepts Rust :** ownership, `String` vs `&str`, `Vec<u8>`, `Option`, `Path`, sortie propre (`eprintln!`, `exit` / `ExitCode`).

**À lire :**
- [Rust Book 4.1 — Ownership](https://doc.rust-lang.org/book/ch04-01-what-is-ownership.html)
- [Rust Book 8.2 — Les chaînes](https://doc.rust-lang.org/book/ch08-02-strings.html)
- [Rust Book 12.1 — Arguments de la ligne de commande](https://doc.rust-lang.org/book/ch12-01-accepting-command-line-arguments.html)
- [Rust Book 6.1 — Enums et Option](https://doc.rust-lang.org/book/ch06-01-defining-an-enum.html)
- [std::env::args_os](https://doc.rust-lang.org/std/env/fn.args_os.html) · [std::fs::read](https://doc.rust-lang.org/std/fs/fn.read.html) · [std::path::Path](https://doc.rust-lang.org/std/path/struct.Path.html) · [std::process::ExitCode](https://doc.rust-lang.org/std/process/struct.ExitCode.html)

**Livrable :**
- [x] `cargo run -- test.dll` affiche le nom et la taille
- [x] Message d'usage si l'argument manque

---

## Étape 2 — DOS header et File header à la main ✅

Vérifier `MZ`, lire `e_lfanew`, vérifier `PE\0\0`, lire le File Header (COFF) avec des fonctions simples.

**Concepts Rust :** références et emprunts, slices `&[u8]`, `.get()` vs indexation, `from_le_bytes`, `try_into`, `?` dans une fonction qui renvoie `Option`.

**À lire — Rust :**
- [Rust Book 4.2 — Références et emprunts](https://doc.rust-lang.org/book/ch04-02-references-and-borrowing.html)
- [Rust Book 4.3 — Les slices](https://doc.rust-lang.org/book/ch04-03-slices.html)
- [slice::get](https://doc.rust-lang.org/std/primitive.slice.html#method.get) · [u32::from_le_bytes](https://doc.rust-lang.org/std/primitive.u32.html#method.from_le_bytes)

**À lire — Format :**
- [0xRick part 2 — DOS Header, DOS Stub, Rich Header](https://0xrick.github.io/win-internals/pe3/)
- [0xRick part 3 — NT Headers](https://0xrick.github.io/win-internals/pe4/) (le « File Header » = le COFF File Header de Microsoft)
- [Microsoft — MS-DOS stub et signature](https://learn.microsoft.com/en-us/windows/win32/debug/pe-format#ms-dos-stub-image-only)
- [Microsoft — COFF File Header](https://learn.microsoft.com/en-us/windows/win32/debug/pe-format#coff-file-header-object-and-image)

**Livrable :**
- [x] Rejet d'un fichier qui n'est pas un PE
- [x] Champs du File Header identiques à PE-bear

---

## Étape 3 — Le moteur générique (`core/`)

Déplacer `read_*` dans `core/reader.rs`, puis écrire `core/part.rs` : un header est décrit par une table de `FieldDef`, lue par une seule fonction `parse_part` qui produit un `Part`.

**Concepts Rust :** enums avec données (`Value::Word(u16)`), `match` exhaustif, `const` et tableaux statiques (`&'static [FieldDef]`), `&'static str`, `derive(Clone, Copy, Debug)`, visibilité `pub` des champs, `checked_add`.

**À lire :**
- [Rust Book 6.1 — Enums avec données](https://doc.rust-lang.org/book/ch06-01-defining-an-enum.html)
- [Rust Book 6.2 — match](https://doc.rust-lang.org/book/ch06-02-match.html)
- [Rust Book 6.3 — if let](https://doc.rust-lang.org/book/ch06-03-if-let.html)
- [Rust Book 3.1 — Constantes](https://doc.rust-lang.org/book/ch03-01-variables-and-mutability.html#constants)
- [Rust Book 10.3 — La lifetime 'static](https://doc.rust-lang.org/book/ch10-03-lifetime-syntax.html#the-static-lifetime)
- [u32::checked_add](https://doc.rust-lang.org/std/primitive.u32.html#method.checked_add)

**Livrable :**
- [ ] `Kind` (avec `Bytes(usize)` pour les noms de sections), `FieldDef`, `Value`, `Part { name, offset, fields }`
- [ ] `parse_part` + helpers `Part::get` / `Part::get_usize` / `Value::as_u64`
- [ ] Ton affichage de l'étape 2 reproduit avec `FILE_HEADER` + `parse_part`

---

## Étape 4 — Layouts PE complets et `PeFile`

Déclarer tous les headers dans `pe/layouts.rs` et assembler `PeFile` : DOS, File Header, Optional Header (layout choisi selon `Magic`), Data Directories, Section Table.

**Concepts Rust :** `struct`, `impl`, fonctions associées (`PeFile::parse`), `&self`, `Vec<Part>`, itérateurs + `collect::<Option<Vec<_>>>()`, traits `Display` / formatage.

**À lire — Rust :**
- [Rust Book 5.1 — Définir des structs](https://doc.rust-lang.org/book/ch05-01-defining-structs.html)
- [Rust Book 5.3 — Méthodes](https://doc.rust-lang.org/book/ch05-03-method-syntax.html)
- [Rust Book 18.1 — Rust et la programmation objet](https://doc.rust-lang.org/book/ch18-01-what-is-oo.html)
- [Rust Book 13.2 — Itérateurs](https://doc.rust-lang.org/book/ch13-02-iterators.html)
- [std::fmt::Display](https://doc.rust-lang.org/std/fmt/trait.Display.html) · [Syntaxe de formatage](https://doc.rust-lang.org/std/fmt/index.html#syntax)

**À lire — Format :**
- [0xRick part 3 — NT Headers](https://0xrick.github.io/win-internals/pe4/)
- [0xRick part 4 — Data Directories, Section Headers et Sections](https://0xrick.github.io/win-internals/pe5/)
- [Microsoft — Optional Header](https://learn.microsoft.com/en-us/windows/win32/debug/pe-format#optional-header-image-only)
- [Microsoft — Data Directories](https://learn.microsoft.com/en-us/windows/win32/debug/pe-format#optional-header-data-directories-image-only)
- [Microsoft — Section Table](https://learn.microsoft.com/en-us/windows/win32/debug/pe-format#section-table-section-headers)

**Livrable :**
- [ ] `DOS_HEADER`, `FILE_HEADER`, `OPTIONAL_HEADER_32`, `OPTIONAL_HEADER_64`, `DATA_DIRECTORY`, `SECTION_HEADER`
- [ ] `PeFile { data, dos_header, file_header, optional_header, data_directories, sections }`
- [ ] Dump complet identique à PE-bear sur un PE32 (.NET) et un PE32+ (natif x64)

---

## Étape 5 — Gestion d'erreurs

Remplacer `Option` et les `expect` par un vrai type d'erreur, pour qu'un fichier malformé donne un message précis.

**Concepts Rust :** `Result<T, E>`, `?`, `enum Error` (`NotPe`, `Truncated { offset }`, `Io(...)`), trait `From`, `ok_or`, `main` qui renvoie un `Result` ou un `ExitCode`.

**À lire :**
- [Rust Book 9.2 — Result et l'opérateur ?](https://doc.rust-lang.org/book/ch09-02-recoverable-errors-with-result.html)
- [Rust Book 9.3 — panic! ou pas ?](https://doc.rust-lang.org/book/ch09-03-to-panic-or-not-to-panic.html)
- [Rust by Example — Définir un type d'erreur](https://doc.rust-lang.org/rust-by-example/error/multiple_error_types/define_error_type.html)
- [Rust by Example — `?` avec plusieurs types d'erreurs](https://doc.rust-lang.org/rust-by-example/error/multiple_error_types/reenter_question_mark.html)
- [std::error::Error](https://doc.rust-lang.org/std/error/trait.Error.html) · [Option::ok_or](https://doc.rust-lang.org/std/option/enum.Option.html#method.ok_or)

**Livrable :**
- [ ] `error.rs` avec ton `enum Error`, utilisé dans `core` et `pe`
- [ ] Plus aucun `unwrap` / `expect` hors de `main`

---

## Étape 6 — RVA → offset et données des sections

Convertir n'importe quelle RVA en offset fichier, et obtenir le contenu d'une section en slice du buffer (sans copie).

**Concepts Rust :** closures, `Iterator::find`, `Option` chaînés (`map`, `and_then`), méthodes qui renvoient une référence vers `self.data`.

**À lire :**
- [Rust Book 13.1 — Closures](https://doc.rust-lang.org/book/ch13-01-closures.html)
- [Iterator::find](https://doc.rust-lang.org/std/iter/trait.Iterator.html#method.find) · [Option::and_then](https://doc.rust-lang.org/std/option/enum.Option.html#method.and_then)
- [0xRick lab 1 — Writing a PE Parser](https://0xrick.github.io/win-internals/pe8/) (pour comparer ton approche)

**Livrable :**
- [ ] `PeFile::rva_to_offset` et `PeFile::section_data`
- [ ] Offset du CLI header affiché (son premier `u32` vaut `0x48`)

---

## Étape 7 — CLI header et streams .NET (`dotnet/`)

Construire `DotNetFile::from_pe(&PeFile)`, lire le CLI header, le metadata root (`BSJB`), les stream headers, et lire une chaîne dans `#Strings`.

**Concepts Rust :** lifetimes sur les structs (`StringsHeap<'a> { data: &'a [u8] }`), `&'a str` sans copie, `std::str::from_utf8`, `String::from_utf16` pour `#US`.

**À lire — Rust :**
- [Rust Book 10.3 — Lifetimes](https://doc.rust-lang.org/book/ch10-03-lifetime-syntax.html) (« Lifetime Annotations in Struct Definitions »)
- [std::str::from_utf8](https://doc.rust-lang.org/std/str/fn.from_utf8.html) · [String::from_utf16](https://doc.rust-lang.org/std/string/struct.String.html#method.from_utf16)

**À lire — Format (ECMA-335, partition II) :**
- §II.25.3.3 — CLI header
- §II.24.2.1 — Metadata root (`BSJB`, version, nombre de streams)
- §II.24.2.2 — Stream header (offset, taille, nom aligné sur 4 octets)
- §II.24.2.3 à §II.24.2.5 — Heaps `#Strings`, `#US`, `#Blob`, `#GUID`
- [dnlib/src/DotNet/MD](https://github.com/0xd4d/dnlib/tree/master/src/DotNet/MD) : `ImageCor20Header.cs`, `MetadataHeader.cs`, `StreamHeader.cs`, `StringsStream.cs`

**Livrable :**
- [ ] CLI header et version du runtime (ex. `v4.0.30319`) affichés
- [ ] Liste des streams avec offset et taille, identique à dnSpy

---

## Étape 8 — Tables de métadonnées

Décoder le stream `#~` : en-tête, bitmask `Valid`, nombre de lignes, tailles d'index variables (2 ou 4 octets), coded indexes. Premier jalon : le nom du module, puis la liste `Namespace.Type`.

**Concepts Rust :** traits, génériques, newtypes (`TypeDefId(u32)`), opérations sur les bits.

**À lire — Rust :**
- [Rust Book 10.1 — Génériques](https://doc.rust-lang.org/book/ch10-01-syntax.html)
- [Rust Book 10.2 — Traits](https://doc.rust-lang.org/book/ch10-02-traits.html)
- [Rust by Example — Newtype](https://doc.rust-lang.org/rust-by-example/generics/new_types.html)

**À lire — Format (ECMA-335, partition II) :**
- §II.24.2.6 — Stream `#~` et coded indexes
- §II.22 — Les tables : Module (§II.22.30), TypeDef (§II.22.37), TypeRef (§II.22.38), Field (§II.22.15), MethodDef (§II.22.26)
- [dnlib/src/DotNet/MD](https://github.com/0xd4d/dnlib/tree/master/src/DotNet/MD) : `TablesStream.cs`, `DotNetTableSizes.cs`, `CodedToken.cs`

**Livrable :**
- [ ] Nombre de lignes par table, identique à dnSpy
- [ ] Nom du module et liste des types `Namespace.Nom`

---

## Étape 9 — Tests

Figer ce qui marche : chaque bug corrigé sur un binaire malformé devient un test.

**Concepts Rust :** `#[test]`, `assert_eq!`, tests unitaires vs tests d'intégration (`tests/`), `include_bytes!`.

**À lire :**
- [Rust Book 11.1 — Écrire des tests](https://doc.rust-lang.org/book/ch11-01-writing-tests.html)
- [Rust Book 11.3 — Organisation des tests](https://doc.rust-lang.org/book/ch11-03-test-organization.html)
- [include_bytes!](https://doc.rust-lang.org/std/macro.include_bytes.html)

**Livrable :**
- [ ] Fixtures : une DLL .NET, un binaire natif x64, un fichier tronqué
- [ ] `cargo test` vérifie headers, sections, streams et liste des types

---

## Branche natif (`pe/directories/`) — après l'étape 9

Chaque directory pointe vers ses propres structures : réutiliser le moteur `core` pour leurs layouts.

| # | Directory | Ce que ça apporte | À lire |
|---|---|---|---|
| N1 | Import (1), IAT (12) | DLL et fonctions utilisées | [0xRick part 5](https://0xrick.github.io/win-internals/pe6/) · [Microsoft — .idata](https://learn.microsoft.com/en-us/windows/win32/debug/pe-format#the-idata-section) |
| N2 | Export (0) | Fonctions exposées par une DLL | [Microsoft — .edata](https://learn.microsoft.com/en-us/windows/win32/debug/pe-format#the-edata-section-image-only) |
| N3 | Base Relocation (5) | Adresses à corriger si chargé ailleurs | [0xRick part 6](https://0xrick.github.io/win-internals/pe7/) · [Microsoft — .reloc](https://learn.microsoft.com/en-us/windows/win32/debug/pe-format#the-reloc-section-image-only) |
| N4 | TLS (9) | Callbacks exécutés avant l'entry point | [Microsoft — .tls](https://learn.microsoft.com/en-us/windows/win32/debug/pe-format#the-tls-section) |
| N5 | Debug (6) | Chemin du PDB | [Microsoft — .debug](https://learn.microsoft.com/en-us/windows/win32/debug/pe-format#the-debug-section) |

Champs de headers à exploiter en natif : `Machine`, `Characteristics`, `AddressOfEntryPoint`, `ImageBase`, `Subsystem`, `DllCharacteristics`, et `Name` / `Characteristics` des sections (permissions RWX).

**Livrable :**
- [ ] Liste des imports par DLL, identique à PE-bear
- [ ] Liste des exports d'une DLL native

---

## Bonus — Détection du code natif dans un assembly .NET

Objectif : répondre à « ce binaire .NET contient-il du code natif, et où ? ». Les décompilateurs (ILSpy, dnSpy) montrent l'IL, alors que c'est parfois du code natif qui s'exécute.

À faire après les étapes 7 et 8 (les VTableFixups contiennent des tokens, qu'on ne sait résoudre qu'avec les tables).

| Indice | Où le lire | Ce que ça signale |
|---|---|---|
| Flag `ILONLY` absent | CLI header, `Flags` (`0x1`) | L'assembly contient autre chose que de l'IL (C++/CLI, mixte) |
| `ManagedNativeHeader` non nul | CLI header | Code ReadyToRun : méthodes précompilées en natif, à côté de l'IL. Le natif peut diverger de l'IL sur un binaire trafiqué |
| `VTableFixups` non nul | CLI header | Assembly mixte C++/CLI, ou DLL .NET qui exporte des fonctions natives (DllExport) |
| Export Table non vide | Data Directory index 0 | Exports natifs d'une DLL .NET |
| `CodeManagerTable` / `ExportAddressTableJumps` non nuls | CLI header | Réservés, toujours à 0 : une valeur non nulle signale un binaire anormal |

**Étapes :**
1. Signaler les indices ci-dessus dans le dump (simples lectures de champs déjà parsés)
2. Parser les VTableFixups : tableau d'entrées `RVA` (DWORD), `Count` (WORD), `Type` (WORD), qui pointent vers des tokens de méthodes
3. Parser le header ReadyToRun et lister les méthodes précompilées

**À lire :**
- ECMA-335 §II.25.3.3 — CLI header et ses sous-sections (flags, VTableFixups)
- [Format ReadyToRun (dépôt dotnet/runtime)](https://github.com/dotnet/runtime/blob/main/docs/design/coreclr/botr/readytorun-format.md)

**Livrable :**
- [ ] Le dump affiche une section « Code natif » avec les indices trouvés
- [ ] Liste des VTableFixups et des méthodes ReadyToRun sur un binaire de test (build avec `PublishReadyToRun=true`)

---

## Et ensuite (.NET)

1. Signatures (types des champs et des méthodes) — ECMA-335 §II.23.2
2. Corps des méthodes et IL — ECMA-335 §II.25.4
3. Modèle objet (`dotnet/model/`) : TypeDef, MethodDef, Field reliés entre eux
4. Résolution des `TypeRef` entre assemblies — AssemblyRef (§II.22.5), ExportedType (§II.22.14)
5. Générateur de bindings typés pour un binaire donné (voir `IDEAS.md`)
