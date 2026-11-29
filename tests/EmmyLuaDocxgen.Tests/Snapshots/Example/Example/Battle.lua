---@meta
--- Auto-generated from Example
--- Namespace: Example.Battle

---@class Example.Battle.BattleEntity: Example.Core.Entity, Example.Core.IEntity
---@field Archetype string
---@field DamageType Example.Battle.DamageType
---@field AttackElement Example.Battle.DamageType | nil
---@field Armor integer | nil
---@field Resistances integer[]
---@field Traits System.Collections.Generic.List<string>
---@field Filter fun(entity: Example.Core.IEntity, minLevel?: integer): boolean
---@field Shield integer
---@field Level integer
---@field private _shield integer
---@field private _level integer
---@field OnHit fun(sender: Example.Battle.BattleEntity, type: Example.Battle.DamageType, amount: integer)
---@overload fun(): Example.Battle.BattleEntity
---@overload fun(id: integer, name: string): Example.Battle.BattleEntity
CS.Example.Battle.BattleEntity = {}

---@nodiscard
---@param amount integer
---@return integer
function CS.Example.Battle.BattleEntity.TakeDamage(amount) end

---@nodiscard
---@overload fun(target: Example.Battle.BattleEntity, critMultiplier: number): integer
---@overload fun(target: Example.Battle.BattleEntity, critMultiplier: number, type: Example.Battle.DamageType): integer
---@param target Example.Battle.BattleEntity
---@return integer
function CS.Example.Battle.BattleEntity.Attack(target) end

---@nodiscard
---@param baseDamage integer
---@param critMultiplier? number
---@param type? Example.Battle.DamageType
---@return integer
function CS.Example.Battle.BattleEntity.CalculateDamage(baseDamage, critMultiplier, type) end

---@param ... integer
function CS.Example.Battle.BattleEntity.ApplyDamage(...) end

---@param amount integer
function CS.Example.Battle.BattleEntity.AddShield(amount) end

---@nodiscard
---@async
---@param path string
---@return System.Threading.Tasks.Task<integer>
function CS.Example.Battle.BattleEntity.LoadAsync(path) end

---@nodiscard
---@param filter fun(entity: Example.Core.IEntity, minLevel?: integer): boolean
---@return boolean
function CS.Example.Battle.BattleEntity.Matches(filter) end

---@param type Example.Battle.DamageType
---@param amount integer
function CS.Example.Battle.BattleEntity.RaiseHit(type, amount) end

---@overload fun(id: integer, name: string): Example.Battle.BattleEntity
---@return Example.Battle.BattleEntity
function CS.Example.Battle.BattleEntity.__new() end

---@alias Example.Battle.BattleEventHandler fun(sender: Example.Battle.BattleEntity, type: Example.Battle.DamageType, amount: integer)

---@class Example.Battle.BattleField
---@field Name string
---@field Turn integer
---@field Count integer
---@field IsOver boolean
---@field Scores System.Collections.Generic.Dictionary<string, integer>
---@field AliveEntities System.Collections.Generic.IEnumerable<Example.Battle.BattleEntity>
---@field HandlerFactory fun(): ((fun(): integer)[])
---@field ResistanceFactory fun(): ((integer | nil)[])
---@field GroupFactory fun(): (System.Collections.Generic.List<integer>[])
---@field private _entities System.Collections.Generic.List<Example.Battle.BattleEntity>
---@field private _turn integer
---@field [integer] Example.Battle.BattleEntity
---@field [string] Example.Battle.BattleEntity
---@overload fun(): Example.Battle.BattleField
---@overload fun(name: string, ...: Example.Battle.BattleEntity): Example.Battle.BattleField
CS.Example.Battle.BattleField = {}

---@param entity Example.Battle.BattleEntity
function CS.Example.Battle.BattleField.Add(entity) end

---@param handler fun(sender: Example.Battle.BattleEntity, type: Example.Battle.DamageType, amount: integer)
function CS.Example.Battle.BattleField.Each(handler) end

---@nodiscard
---@param filter fun(entity: Example.Core.IEntity, minLevel?: integer): boolean
---@return Example.Battle.BattleEntity
function CS.Example.Battle.BattleField.Find(filter) end

---@nodiscard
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

---@overload fun(name: string, ...: Example.Battle.BattleEntity): Example.Battle.BattleField
---@return Example.Battle.BattleField
function CS.Example.Battle.BattleField.__new() end

---@enum Example.Battle.DamageType
CS.Example.Battle.DamageType = {
    Physical = 0,
    Fire = 1,
    Ice = 2,
    Chaos = 100,
}
