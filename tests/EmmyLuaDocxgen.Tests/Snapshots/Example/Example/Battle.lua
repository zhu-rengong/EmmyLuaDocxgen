---@meta
---Auto-generated from Example
---Namespace: Example.Battle

---@class Example.Battle.BattleEntity: Example.Core.Entity, Example.Core.IEntity
---@field Archetype string
---@field DamageType Example.Battle.DamageType
---@field AttackElement Example.Battle.DamageType|nil
---@field Armor integer|nil
---@field Resistances integer[]
---@field Traits userdata | { [integer]: string } | (fun(): string)
---@field Filter fun(entity: Example.Core.IEntity, minLevel?: integer): boolean
---@field Shield integer
---@field Level integer
---@field private _shield integer
---@field private _level integer
---@field OnHit fun(sender: Example.Battle.BattleEntity, type: Example.Battle.DamageType, amount: integer)
CS.Example.Battle.BattleEntity = {}

---@return string
function CS.Example.Battle.BattleEntity.get_Archetype() end

---@return integer
function CS.Example.Battle.BattleEntity.get_Shield() end

---@return integer
function CS.Example.Battle.BattleEntity.get_Level() end

---@param amount integer
---@return integer
function CS.Example.Battle.BattleEntity.TakeDamage(amount) end

---@overload fun(target: Example.Battle.BattleEntity, critMultiplier: number): integer
---@overload fun(target: Example.Battle.BattleEntity, critMultiplier: number, type: Example.Battle.DamageType): integer
---@param target Example.Battle.BattleEntity
---@return integer
function CS.Example.Battle.BattleEntity.Attack(target) end

---@param baseDamage integer
---@param critMultiplier? number
---@param type? Example.Battle.DamageType
---@return integer
function CS.Example.Battle.BattleEntity.CalculateDamage(baseDamage, critMultiplier, type) end

---@param ... integer
function CS.Example.Battle.BattleEntity.ApplyDamage(...) end

---@param amount integer
function CS.Example.Battle.BattleEntity.AddShield(amount) end

---@async
---@param path string
---@return userdata
function CS.Example.Battle.BattleEntity.LoadAsync(path) end

---@param filter fun(entity: Example.Core.IEntity, minLevel?: integer): boolean
---@return boolean
function CS.Example.Battle.BattleEntity.Matches(filter) end

---@param type Example.Battle.DamageType
---@param amount integer
function CS.Example.Battle.BattleEntity.RaiseHit(type, amount) end

do
---@overload fun(id: integer, name: string): Example.Battle.BattleEntity
---@overload fun(id: integer, name: string, maxHealth: integer): Example.Battle.BattleEntity
---@return Example.Battle.BattleEntity
local __ctor = function() end
CS.Example.Battle.BattleEntity = __ctor
CS.Example.Battle.BattleEntity.__new = __ctor
end

---@class Example.Battle.BattleEventHandler: System.MulticastDelegate, System.ICloneable, System.Runtime.Serialization.ISerializable
CS.Example.Battle.BattleEventHandler = {}

---@param sender Example.Battle.BattleEntity
---@param type Example.Battle.DamageType
---@param amount integer
function CS.Example.Battle.BattleEventHandler.Invoke(sender, type, amount) end

---@param sender Example.Battle.BattleEntity
---@param type Example.Battle.DamageType
---@param amount integer
---@param callback fun(ar: System.IAsyncResult)
---@param object userdata
---@return System.IAsyncResult
function CS.Example.Battle.BattleEventHandler.BeginInvoke(sender, type, amount, callback, object) end

---@param result System.IAsyncResult
function CS.Example.Battle.BattleEventHandler.EndInvoke(result) end

do
---@param object userdata
---@param method integer
---@return Example.Battle.BattleEventHandler
local __ctor = function(object, method) end
CS.Example.Battle.BattleEventHandler = __ctor
CS.Example.Battle.BattleEventHandler.__new = __ctor
end

---@class Example.Battle.BattleField: System.Object, { [integer]: Example.Battle.BattleEntity } | { [string]: Example.Battle.BattleEntity }
---@field Name string
---@field Turn integer
---@field Count integer
---@field IsOver boolean
---@field Scores userdata | { [string]: integer } | (fun(): userdata)
---@field AliveEntities userdata | (fun(): Example.Battle.BattleEntity)
---@field HandlerFactory fun(): ((fun(): integer)[])
---@field ResistanceFactory fun(): ((integer|nil)[])
---@field GroupFactory fun(): ((userdata | { [integer]: integer } | (fun(): integer))[])
---@field private _entities userdata | { [integer]: Example.Battle.BattleEntity } | (fun(): Example.Battle.BattleEntity)
---@field private _turn integer
CS.Example.Battle.BattleField = {}

---@return integer
function CS.Example.Battle.BattleField.get_Turn() end

---@return integer
function CS.Example.Battle.BattleField.get_Count() end

---@return userdata | (fun(): Example.Battle.BattleEntity)
function CS.Example.Battle.BattleField.get_AliveEntities() end

---@overload fun(name: string): Example.Battle.BattleEntity
---@param index integer
---@return Example.Battle.BattleEntity
function CS.Example.Battle.BattleField.get_Item(index) end

---@param entity Example.Battle.BattleEntity
function CS.Example.Battle.BattleField.Add(entity) end

---@param handler fun(sender: Example.Battle.BattleEntity, type: Example.Battle.DamageType, amount: integer)
function CS.Example.Battle.BattleField.Each(handler) end

---@param filter fun(entity: Example.Core.IEntity, minLevel?: integer): boolean
---@return Example.Battle.BattleEntity
function CS.Example.Battle.BattleField.Find(filter) end

---@param name string
---@return boolean
---@return Example.Battle.BattleEntity # entity
function CS.Example.Battle.BattleField.TryTake(name) end

---@param value integer
---@return nil
---@return integer # quotient
---@return integer # remainder
function CS.Example.Battle.BattleField.Divide(value) end

function CS.Example.Battle.BattleField.NextTurn() end

function CS.Example.Battle.BattleField.EndBattle() end

do
---@overload fun(): Example.Battle.BattleField
---@param name string
---@param ... Example.Battle.BattleEntity
---@return Example.Battle.BattleField
local __ctor = function(name, ...) end
CS.Example.Battle.BattleField = __ctor
CS.Example.Battle.BattleField.__new = __ctor
end

---@enum Example.Battle.DamageType
CS.Example.Battle.DamageType = {
    Physical = 0,
    Fire = 1,
    Ice = 2,
    Chaos = 100
}

