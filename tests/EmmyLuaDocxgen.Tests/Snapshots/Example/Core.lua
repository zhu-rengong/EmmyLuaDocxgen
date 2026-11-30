---@meta

--- Auto-generated from Example
--- Auto-generated from Example.Second
--- Namespace: Example.Core

---@class CS.Example.Core.Entity
---@field Archetype string
---@field Health integer
---@field Id integer
---@field IsAlive boolean
---@field Name string
---@field TotalCreated integer
---@field protected MaxHealth integer
---@field package Tag string
---@field private _health integer
CS.Example.Core.Entity = {}

---@param amount integer
function CS.Example.Core.Entity.Heal(amount) end

---@param filter fun(entity: CS.Example.Core.IEntity, minLevel?: integer): boolean
---@return boolean
function CS.Example.Core.Entity.Matches(filter) end

---@protected
function CS.Example.Core.Entity.ResetHealth() end

---@deprecated
---@param __in__ string
---@param __end__ string
function CS.Example.Core.Entity.SetLabel(__in__, __end__) end

---@param __in__ string
---@param __end__ string
function CS.Example.Core.Entity.SetTag(__in__, __end__) end

---@param amount integer
---@return integer
function CS.Example.Core.Entity.TakeDamage(amount) end

---@generic T
---@param generic0 userdata
---@return T
function CS.Example.Core.Entity.Create(generic0) end

---@class CS.Example.Core.Entity.Metadata
---@field Empty CS.Example.Core.Entity.Metadata
---@field Version string
---@overload fun(): CS.Example.Core.Entity.Metadata
CS.Example.Core.Entity.Metadata = {}

---@alias CS.Example.Core.EntityFilter fun(entity: CS.Example.Core.IEntity, minLevel?: integer): boolean

---@class CS.Example.Core.GameMath
---@field MaxLevel integer
CS.Example.Core.GameMath = {}

---@param entities fun(): CS.Example.Core.IEntity
---@param filter fun(entity: CS.Example.Core.IEntity, minLevel?: integer): boolean
---@return boolean
function CS.Example.Core.GameMath.Any(entities, filter) end

---@param value integer
---@param min integer
---@param max integer
---@return integer
---@overload fun(value: number, min: number, max: number): number
function CS.Example.Core.GameMath.Clamp(value, min, max) end

---@param from number
---@param to number
---@param t? number
---@return number
function CS.Example.Core.GameMath.Lerp(from, to, t) end

---@param ... integer
---@return integer
function CS.Example.Core.GameMath.Sum(...) end

---@class CS.Example.Core.IEntity
---@field Id integer
---@field IsAlive boolean
---@field Name string
CS.Example.Core.IEntity = {}

---@param amount integer
---@return integer
function CS.Example.Core.IEntity.TakeDamage(amount) end

---@class CS.Example.Core.SharedMarker
---@field Label string
---@field Weight integer
---@overload fun(label: string): CS.Example.Core.SharedMarker
CS.Example.Core.SharedMarker = {}

---@class CS.Example.Core.Vector2Int
---@field Length integer
---@field X integer
---@field Y integer
---@field Zero CS.Example.Core.Vector2Int
---@operator add(CS.Example.Core.Vector2Int): CS.Example.Core.Vector2Int
---@operator sub(CS.Example.Core.Vector2Int): CS.Example.Core.Vector2Int
---@operator mul(integer): CS.Example.Core.Vector2Int
---@operator div(integer): CS.Example.Core.Vector2Int
---@operator unm: CS.Example.Core.Vector2Int
---@operator len: integer
---@overload fun(x: integer, y: integer): CS.Example.Core.Vector2Int
CS.Example.Core.Vector2Int = {}
