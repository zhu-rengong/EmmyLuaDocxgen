**[English](./README.md) | 简体中文**

# EmmyLua 文档生成器

通过加载 C# 程序集，将其中的类型转换为遵循 [MoonSharp](https://github.com/moonsharp-devs/moonsharp/) 和 [LuaLS](https://github.com/LuaLS/lua-language-server) 标准的 [EmmyLua](https://emmylua.github.io/index.html) 文档。

## 功能特性

- 基于 .NET 反射加载 DLL 程序集
- 类型声明
  - `@class name: base, interface, ...`: 类与接口，只保留 `System.Object`/`System.ValueType` 之外的基类与同一程序集内声明的接口
  - `@enum name`: 枚举，映射为常量成员表
  - `@alias name fun(...)`: 委托类型
- 成员呈现遵循 MoonSharp 运行期暴露方式
  - `constructor`: 生成为 `__new` 成员，重载由 `@overload` 描述
  - `method`: 实例方法用 `:` 声明（隐式 self），静态方法用 `.`；支持重载、`async`、可选参数、可变参数与 `out` 参数
  - `property`: 生成为 `@field`，读写能力与 CLR 属性一致
  - `indexer`: 生成为 `@field [keyType] valueType`
  - `@operator`: 运算符重载，支持 `add`, `sub`, `mul`, `div`, `unm`
- 注解覆盖
  - `@param`、`@return`、`@generic`、`@overload`、`@field`、`@operator`、`@nodiscard`、`@async`、`@deprecated`、`@meta`
  - 成员访问修饰符：`@private`、`@protected`、`@package`
- 复合类型映射
  - `TValue this[TKey idx]`: `{ [TKey]: TValue }`
  - `IEnumerable<T>`, `IEnumerator<T>`: `fun(): T`
  - `Nullable<T>`: `T|nil`
  - 对于无法识别的`userdata`，会被映射为复合类型以提供更精确的代码提示

## 使用方法

### 1. 创建配置文件

创建 JSONC 配置文件（参考 `config.jsonc`），支持注释与尾逗号：

```jsonc
{
  // 要加载的程序集
  "assemblies": [
    {
      "path": "path/to/assembly.dll",
      "types": [
        "Namespace.Type1",
        "Namespace.Type2",
        "*"
      ],
    }
  ],
  "outputDir": "output"
}
```

#### 配置说明

- `assemblies` - 要加载的程序集列表
  - `path` - DLL 文件路径（支持相对或绝对路径；相对路径以当前工作目录为基准）
  - `types` - 要生成文档的类型列表（不支持泛型）
    - `"NS1.NS2.ClassName"` - 指定完整类型名
    - `"NS1.NS2.ClassName+NestedClass"` - 嵌套类型
    - `"NS1.NS2.*"` - 命名空间下的全部类型
- `outputDir` - 输出目录（默认为 "output"）

### 2. 运行生成器

```bash
dotnet run -- config.jsonc
```

### 3. 试用内置示例

仓库在 `Example/` 下提供了示例类库，并附带可直接使用的 `config.jsonc`：

```bash
# 1) 构建示例类库
dotnet build Example/Example.csproj

# 2) 生成注解（在仓库根目录执行）
dotnet run --project src/EmmyLuaDocxgen/EmmyLuaDocxgen.csproj -- config.jsonc
```

生成结果位于 `output/Example/Example/Core.lua`、`output/Example/Example/Battle.lua` 与 `output/global.lua`。用支持 LuaLS 的编辑器打开 `Example/demo.lua` 即可查看补全与悬停提示；`.luarc.json` 关闭了 gitignore 过滤，使被忽略的 `output/` 目录仍能被索引。

示例覆盖枚举、类/接口/继承、嵌套类型、静态类、结构体、字段、属性、索引器、重载、泛型方法、可选与可变参数、构造器、运算符、委托、Nullable、数组、泛型集合、访问修饰符、异步方法与 Lua 关键字转义。

### 4. 生成示例
- [潜渊症Lua注解](https://github.com/zhu-rengong/Barotrauma-Lua-Annotations)

## 依赖项

- .NET 8.0 或更高版本

## 注意事项
- 生成的文档使用 `CS.` 前缀命名空间，与 xLua 保持一致
- `CS.Namespace.Type` 代表 LuaCs 中 `LuaUserData.CreateStatic("Namespace.Type")` 返回的静态 userdata，因此实例通过 `CS.Namespace.Type.__new(...)` 创建
- 实例成员用 `:` 调用，静态成员用 `.`；MoonSharp 在方法调用时跳过首个 `self`，两种写法在运行期都成立
- 不再生成 `get_`/`set_` 访问器 stub，属性通过其 `@field` 读写
- 泛型方法把类型实参作为前置参数，命名为 `generic0`、`generic1`…，与 MoonSharp 的 `GenericMethodMemberDescriptor` 一致
- Lua 关键字会自动转义（如 `and` 转为 `__and__`）
- 除了关键泛型外，均会被映射为 `userdata`
- 编译器生成的成员会被自动过滤
- 运算符重载的第一个参数类型必须与声明类相同
- 不支持多维索引器
- 输出固定使用 `LF` 换行，保证各平台生成结果一致
