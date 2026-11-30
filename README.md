**English | [简体中文](./README.zh-CN.md)**

# EmmyLua Doc Generator

Loads C# assemblies and converts their types into [EmmyLua](https://emmylua.github.io/index.html) definition files that follow the runtime shape of [MoonSharp](https://github.com/moonsharp-devs/moonsharp/) and the annotation rules of [LuaLS](https://github.com/LuaLS/lua-language-server), so that editors can provide completion, hover and signature hints.

## Requirements

- .NET 10 SDK

## Features

### Type declarations

- `@class name<T>: base<T>, interface<T>, ...`: Classes, interfaces and structs; generic parameters and generic base types are supported. Base classes (including `System.Object` and `System.ValueType`) and interfaces declared in the same assembly are kept; `System.Enum`, `System.Delegate` and `System.MulticastDelegate` are omitted
- `@enum name`: Enums, mapped as a table of constant members; member values keep their full 64-bit range and are ordered by their unsigned bit pattern
- `@alias name<T> fun(...)`: Delegate types; generic delegates produce aliases with generic parameters
- `@operator`: Operator overloads, supports `add`, `sub`, `mul`, `div`, `unm`

### Member shape

Members are emitted the way MoonSharp's `StandardUserDataDescriptor` exposes them:

| CLR member | Generated shape |
| --- | --- |
| Constructor | `function CS.Ns.Type.__new(...) end`, extra signatures via `@overload` |
| Constructor call | Class declarations get `---@overload fun(...): Ns.Type`, enabling `CS.Ns.Type(...)` fast construction |
| Method (instance or static) | `function CS.Ns.Type.Method(...) end` |
| Property / field | `---@field [visibility] Name type` |
| Indexer | `---@field [keyType] valueType` |

- Supports overloads, `async`, every generic method (including interface-constrained and unconstrained ones), optional parameters, `params` variadic parameters and `out` parameters (moved into `@return`)
- A method is marked `@async` when it carries `AsyncStateMachineAttribute` or returns `Task`, `Task<T>`, `ValueTask` or `ValueTask<T>`
- Overloads that share a name and an accessibility are merged into a single declaration (the primary signature is the one with the fewest parameters, the rest follow as `@overload`); same-name methods whose accessibility differs, such as an explicit interface implementation next to a public method, stay separate so every `@private`/`@protected`/`@package` marker is preserved
- Constructors and static members of generic classes take the class type arguments as leading `generic0`, `generic1`, ... parameters; instance members rely on the receiver's instantiated type; a real parameter that would collide with those synthetic names is renamed with a numeric suffix
- Types with public constructors also get constructor-call `@overload` signatures, so `CS.Ns.Type(...)` is equivalent to `CS.Ns.Type.__new(...)`
- No `get_`/`set_` accessor stubs are emitted, properties are read and written through their `@field`

### Annotations

`@meta`, `@class`, `@enum`, `@alias`, `@field`, `@operator`, `@generic`, `@overload`, `@param`, `@return`, `@nodiscard`, `@async`, `@deprecated`, `@private`, `@protected`, `@package`

### Type mapping

- Generic types use their full generic name, for example `List<int>` becomes `System.Collections.Generic.List<System.Int32>` and `Task<int>` becomes `System.Threading.Tasks.Task<System.Int32>`
- CLR primitives keep their CLR names (`System.Boolean`, `System.SByte`...`System.UInt64`, `System.Single`/`System.Double`/`System.Decimal`, `System.Char`/`System.String`) and their declarations additionally inherit the Lua primitive they map to (`boolean`, `integer`, `number`, `string`), so Lua values stay assignable in the primitive-to-CLR direction
- External types that are not generated (including `System.DateTime`, `System.Exception`, external generics and generic constraints) receive empty `---@class` stubs in `global.lua`, with generic parameters when needed, so their names resolve; their members remain unknown
- `Nullable<T>`: `T | nil`
- Delegate types: `fun(...)`; generic delegate declarations also produce `@alias name<T>`
- `object` is emitted as `System.Object`; only pointers, function pointers and types without a usable name fall back to `userdata`

## Usage

### 1. Create a configuration file

Create a JSONC configuration file (see `config.jsonc` at the repository root). Comments and trailing commas are supported:

