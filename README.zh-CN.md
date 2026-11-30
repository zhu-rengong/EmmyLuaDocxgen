**[English](./README.md) | 简体中文**

# EmmyLua 文档生成器

加载 C# 程序集，把其中的类型转换为遵循 [MoonSharp](https://github.com/moonsharp-devs/moonsharp/) 运行期形态与 [LuaLS](https://github.com/LuaLS/lua-language-server) 注解规范的 [EmmyLua](https://emmylua.github.io/index.html) 定义文件，供编辑器的补全、悬停与签名提示使用。

## 运行要求

- .NET 10 SDK

## 功能特性

### 类型声明

- `@class name<T>: base<T>, interface<T>, ...`：类、接口与结构体；支持泛型参数与泛型基类型，保留基类（含 `System.Object` 与 `System.ValueType`）以及同一程序集内声明的接口，省略 `System.Enum`/`System.Delegate`/`System.MulticastDelegate`
- `@enum name`：枚举，映射为常量成员表；成员值保留完整 64 位范围，并按其无符号位模式排序
- `@alias name<T> fun(...)`：委托类型，泛型委托生成带泛型参数的别名
- `@operator`：运算符重载，支持 `add`、`sub`、`mul`、`div`、`unm`

### 成员呈现

成员形态与 MoonSharp `StandardUserDataDescriptor` 实际暴露的方式一致：

| CLR 成员 | 生成形态 |
| --- | --- |
| 构造器 | `function CS.Ns.Type.__new(...) end`，重载由 `@overload` 描述 |
| 构造器调用 | 类声明后追加 `---@overload fun(...): Ns.Type`，支持 `CS.Ns.Type(...)` 快速构造 |
| 方法（实例或静态） | `function CS.Ns.Type.Method(...) end` |
| 属性 / 字段 | `---@field [可见性] Name type` |
| 索引器 | `---@field [keyType] valueType` |

- 支持重载、`async`、全部泛型方法（含接口约束与无约束）、可选参数、`params` 可变参数与 `out` 参数（移入 `@return`）
- 方法带有 `AsyncStateMachineAttribute`，或返回 `Task`、`Task<T>`、`ValueTask`、`ValueTask<T>` 时标记 `@async`
- 同名、可访问性相同且 `async` 状态相同的重载合并为一条声明，参数最少的签名作为主签名，其余以 `@overload` 跟随；可访问性或 `async` 不同的同名方法保持独立声明，确保每条 `@private`/`@protected`/`@package`/`@async` 标记都不丢失
- 泛型类的构造器与静态成员把类泛型实参作为前置 `generic0`、`generic1`… 参数；实例成员依赖接收者实例化类型回代类泛型；真实参数与这些合成名冲突时追加数字后缀重命名
- 有公共构造器的类型会在类声明后输出构造调用 `@overload`，`CS.Ns.Type(...)` 与 `CS.Ns.Type.__new(...)` 等价
- 不再生成 `get_`/`set_` 访问器 stub，属性通过 `@field` 读写

### 注解覆盖

`@meta`、`@class`、`@enum`、`@alias`、`@field`、`@operator`、`@generic`、`@overload`、`@param`、`@return`、`@nodiscard`、`@async`、`@deprecated`、`@private`、`@protected`、`@package`

### 类型映射

- 泛型类型：输出完整泛型名，例如 `List<int>` 为 `System.Collections.Generic.List<System.Int32>`、`Task<int>` 为 `System.Threading.Tasks.Task<System.Int32>`
- CLR 基元类型保留原名（`System.Boolean`、`System.SByte`…`System.UInt64`、`System.Single`/`System.Double`/`System.Decimal`、`System.Char`/`System.String`），且这些类的声明会同时继承其对应的 Lua 基元类型（`boolean`、`integer`、`number`、`string`），使 Lua 原始值在「基元 → CLR」方向仍可赋值
- 未生成文档的外部类型（含 `System.DateTime`、`System.Exception`、外部泛型与泛型约束）会在 `global.lua` 中生成空 `---@class` 占位（泛型带类型参数），保证名字可解析；外部成员仍未知
- `Nullable<T>`：`T | nil`
- 委托类型：`fun(...)`；泛型委托定义同时生成 `@alias name<T>`
- `object` 输出为 `System.Object`；只有指针、函数指针与无法命名的类型才降级为 `userdata`

## 使用方法

### 1. 创建配置文件

创建 JSONC 配置文件（参考仓库根的 `config.jsonc`），支持注释与尾逗号：

