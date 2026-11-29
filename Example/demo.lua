--- 使用 EmmyLuaDocxgen 生成注解的示例脚本。
--- 生成步骤（均在仓库根目录执行）：
---   1. dotnet build
---   2. dotnet run --project src/EmmyLuaDocxgen/EmmyLuaDocxgen.csproj -- config.jsonc
--- 生成结果位于 output/，配合仓库根的 .luarc.json 由 LuaLS 自动索引。
---
--- 生成物遵循 MoonSharp/LuaCs 的运行期形态：
---   * 构造器是静态成员 __new；静态表也支持 call（等价于 __new）
---   * 成员一律用 `.` 调用，与 LuaCs 自身 Lua 代码一致（MoonSharp 也接受 `:`）
---   * 属性、索引器是字段形态，委托是函数类型
---
--- 示例工程分两个程序集：Example 与 Example.Second，输出分别落在 output/Example 与 output/Example.Second。

local Core = CS.Example.Core
local Battle = CS.Example.Battle
local Types = CS.Example.Types
local Enums = CS.Example.Enums
local Delegates = CS.Example.Delegates
local Members = CS.Example.Members
local Mapping = CS.Example.Mapping
local Deep = CS.Example.Namespaces.Deep.Inner
local Second = CS.Example.Second

-- 构造器：__new 为主签名，重载由 ---@overload 提示
local hero = Battle.BattleEntity.__new(1, "Hero")
local slime = Battle.BattleEntity.__new()
local field = Battle.BattleField.__new("Arena", hero, slime)

-- 枚举：---@enum Example.Battle.DamageType
local element = Battle.DamageType.Fire

-- 属性与 Nullable：---@field Armor integer | nil、---@field AttackElement Example.Battle.DamageType | nil
hero.Armor = 12
hero.AttackElement = element
if hero.Armor ~= nil and hero.AttackElement ~= nil then
    print(hero.Name, hero.Armor, hero.AttackElement)
end

-- 数组：---@field Resistances integer[]
hero.Resistances[1] = 10

-- 外部泛型：System.Collections.Generic.List<string>，用 @as 收窄后索引
local traits = hero.Traits --[[@as { [integer]: string }]]
traits[1] = "Brave"

-- 方法重载：---@overload 会提示三种签名
hero.Attack(slime)
hero.Attack(slime, 2.0)
hero.Attack(slime, 2.0, Battle.DamageType.Chaos)

-- 可选参数与可变参数
local damage = hero.CalculateDamage(10)
hero.ApplyDamage(1, 2, 3)

-- 关键字参数转义：C# 的 in/end 被生成为 __in__ / __end__
hero.SetTag("red", "elite")

-- 委托别名：---@alias Example.Battle.BattleEventHandler fun(sender, type, amount)
hero.OnHit = function(sender, damageType, amount)
    print(sender.Name .. " 受到 " .. amount .. " 点 " .. tostring(damageType) .. " 伤害")
end
hero.RaiseHit(element, damage)

-- 异步方法：---@async，Task<T> 输出为 System.Threading.Tasks.Task<integer>
local pending = hero.LoadAsync("data/hero.json")
print(pending)

-- 索引器：---@field [integer] 与 ---@field [string]
field.Add(hero)

local first = field[1]
local byName = field["Hero"]
print(first.Name, byName and byName.Name)

-- 集合属性：System.Collections.Generic.IEnumerable<Example.Battle.BattleEntity>
local aliveIterator = field.AliveEntities --[[@as fun(): Example.Battle.BattleEntity]]
for entity in aliveIterator() do
    print(entity.Name, entity.Health)
end

-- 字典属性：System.Collections.Generic.Dictionary<string, integer>
local scores = field.Scores --[[@as { [string]: integer }]]
scores["Hero"] = 100

-- 静态成员：常量、重载、可选参数、可变参数
print(Core.GameMath.MaxLevel)
print(Core.GameMath.Clamp(120, 0, 99))
print(Core.GameMath.Lerp(0.0, 1.0))
print(Core.GameMath.Sum(1, 2, 3))

-- 运算符：Vector2Int 声明了 add/sub/mul/div/unm
local a = Core.Vector2Int(1, 2) -- 静态表 call，等价于 __new
local b = Core.Vector2Int.__new(3, 4)
local c = a + b
local d = -c
print(d.Length)

-- 泛型方法：首个参数传入类型实参，与 MoonSharp 的 generic0 约定一致
local created = Core.Entity.Create(Battle.BattleEntity)
print(created.Name)

-- 接口约束与无约束泛型方法同样生成 ---@generic
local entityBound = Mapping.GenericSamples.InterfaceBound(Core.IEntity, hero)
local unbound = Mapping.GenericSamples.Unbound(Core.IEntity, hero)
print(entityBound, unbound)

-- 委托参数：EntityFilter 是函数类型别名
---@param entity Example.Core.IEntity
---@param minLevel integer
---@return boolean
local function eliteFilter(entity, minLevel)
    return entity.IsAlive and math.max(entity.Health, minLevel) > 0
end
hero.Matches(eliteFilter)
field.Find(eliteFilter)