```jsonc
{
  // Assemblies to load
  "assemblies": [
    {
      // DLL path, relative or absolute
      "path": "path/to/assembly.dll",

      // Type filters
      "types": [
        "Namespace.Type1",
        "Namespace.GenericType`1",
        "Namespace.*",
        "*"
      ],
    },
  ],

  // Output directory, defaults to "output"
  "outputDir": "output",
}
```

#### Configuration reference

- `assemblies` - Assemblies to load, at least one entry
  - `path` - Path to the DLL file (relative paths are resolved against the current working directory); the `runtime:` prefix resolves against the current .NET runtime directory, e.g. `runtime:System.Private.CoreLib.dll`
  - `includeNonPublic` - Whether to include non-public members, defaults to `true`; the BCL sample entries set it to `false` so only public API is generated
  - `types` - Types to generate, at least one filter
    - `"NS1.NS2.ClassName"` - Full type name
    - `"NS1.NS2.ClassName+NestedClass"` - Nested type
    - ``"NS1.NS2.GenericType`1"`` - Generic type, using the CLR name with backtick arity
    - `"NS1.NS2.*"` - Every type in the namespace, including generic definitions
    - `"*"` - Every type in the assembly, including generic definitions
- `outputDir` - Output directory (defaults to `output`, can be overridden with `--output`)

### 2. Run the generator

```bash
# From the repository root
dotnet run --project src/EmmyLuaDocxgen/EmmyLuaDocxgen.csproj -- config.jsonc

# With an explicit config, output directory and verbose logging
dotnet run --project src/EmmyLuaDocxgen/EmmyLuaDocxgen.csproj -- --config config.jsonc --output out --verbose
```

| Argument | Description |
| --- | --- |
| `config` | Configuration file path (positional) |
| `-c`, `--config` | Configuration file path (alternative to the positional argument) |
| `-o`, `--output` | Overrides `outputDir` from the configuration file |
| `-v`, `--verbose` | Enables debug logging |

### 3. Output layout

One file per namespace, placed under the assembly name; the root `global.lua` declares the `CS` namespace tree:

```
output/
├── Example/
│   ├── -.lua
│   └── Example/
│       ├── Battle.lua
│       ├── Core.lua
│       ├── Delegates.lua
│       ├── Enums.lua
│       ├── Mapping.lua
│       ├── Members.lua
│       ├── Types.lua
│       └── Namespaces/
│           └── Deep/
│               └── Inner.lua
├── Example.Second/
│   └── Example/
│       ├── Core.lua
│       └── Second.lua
├── System.Collections/
│   └── System/
│       └── Collections/
│           └── Generic.lua
├── System.Collections.Concurrent/
│   └── System/
│       └── Collections/
│           └── Concurrent.lua
├── System.ComponentModel/
│   └── System.lua
├── System.Console/
│   └── System.lua
├── System.Private.CoreLib/
│   ├── System.lua
│   └── System/
│       ├── Collections.lua
│       ├── Collections/
│       │   ├── Concurrent.lua
│       │   ├── Generic.lua
│       │   └── ObjectModel.lua
│       ├── Diagnostics.lua
│       ├── IO.lua
│       ├── Numerics.lua
│       ├── Reflection.lua
│       ├── Runtime/
│       │   └── CompilerServices.lua
│       ├── Text.lua
│       ├── Threading.lua
│       └── Threading/
│           └── Tasks.lua
├── System.Private.Uri/
│   └── System.lua
├── System.Text.RegularExpressions/
│   └── System/
│       └── Text/
│           └── RegularExpressions.lua
└── global.lua
```

- Every file starts with `---@meta`, followed by the source assembly and namespace
- Types live under the `CS.` prefix, e.g. `CS.Example.Core.Vector2Int`
- Types without a namespace are written to `output/<assembly>/-.lua`
- Namespaces shared by several assemblies are written under each assembly directory and merged once in `global.lua`
- `global.lua` ends with empty `---@class` stubs for external types that are not generated (generic stubs keep their type parameters), which removes LuaLS `undefined-doc-name`/`undefined-doc-class`; stubs do not emit `CS.` tables, and accessing their members may still produce `undefined-field`

### 4. Try the bundled example

The repository ships with two sample assemblies (`Example/` and `Example.Second/`), a broad set of common BCL types loaded through `runtime:` paths (`System.Private.CoreLib`, `System.Collections`, `System.Collections.Concurrent`, `System.ComponentModel`, `System.Console`, `System.Private.Uri`, `System.Text.RegularExpressions`), and a ready-to-use `config.jsonc`:

```bash
# 1) Build both sample assemblies
dotnet build Example/Example.csproj
dotnet build Example.Second/Example.Second.csproj

# 2) Generate the annotations (run from the repository root)
dotnet run --project src/EmmyLuaDocxgen/EmmyLuaDocxgen.csproj -- config.jsonc
```

The generated files are written under `output/Example/`, `output/Example.Second/` and the BCL assembly directories together with the merged `output/global.lua`; the full tree is listed in the output layout above. Open `Example/demo.lua` in an editor with LuaLS to see completions and hover hints; the root `.luarc.json` disables gitignore filtering so the ignored `output/` directory is still indexed.