```jsonc
{
  // 要加载的程序集
  "assemblies": [
    {
      // DLL 路径，支持相对路径与绝对路径
      "path": "path/to/assembly.dll",

      // 类型过滤器
      "types": [
        "Namespace.Type1",
        "Namespace.GenericType`1",
        "Namespace.*",
        "*"
      ],
    },
  ],

  // 输出目录，默认为 "output"
  "outputDir": "output",
}
```

#### 配置说明

- `assemblies` - 要加载的程序集列表，至少一项
  - `path` - DLL 文件路径（相对路径以运行生成器时的当前工作目录为基准）；`runtime:` 前缀表示当前 .NET 运行时目录，例如 `runtime:System.Private.CoreLib.dll`
  - `includeNonPublic` - 是否包含非公共成员，默认 `true`；BCL 示例配置设为 `false`，只生成 public API
  - `types` - 要生成文档的类型列表，至少一项
    - `"NS1.NS2.ClassName"` - 完整类型名
    - `"NS1.NS2.ClassName+NestedClass"` - 嵌套类型
    - ``"NS1.NS2.GenericType`1"`` - 泛型类型，使用 CLR 原名与反引号 arity
    - `"NS1.NS2.*"` - 命名空间下的全部类型（包括泛型定义）
    - `"*"` - 程序集中的全部类型（包括泛型定义）
- `outputDir` - 输出目录（默认为 `output`，可用 `--output` 覆盖）

### 2. 运行生成器

```bash
# 在仓库根目录执行
dotnet run --project src/EmmyLuaDocxgen/EmmyLuaDocxgen.csproj -- config.jsonc

# 指定配置、输出目录与详细日志
dotnet run --project src/EmmyLuaDocxgen/EmmyLuaDocxgen.csproj -- --config config.jsonc --output out --verbose
```

| 参数 | 说明 |
| --- | --- |
| `config` | 配置文件路径（位置参数） |
| `-c`, `--config` | 配置文件路径（与位置参数二选一） |
| `-o`, `--output` | 覆盖配置文件中的 `outputDir` |
| `-v`, `--verbose` | 输出调试级别日志 |

### 3. 输出结构

每个命名空间输出一个文件，路径由「程序集名 + 命名空间」决定；顶层 `global.lua` 提供 `CS` 命名空间树：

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

- 每个文件以 `---@meta` 开头，后跟来源程序集与命名空间注释
- 类型统一挂在 `CS.` 前缀的命名空间下，例如 `CS.Example.Core.Vector2Int`
- 无命名空间的类型输出为 `output/<程序集名>/-.lua`
- 多个程序集共用的命名空间按程序集分别写出，并在 `global.lua` 中合并为一条
- `global.lua` 末尾为未生成文档的外部类型输出空 `---@class` 占位（泛型带类型参数），消除 LuaLS 的 `undefined-doc-name`/`undefined-doc-class`；占位不输出 `CS.` 表，外部成员访问仍可能产生 `undefined-field`

### 4. 试用内置示例

仓库提供两个示例类库（`Example/` 与 `Example.Second/`）、一大批常见 BCL 类型（通过 `runtime:` 路径加载的 `System.Private.CoreLib`、`System.Collections`、`System.Collections.Concurrent`、`System.ComponentModel`、`System.Console`、`System.Private.Uri`、`System.Text.RegularExpressions`）以及可直接使用的 `config.jsonc`：

```bash
# 1) 构建两个示例类库
dotnet build Example/Example.csproj
dotnet build Example.Second/Example.Second.csproj

# 2) 生成注解（在仓库根目录执行）
dotnet run --project src/EmmyLuaDocxgen/EmmyLuaDocxgen.csproj -- config.jsonc
```

生成结果分别位于 `output/Example/`、`output/Example.Second/` 与 BCL 程序集目录，并合并写出 `output/global.lua`，完整目录树见上面的输出结构。用支持 LuaLS 的编辑器打开 `Example/demo.lua` 即可查看补全与悬停提示；仓库根的 `.luarc.json` 关闭了 gitignore 过滤，使被忽略的 `output/` 目录仍能被索引。

示例按场景分组，每类场景都有多个示例：

