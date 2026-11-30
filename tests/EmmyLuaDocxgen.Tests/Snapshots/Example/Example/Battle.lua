---@meta
--- Auto-generated from Example
--- Namespace: Example.Battle

---@class Example.Battle.BattleEntity: Example.Core.Entity, Example.Core.IEntity
---@field Archetype System.String
---@field DamageType Example.Battle.DamageType
---@field AttackElement Example.Battle.DamageType | nil
---@field Armor System.Int32 | nil
---@field Resistances System.Int32[]
---@field Traits System.Collections.Generic.List<System.String>
---@field Filter fun(entity: Example.Core.IEntity, minLevel?: System.Int32): System.Boolean
---@field Shield System.Int32
---@field Level System.Int32
---@field private _shield System.Int32
---@field private _level System.Int32
---@field OnHit fun(sender: Example.Battle.BattleEntity, type: Example.Battle.DamageType, amount: System.Int32)
---@overload fun(): Example.Battle.BattleEntity
---@overload fun(id: System.Int32, name: System.String): Example.Battle.BattleEntity
CS.Example.Battle.BattleEntity = {}

---@nodiscard
---@param amount System.Int32
---@return System.Int32
function CS.Example.Battle.BattleEntity.TakeDamage(amount) end

---@nodiscard
---@overload fun(target: Example.Battle.BattleEntity, critMultiplier: System.Double): System.Int32
---@overload fun(target: Example.Battle.BattleEntity, critMultiplier: System.Double, type: Example.Battle.DamageType): System.Int32
---@param target Example.Battle.BattleEntity
---@return System.Int32
function CS.Example.Battle.BattleEntity.Attack(target) end

---@nodiscard
---@param baseDamage System.Int32
---@param critMultiplier? System.Double
---@param type? Example.Battle.DamageType
---@return System.Int32
function CS.Example.Battle.BattleEntity.CalculateDamage(baseDamage, critMultiplier, type) end

---@param ... System.Int32
function CS.Example.Battle.BattleEntity.ApplyDamage(...) end

---@param amount System.Int32
function CS.Example.Battle.BattleEntity.AddShield(amount) end

---@nodiscard
---@async
---@param path System.String
---@return System.Threading.Tasks.Task<System.Int32>
function CS.Example.Battle.BattleEntity.LoadAsync(path) end

---@nodiscard
---@param filter fun(entity: Example.Core.IEntity, minLevel?: System.Int32): System.Boolean
---@return System.Boolean
function CS.Example.Battle.BattleEntity.Matches(filter) end

---@param type Example.Battle.DamageType
---@param amount System.Int32
function CS.Example.Battle.BattleEntity.RaiseHit(type, amount) end

---@overload fun(id: System.Int32, name: System.String): Example.Battle.BattleEntity
---@return Example.Battle.BattleEntity
function CS.Example.Battle.BattleEntity.__new() end

---@alias Example.Battle.BattleEventHandler fun(sender: Example.Battle.BattleEntity, type: Example.Battle.DamageType, amount: System.Int32)

---@class Example.Battle.BattleField: System.Object
---@field Name System.String
---@field Turn System.Int32
---@field Count System.Int32
---@field IsOver System.Boolean
---@field Scores System.Collections.Generic.Dictionary<System.String, System.Int32>
---@field AliveEntities System.Collections.Generic.IEnumerable<Example.Battle.BattleEntity>
---@field HandlerFactory fun(): ((fun(): System.Int32)[])
---@field ResistanceFactory fun(): ((System.Int32 | nil)[])
---@field GroupFactory fun(): (System.Collections.Generic.List<System.Int32>[])
---@field private _entities System.Collections.Generic.List<Example.Battle.BattleEntity>
---@field private _turn System.Int32
---@field [System.Int32] Example.Battle.BattleEntity
---@field [System.String] Example.Battle.BattleEntity
---@overload fun(): Example.Battle.BattleField
---@overload fun(name: System.String, ...: Example.Battle.BattleEntity): Example.Battle.BattleField
CS.Example.Battle.BattleField = {}

---@param entity Example.Battle.BattleEntity
function CS.Example.Battle.BattleField.Add(entity) end

---@param handler fun(sender: Example.Battle.BattleEntity, type: Example.Battle.DamageType, amount: System.Int32)
function CS.Example.Battle.BattleField.Each(handler) end

---@nodiscard
---@param filter fun(entity: Example.Core.IEntity, minLevel?: System.Int32): System.Boolean
---@return Example.Battle.BattleEntity
function CS.Example.Battle.BattleField.Find(filter) end

---@nodiscard
---@param name System.String
---@return System.Boolean
---@return Example.Battle.BattleEntity # entity
function CS.Example.Battle.BattleField.TryTake(name) end

---@param value System.Int32
---@return nil
---@return System.Int32 # quotient
---@return System.Int32 # remainder
function CS.Example.Battle.BattleField.Divide(value) end

function CS.Example.Battle.BattleField.NextTurn() end

function CS.Example.Battle.BattleField.EndBattle() end

---@overload fun(name: System.String, ...: Example.Battle.BattleEntity): Example.Battle.BattleField
---@return Example.Battle.BattleField
function CS.Example.Battle.BattleField.__new() end

---@enum Example.Battle.DamageType
CS.Example.Battle.DamageType = {
    Physical = 0,
    Fire = 1,
    Ice = 2,
    Chaos = 100,
}