The sample covers, with several examples per scenario:

- Type shapes: sealed, abstract, static, struct, interface inheritance, external base types, generic classes/interfaces/structs, nested generic types, generic base types and types without a public constructor
- Enums: explicit and negative values, duplicate value aliases, `byte` flags, `long` backing type, empty enums and nested enums
- Delegates: void, value returning, optional parameters, variadic parameters, generic delegate aliases, generic delegates used as member types and nested delegate declarations
- Members: auto/get-only/private-setter/static/init/computed/virtual/override/abstract properties; const, static readonly and enum/delegate typed fields; integer, string and enum keyed indexers; class and struct operators; constructor overloads; visibility annotations; explicit interface implementations
- Methods: overloads, `ref`/`in` parameters, multiple `out` parameters, generic methods with class/reference type/struct/interface and no constraints, instance and static generic methods on generic classes, `async` `Task`/`Task<T>`/`ValueTask`/`ValueTask<T>`/`void`, optional and variadic parameters and Lua keyword escaping
- Type mapping: every primitive type, jagged and nullable arrays, delegate arrays, `List<T>`/`Dictionary<TKey, TValue>`/`HashSet<T>`/`Queue<T>`/`Stack<T>`/`IReadOnlyList<T>`/`IEnumerable<T>`/`IEnumerator<T>`, key-value pairs, tuples, external CLR types and full generic names
- Namespaces and assemblies: three level deep namespaces, root namespace types written to `-.lua`, two assemblies and a namespace shared by both

The following declarations are intentionally kept in the sample to document what the generator ignores: multidimensional indexers, non-public constructors, operators whose first operand is not the declaring type, and interfaces or base types declared in other assemblies.

### 5. Generated example

- [Barotrauma Lua Annotations](https://github.com/zhu-rengong/Barotrauma-Lua-Annotations)

## Repository layout

```
├── src/EmmyLuaDocxgen/          Generator (CLI, configuration, assembly loading, annotation model, output)
├── tests/EmmyLuaDocxgen.Tests/  Unit tests and end-to-end snapshots
├── Example/                     Sample library and demo.lua
├── Example.Second/              Second sample assembly for multi-assembly output
└── config.jsonc                 Sample configuration
```

Local verification:

```bash
dotnet build
dotnet test
```

## Notes

- Generated documentation uses the `CS.` prefix for namespaces, consistent with xLua
- `CS.Namespace.Type` stands for the static userdata that LuaCs returns from `LuaUserData.CreateStatic("Namespace.Type")`, so instances are created with `CS.Namespace.Type.__new(...)`
- All members are called with `.`, which is how LuaCs's own Lua code calls C# userdata; MoonSharp also accepts `:` at runtime because it skips the leading `self`, but the annotations declare the `.` form, so a `:` call is reported by LuaLS as an extra argument
- Generic methods take their type arguments as leading parameters named `generic0`, `generic1`, ... just like MoonSharp's `GenericMethodMemberDescriptor`
- Constructors and static members of generic classes use the same leading `generic0`, `generic1`, ... parameters, ordered as class type parameters first and method type parameters second; instance members resolve class type parameters from the receiver
- Class-level generic constraints cannot be expressed by LuaLS `@class` syntax and are omitted; `@generic` constraints on methods, constructors and static members prefer a base class, then an interface, `System.ValueType` for `struct` and `userdata` for `class`; constraints that reference their own type parameter (e.g. `INumberBase<T>`) cannot be resolved by LuaLS and are omitted
- Every external type that is not generated receives an empty `---@class` stub in `global.lua`, covering external generics, non-generic types, base classes and generic constraints; stubs are keyed by name and generic parameter count (so `Task` and `Task<T>` coexist), names resolve but their members remain unknown and may produce `undefined-field`; types whose stripped names collide across arities share one Lua name and emit a generation warning; when a generic type inherits from a non-generic type with the same Lua name, that base type is omitted to avoid LuaLS circular-inheritance warnings; fields shared by same-named classes are emitted once to avoid LuaLS duplicate-field warnings; instance methods of generic classes also receive class-generic `@generic` tags so their signatures do not reference undefined type parameters; static and instance methods with the same name are merged into one overload group so LuaLS does not infer the argument limit from a single declaration
- Only public instance constructors are emitted, so abstract types and types without a public constructor get no `__new`
- Lua keywords are automatically escaped (e.g., `and` becomes `__and__`)
- Pointer types and member types without a usable name fall back to `userdata`; `object` maps to `System.Object`
- Compiler-generated members and types are automatically filtered out
- The first parameter type for operator overloads must be the same as the declaring class
- Multidimensional indexers are not supported
- Output is written with `LF` line endings so generated files are identical on every platform