- 类型形态：sealed、abstract、static、结构体、接口继承、外部基类、泛型类/接口/结构体、嵌套泛型类型、泛型基类与无公共构造器的类型
- 枚举：显式值与负值、重复值别名、`byte` 标志位、`long` 底层、空枚举与嵌套枚举
- 委托：无返回值、有返回值、可选参数、可变参数、泛型委托别名、作为成员类型的泛型委托与嵌套委托声明
- 成员：自动/只读/私有 setter/静态/init/计算/虚/重写/抽象属性；const、static readonly 与枚举/委托类型字段；integer/string/枚举键索引器；类与结构体运算符；构造器重载；可见性注解；显式接口实现
- 方法：重载、`ref`/`in` 参数、多个 `out` 参数、class/引用类型/struct/接口/无约束的泛型方法、泛型类的实例与静态泛型方法、`async` 的 `Task`/`Task<T>`/`ValueTask`/`ValueTask<T>`/`void`、可选与可变参数、Lua 关键字转义
- 类型映射：全部基础类型、嵌套数组与可空数组、委托数组、`List<T>`/`Dictionary<TKey, TValue>`/`HashSet<T>`/`Queue<T>`/`Stack<T>`/`IReadOnlyList<T>`/`IEnumerable<T>`/`IEnumerator<T>`、键值对、元组、外部 CLR 类型与泛型完整名称
- 命名空间与程序集：三层深层命名空间、输出到 `-.lua` 的根命名空间类型、两个程序集与两端共用的命名空间

示例中还刻意保留了以下声明，用于说明生成器会忽略哪些形态：多维索引器、非公开构造器、首个操作数不是声明类型的运算符，以及其他程序集中声明的接口与基类型。

### 5. 生成示例

- [潜渊症 Lua 注解](https://github.com/zhu-rengong/Barotrauma-Lua-Annotations)

## 仓库结构

```
├── src/EmmyLuaDocxgen/          生成器主体（CLI、配置、程序集加载、注解模型、输出）
├── tests/EmmyLuaDocxgen.Tests/  单元测试与端到端快照
├── Example/                     示例类库与 demo.lua
├── Example.Second/              第二示例程序集（多程序集输出）
└── config.jsonc                 示例配置
```

开发校验：

```bash
dotnet build
dotnet test
```

## 注意事项

- 生成的文档使用 `CS.` 前缀命名空间，与 xLua 保持一致
- `CS.Namespace.Type` 代表 LuaCs 中 `LuaUserData.CreateStatic("Namespace.Type")` 返回的静态 userdata，因此实例通过 `CS.Namespace.Type.__new(...)` 创建
- 成员一律用 `.` 调用，这也是 LuaCs 自身 Lua 代码调用 C# userdata 的写法；MoonSharp 运行期也接受 `:`（会跳过首个 `self`），但注解按 `.` 声明，用 `:` 调用会被 LuaLS 判为多传一个实参
- 泛型方法把类型实参作为前置参数，命名为 `generic0`、`generic1`…，与 MoonSharp 的 `GenericMethodMemberDescriptor` 一致
- 泛型类的构造器与静态成员同样使用前置 `generic0`、`generic1`… 参数，顺序为“类泛型参数在前、方法泛型参数在后”；实例成员的类泛型由接收者实例化类型回代
- 类级泛型约束无法用 LuaLS 的 `@class` 语法表达，因此不会输出；方法、构造器与静态成员的 `@generic` 约束优先取基类，其次接口，`struct` 输出为 `System.ValueType`，`class` 输出为 `userdata`；若约束引用泛型参数自身（如 `INumberBase<T>`），LuaLS 无法解析，会省略该约束
- 未生成文档的外部类型全部在 `global.lua` 中输出空 `---@class` 占位，覆盖外部泛型、非泛型、基类与泛型约束；占位按名称和泛型参数个数区分（如 `Task` 与 `Task<T>` 并存），名字可解析但外部成员未知，可能新增 `undefined-field`；同名不同 arity 的类型在文档名上会去掉 arity，LuaLS 会合并到同一全局名，生成时会记录警告；若同名泛型类型与非泛型类型存在继承关系，会省略该同名基类型以避免 LuaLS 循环继承告警；同名字段在合并后的类中只保留一次，避免 LuaLS 重复字段告警；泛型类的实例方法会补上类泛型 `@generic` 标签，避免方法签名中的类型参数未定义；同名 static/instance 方法会合并到同一重载组，避免 LuaLS 按单个声明推断参数上限
- 只采集公共实例构造器，抽象类与无公共构造器的类型不生成 `__new`
- Lua 关键字会自动转义（如 `and` 转为 `__and__`）
- 指针类型与无法命名的成员类型会降级为 `userdata`；`object` 映射为 `System.Object`
- 编译器生成的成员与类型会被自动过滤
- 运算符重载的第一个参数类型必须与声明类相同
- 不支持多维索引器
- 输出固定使用 `LF` 换行，保证各平台生成结果一致
