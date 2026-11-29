---@meta
--- Auto-generated from Example
--- Namespace: Example.Core

---@class Example.Core.Entity: Example.Core.IEntity
---@field Id integer
---@field Name string
---@field IsAlive boolean
---@field Health integer
---@field TotalCreated integer
---@field Archetype string
---@field private _health integer
---@field protected MaxHealth integer
---@field package Tag string
CS.Example.Core.Entity = {}

---@nodiscard
---@param amount integer
---@return integer
function CS.Example.Core.Entity.TakeDamage(amount) end

---@param amount integer
function CS.Example.Core.Entity.Heal(amount) end

---@protected
function CS.Example.Core.Entity.ResetHealth() end

---@param __in__ string
---@param __end__ string
function CS.Example.Core.Entity.SetTag(__in__, __end__) end

---@nodiscard
---@param filter fun(entity: Example.Core.IEntity, minLevel?: integer): boolean
---@return boolean
function CS.Example.Core.Entity.Matches(filter) end

---@deprecated
---@param __in__ string
---@param __end__ string
function CS.Example.Core.Entity.SetLabel(__in__, __end__) end

---@nodiscard
---@generic T : Example.Core.Entity
---@param generic0 userdata
---@return T
function CS.Example.Core.Entity.Create(generic0) end

---@alias Example.Core.EntityFilter fun(entity: Example.Core.IEntity, minLevel?: integer): boolean

---@class Example.Core.GameMath
---@field MaxLevel integer
CS.Example.Core.GameMath = {}

---@nodiscard
---@overload fun(value: number, min: number, max: number): number
---@param value integer
---@param min integer
---@param max integer
---@return integer
function CS.Example.Core.GameMath.Clamp(value, min, max) end

---@nodiscard
---@param from number
---@param to number
---@param t? number
---@return number
function CS.Example.Core.GameMath.Lerp(from, to, t) end

---@nodiscard
---@param ... integer
---@return integer
function CS.Example.Core.GameMath.Sum(...) end

---@nodiscard
---@param entities System.Collections.Generic.IEnumerable<Example.Core.IEntity>
---@param filter fun(entity: Example.Core.IEntity, minLevel?: integer): boolean
---@return boolean
function CS.Example.Core.GameMath.Any(entities, filter) end

---@class Example.Core.IEntity
---@field Id integer
---@field Name string
---@field IsAlive boolean
CS.Example.Core.IEntity = {}

---@nodiscard
---@param amount integer
---@return integer
function CS.Example.Core.IEntity.TakeDamage(amount) end

---@class Example.Core.Vector2Int
---@field Length integer
---@field X integer
---@field Y integer
---@field Zero Example.Core.Vector2Int
---@operator add(Example.Core.Vector2Int): Example.Core.Vector2Int
---@operator sub(Example.Core.Vector2Int): Example.Core.Vector2Int
---@operator mul(integer): Example.Core.Vector2Int
---@operator div(integer): Example.Core.Vector2Int
---@operator unm: Example.Core.Vector2Int
---@overload fun(x: integer, y: integer): Example.Core.Vector2Int
CS.Example.Core.Vector2Int = {}

---@param x integer
---@param y integer
---@return Example.Core.Vector2Int
function CS.Example.Core.Vector2Int.__new(x, y) end

---@class Example.Core.Entity.Metadata
---@field Version string
---@field Empty Example.Core.Entity.Metadata
---@overload fun(): Example.Core.Entity.Metadata
CS.Example.Core.Entity.Metadata = {}

---@return Example.Core.Entity.Metadata
function CS.Example.Core.Entity.Metadata.__new() end
