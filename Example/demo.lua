--- 使用 EmmyLuaDocxgen 生成注解的示例脚本。
--- 生成步骤（均在仓库根目录执行）：
---   1. dotnet build Example/Example.csproj
---   2. dotnet run --project src/EmmyLuaDocxgen/EmmyLuaDocxgen.csproj -- config.jsonc
--- 生成结果位于 output/，配合仓库根的 .luarc.json 由 LuaLS 自动索引。
---
--- 生成物遵循 MoonSharp/LuaCs 的运行期形态：
---   * 构造器是静态成员 __new
---   * 成员一律用 `.` 调用，与 LuaCs 自身 Lua 代码一致（MoonSharp 也接受 `:`）
---   * 属性、索引器是字段形态，委托是函数类型

local Core = CS.Example.Core
local Battle = CS.Example.Battle

-- 构造器：__new 为主签名，重载由 ---@overload 提示
local hero = Battle.BattleEntity.__new(1, "Hero")
local slime = Battle.BattleEntity.__new()
local field = Battle.BattleField.__new("Arena", hero, slime)

-- 枚举：---@enum Example.Battle.DamageType
local element = Battle.DamageType.Fire

-- 属性与 Nullable：---@field Armor integer|nil、---@field AttackElement Example.Battle.DamageType|nil
hero.Armor = 12
hero.AttackElement = element
if hero.Armor ~= nil and hero.AttackElement ~= nil then
    print(hero.Name, hero.Armor, hero.AttackElement)
end

-- 数组：---@field Resistances integer[]
hero.Resistances[1] = 10

-- 泛型集合：userdata | { [integer]: string } | (fun(): string)，用 @as 收窄后索引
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

-- 异步方法：---@async，返回 Task<int> 映射为 userdata
local pending = hero.LoadAsync("data/hero.json")
print(pending)

-- 索引器：---@field [integer] 与 ---@field [string]
field.Add(hero)

local first = field[1]
local byName = field["Hero"]
print(first.Name, byName and byName.Name)

-- 集合属性：userdata | (fun(): Example.Battle.BattleEntity)
local aliveIterator = field.AliveEntities --[[@as fun(): Example.Battle.BattleEntity]]
for entity in aliveIterator() do
    print(entity.Name, entity.Health)
end

-- 字典属性：userdata | { [string]: integer } | (fun(): userdata)
local scores = field.Scores --[[@as { [string]: integer }]]
scores["Hero"] = 100

-- 静态成员：常量、重载、可选参数、可变参数
print(Core.GameMath.MaxLevel)
print(Core.GameMath.Clamp(120, 0, 99))
print(Core.GameMath.Lerp(0.0, 1.0))
print(Core.GameMath.Sum(1, 2, 3))

-- 运算符：Vector2Int 声明了 add/sub/mul/div/unm
local a = Core.Vector2Int.__new(1, 2)
local b = Core.Vector2Int.__new(3, 4)
local c = a + b
local d = -c
print(d.Length)

-- 泛型方法：首个参数传入类型实参，与 MoonSharp 的 generic0 约定一致
local created = Core.Entity.Create(Battle.BattleEntity)
print(created.Name)

-- 委托参数：EntityFilter 是函数类型别名
---@param entity Example.Core.IEntity
---@param minLevel integer
---@return boolean
local function eliteFilter(entity, minLevel)
    return entity.IsAlive and math.max(entity.Health, minLevel) > 0
end
hero.Matches(eliteFilter)
field.Find(eliteFilter)