-- 类型形态：sealed 类有 __new，抽象类与只有非公开构造器的类型没有 __new
local enemy = Types.SealedEnemy.__new("slime")
print(enemy.Bounty)
local boxed = Types.IntBox.__new(3) -- 泛型基类 Box<integer>，Value 由基类声明提供
print(boxed.Value + boxed.Doubled)

-- 泛型类：实例成员的类级 T 由接收者回代；构造与静态成员把类型实参作为前置 generic0
local genericContainer = Mapping.GenericContainer.__new(Core.IEntity, hero)
---@type Example.Mapping.GenericContainer<Example.Core.Entity>
local typedContainer = genericContainer
print(typedContainer.Value, typedContainer.Unwrap())

-- 泛型接口与泛型委托别名
---@type Example.Types.IRepository<Example.Core.Entity>
local repository = Types.Repository.__new(Core.IEntity)
repository.Add(hero)
print(repository.Count, repository.Get(1))

---@type Example.Delegates.GenericConverter<integer, string>
local converter = function(value)
    return tostring(value)
end
print(converter(1))
local fallback = Types.NoPublicCtor.Create()
print(fallback.Tag)
Types.UnitRegistry.Register()
print(Types.UnitRegistry.DefaultName)
local duplex = Types.DuplexStream.__new()
duplex.Write("payload")
print(duplex.IsOpen, duplex.Read())

-- 枚举：负值、重复值别名、byte 标志位、long 底层、空枚举与嵌套枚举
print(Enums.Priority.Low, Enums.Priority.Critical)
print(Enums.AliasCode.None, Enums.AliasCode.Default)
print(Enums.SignalFlags.Ready)
print(Enums.BigId.Max)
print(Enums.EmptyKind)
print(Enums.KindContainer.NestedKind.Alpha)

-- 委托：别名与成员都是函数类型，可选参数与可变参数体现在签名里
local holder = Delegates.DelegateHolder.__new()
holder.OnNotify = function(message)
    print(message)
end
holder.Batch = function(...)
    print(select("#", ...))
end
holder.Factory = function()
    return 42
end
holder.OnNotify("ready")
holder.Batch(1, 2, 3)
print(holder.Factory())

-- 属性与字段：const、static readonly、init 与各可见性
local props = Members.PropertySamples.__new("sample")
props.Name = "renamed"
props.Increment()
print(props.Label, props.Weight, props.Doubled)
local fields = Members.FieldSamples.__new()
fields.Kind = Members.FieldKind.Fire
fields.Fill()
print(fields.Used, Members.FieldSamples.MaxSlots, Members.FieldSamples.Empty)

-- 索引器：integer、string 与 enum 键
local indexers = Members.IndexerSamples.__new()
indexers[1] = "first"
indexers[Enums.Priority.High] = "high"
print(indexers[1], indexers["first"], indexers[Enums.Priority.High])

-- 运算符：类与结构体各自声明
local left = Members.OperatorSamples.__new(1)
local right = Members.OperatorSamples.__new(2)
print((left + right).Value, (-left).Value)
local meters = Members.Meter.__new(1.5) + Members.Meter.__new(2.5)
print(meters.Value)

-- 构造器重载：__new 与 ---@overload
local empty = Members.ConstructorSamples.__new()
local single = Members.ConstructorSamples.__new(1)
local multi = Members.ConstructorSamples.__new(1, "Arena", "pvp", "ranked")
print(empty.Id, single.Name, #multi.Tags)

-- 异步：Task、Task<T>、ValueTask 与 ValueTask<T>
local async = Members.AsyncSamples.__new()
print(async.LoadAsync(1))
print(async.ReadAsync("key"))
async.FireAndForget()

-- 映射：数组、可空、集合与外部类型
local arrays = Mapping.ArraySamples.__new()
arrays.Values[1] = 1
arrays.Grid[1][1] = 2
print(arrays.OptionalValues[1])

local nullables = Mapping.NullableSamples.__new()
nullables.Count = 3
nullables.Priority = Enums.Priority.High
print(nullables.Timestamp)

local collections = Mapping.CollectionSamples.__new()
local names = collections.Names --[[@as { [integer]: string }]]
names[1] = "Brave"
print(collections.Scores --[[@as { [string]: integer }]])
print(collections.Pair)

local externals = Mapping.ExternalTypeSamples.__new()
print(externals.CreatedAt, externals.ApiVersion)

-- 深层命名空间：Example.Namespaces.Deep.Inner
local deep = Deep.DeepType.__new()
deep.Handler = function(kind)
    print(kind)
end
print(deep.Path)

-- 根命名空间类型输出到 output/Example/-.lua，类型表直接挂在 CS 下
local global = CS.GlobalEntity.__new()
global.Kind = CS.GlobalKind.Custom
global.OnChanged = function(message)
    print(message)
end
global.Raise()

-- 第二个程序集：Example.Second，以及跨程序集同名命名空间 Example.Core
local toolbox = Second.Toolbox.__new("kit", Second.ToolKind.Drill)
toolbox.Select(Second.ToolKind.Hand)
print(toolbox.Name, toolbox.Current)
local marker = Core.SharedMarker.__new("shared")
print(marker.Label, marker.Weight)
