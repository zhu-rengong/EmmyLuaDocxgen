---@meta

--- Auto-generated from Example
--- Namespace: Example.Battle

---@class CS.Example.Battle.BattleEntity: CS.Example.Core.Entity
---@field Archetype string
---@field Armor integer | nil
---@field AttackElement CS.Example.Battle.DamageType | nil
---@field DamageType CS.Example.Battle.DamageType
---@field Filter fun(entity: CS.Example.Core.IEntity, minLevel?: integer): boolean
---@field Level integer
---@field Resistances integer[]
---@field Shield integer
---@field Traits string[]
---@field OnHit fun(sender: CS.Example.Battle.BattleEntity, type: CS.Example.Battle.DamageType, amount: integer)
---@field private _level integer
---@field private _shield integer
---@overload fun(): CS.Example.Battle.BattleEntity
---@overload fun(id: integer, name: string): CS.Example.Battle.BattleEntity
---@overload fun(id: integer, name: string, maxHealth: integer): CS.Example.Battle.BattleEntity
CS.Example.Battle.BattleEntity = {}

---@param amount integer
function CS.Example.Battle.BattleEntity.AddShield(amount) end

---@param ... integer
function CS.Example.Battle.BattleEntity.ApplyDamage(...) end

---@param target CS.Example.Battle.BattleEntity
---@return integer
---@overload fun(target: CS.Example.Battle.BattleEntity, critMultiplier: number): integer
---@overload fun(target: CS.Example.Battle.BattleEntity, critMultiplier: number, type: CS.Example.Battle.DamageType): integer
function CS.Example.Battle.BattleEntity.Attack(target) end

---@param baseDamage integer
---@param critMultiplier? number
---@param type? CS.Example.Battle.DamageType
---@return integer
function CS.Example.Battle.BattleEntity.CalculateDamage(baseDamage, critMultiplier, type) end

---@async
---@param path string
---@return CS.System.Threading.Tasks.Task<integer>
function CS.Example.Battle.BattleEntity.LoadAsync(path) end

---@param filter fun(entity: CS.Example.Core.IEntity, minLevel?: integer): boolean
---@return boolean
function CS.Example.Battle.BattleEntity.Matches(filter) end

---@param type CS.Example.Battle.DamageType
---@param amount integer
function CS.Example.Battle.BattleEntity.RaiseHit(type, amount) end

---@param amount integer
---@return integer
function CS.Example.Battle.BattleEntity.TakeDamage(amount) end

---@alias CS.Example.Battle.BattleEventHandler fun(sender: CS.Example.Battle.BattleEntity, type: CS.Example.Battle.DamageType, amount: integer)

---@class CS.Example.Battle.BattleField
---@field AliveEntities fun(): CS.Example.Battle.BattleEntity
---@field Count integer
---@field GroupFactory fun(): integer[][]
---@field HandlerFactory fun(): (fun(): integer)[]
---@field IsOver boolean
---@field Name string
---@field ResistanceFactory fun(): (integer | nil)[]
---@field Scores table<string, integer>
---@field Turn integer
---@field private _entities CS.Example.Battle.BattleEntity[]
---@field private _turn integer
---@field [integer] CS.Example.Battle.BattleEntity
---@operator len: integer
---@overload fun(): CS.Example.Battle.BattleField
---@overload fun(name: string, ...: CS.Example.Battle.BattleEntity): CS.Example.Battle.BattleField
CS.Example.Battle.BattleField = {}

---@param entity CS.Example.Battle.BattleEntity
function CS.Example.Battle.BattleField.Add(entity) end

---@param value integer
---@return nil
---@return integer
---@return integer
function CS.Example.Battle.BattleField.Divide(value) end

---@param handler fun(sender: CS.Example.Battle.BattleEntity, type: CS.Example.Battle.DamageType, amount: integer)
function CS.Example.Battle.BattleField.Each(handler) end

function CS.Example.Battle.BattleField.EndBattle() end

---@param filter fun(entity: CS.Example.Core.IEntity, minLevel?: integer): boolean
---@return CS.Example.Battle.BattleEntity
function CS.Example.Battle.BattleField.Find(filter) end

function CS.Example.Battle.BattleField.NextTurn() end

---@param name string
---@return boolean
---@return CS.Example.Battle.BattleEntity
function CS.Example.Battle.BattleField.TryTake(name) end

---@enum CS.Example.Battle.DamageType
CS.Example.Battle.DamageType = {
    Physical = 0,
    Fire = 1,
    Ice = 2,
    Chaos = 100,
}
