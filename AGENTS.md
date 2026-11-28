# 工程约束

本文件是本仓库唯一的项目约束来源；`.codebuddy/rules/project.mdc` 仅指回这里。开工前必读 `AGENTS.local.md`（本机专属内容，不入库，模板 `AGENTS.local.example.md`），缺失时先询问用户。

## 结构

- `src/EmmyLuaDocxgen`：生成器主体（CLI、配置、程序集加载、注解模型、输出）。
- `tests/EmmyLuaDocxgen.Tests`：xunit v3 测试与 `Snapshots/` 端到端快照。
- `Example`：示例类库与 `demo.lua`；根目录 `config.jsonc` 指向其 Debug 产物。该工程目标框架固定为 `net8.0`，与生成器的 `net10.0` 不同，未经要求不要改动。
- 包版本集中在 `Directory.Packages.props`，`PackageReference` 只写包名，不写版本。

## 领域约束

- 注解语法以 `lua-language-server` 的 `script/parser/luadoc.lua` 为准，成员形态以 MoonSharp 的 `StandardUserDataDescriptor` 等描述符实现为准；两者是只读参考源，不得改动其所在目录。
- 生成物是供 LuaLS 索引的 `---@meta` 定义文件：类型挂在 `CS.` 前缀下，`---@class` 必须紧跟同名 `CS.Namespace.Type = {}` 声明（LuaLS 依赖该绑定推导成员），成员声明排在其后。
- 生成的 `.lua` 固定 `LF` 换行，保证各平台输出一致；`.gitattributes` 已固化该规则。

## 代码

- .NET 10 / 最新 C# 特性，集合表达式、模式匹配、record、FrozenDictionary、主构造函数；file-scoped namespace、可空标注、PascalCase 成员、camelCase 局部变量、显式 `StringComparison`，不为旧语法让路。
- 源码不写任何注释与 docstring，改动触及的旧注释一并删除。
- 不新增文档文件；`README.md` 与 `README.zh-CN.md` 仅在需求明确要求时同步更新。
- 不保留旧代码、兼容层与迁移逻辑，破坏性变更直接替换。
- 跨平台（Linux / macOS / Windows），不依赖单一操作系统。
- 除 AI 会话与本地化文本外，一律使用英文。

## 质量

- 改完跑 `dotnet build`，要求 0 警告 0 错误；`TreatWarningsAsErrors` 已开启，不允许以抑制警告收场。
- 跑 `dotnet test`，全部通过；改动生成结果时必须同步 `tests/EmmyLuaDocxgen.Tests/Snapshots`。
- 用 `dotnet run --project src/EmmyLuaDocxgen/EmmyLuaDocxgen.csproj -- config.jsonc` 跑通示例，确认 `output/` 正常生成。

## 提交

- 每完成一批完整的改动立即在当前分支下提交，不推送。
- 每批改动先递增 `src/EmmyLuaDocxgen/EmmyLuaDocxgen.csproj` 版本号（`x.x.x`，主、次、修订，升哪一位由改动本身决定）；仅文档、测试或格式化等不改变行为的改动不递增版本。
- 提交 message 首行 `改动源 + 版本号 + 类型 + 摘要`，版本号取本批改动后的版本（未递增时沿用当前版本）；类型如 `feat`、`fix`、`refactor`、`docs`、`test`，正文逐行列出本批改动。
