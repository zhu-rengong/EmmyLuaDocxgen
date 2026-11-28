# 工程约束

本文件是本仓库唯一的项目约束来源；`.codebuddy/rules/project.mdc` 仅指回这里。开工前必读 `AGENTS.local.md`（本机专属内容，不入库，模板 `AGENTS.local.example.md`），缺失时先询问用户。

## 代码

- .NET 8 / C# 12 现代特性，集合表达式、模式匹配、record、FrozenDictionary、主构造函数；file-scoped namespace、可空标注、PascalCase 成员、camelCase 局部变量、显式 `StringComparison`，不为旧语法让路。
- 不写任何注释与 docstring，改动触及的旧注释一并删除；不写 README 与文档。
- 不保留旧代码、兼容层与迁移逻辑，破坏性变更直接替换。
- 跨平台（Linux / macOS / Windows），不依赖单一操作系统。
- 除了AI会话、本地化文本，一律使用英文。

## 质量

- 改完跑 `dotnet build`，要求 0 警告 0 错误，并测试示例工程，全部通过即止。

## 提交

- 每完成一批完整的改动立即在当前分支下提交，不推送。
- 每批改动先递增 `EmmyLuaDocxgen.csproj` 版本号（`x.x.x`，主、次、修订，升哪一位由改动本身决定）；无关改动不递增版本。
- 提交message首行`改动源 + 新版本号 + 类型 + 摘要`，正文逐行列出本批改动。

