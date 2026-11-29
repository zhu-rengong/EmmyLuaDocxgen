---@meta
--- Auto-generated from Example
--- Namespace: Example.Core

---@class Example.Core.Entity: System.Object, Example.Core.IEntity
---@field Id System.Int32
---@field Name System.String
---@field IsAlive System.Boolean
---@field Health System.Int32
---@field TotalCreated System.Int32
---@field Archetype System.String
---@field private _health System.Int32
---@field protected MaxHealth System.Int32
---@field package Tag System.String
CS.Example.Core.Entity = {}

---@nodiscard
---@param amount System.Int32
---@return System.Int32
function CS.Example.Core.Entity.TakeDamage(amount) end

---@param amount System.Int32
function CS.Example.Core.Entity.Heal(amount) end

---@protected
function CS.Example.Core.Entity.ResetHealth() end

---@param __in__ System.String
---@param __end__ System.String
function CS.Example.Core.Entity.SetTag(__in__, __end__) end

---@nodiscard
---@param filter fun(entity: Example.Core.IEntity, minLevel?: System.Int32): System.Boolean
---@return System.Boolean
function CS.Example.Core.Entity.Matches(filter) end

---@deprecated
---@param __in__ System.String
---@param __end__ System.String
function CS.Example.Core.Entity.SetLabel(__in__, __end__) end

---@nodiscard
---@generic T : Example.Core.Entity
---@param generic0 userdata
---@return T
function CS.Example.Core.Entity.Create(generic0) end

---@alias Example.Core.EntityFilter fun(entity: Example.Core.IEntity, minLevel?: System.Int32): System.Boolean

---@class Example.Core.GameMath: System.Object
---@field MaxLevel System.Int32
CS.Example.Core.GameMath = {}

---@nodiscard
---@overload fun(value: System.Single, min: System.Single, max: System.Single): System.Single
---@param value System.Int32
---@param min System.Int32
---@param max System.Int32
---@return System.Int32
function CS.Example.Core.GameMath.Clamp(value, min, max) end

---@nodiscard
---@param from System.Single
---@param to System.Single
---@param t? System.Single
---@return System.Single
function CS.Example.Core.GameMath.Lerp(from, to, t) end

---@nodiscard
---@param ... System.Int32
---@return System.Int32
function CS.Example.Core.GameMath.Sum(...) end

---@nodiscard
---@param entities System.Collections.Generic.IEnumerable<Example.Core.IEntity>
---@param filter fun(entity: Example.Core.IEntity, minLevel?: System.Int32): System.Boolean
---@return System.Boolean
function CS.Example.Core.GameMath.Any(entities, filter) end

---@class Example.Core.IEntity
---@field Id System.Int32
---@field Name System.String
---@field IsAlive System.Boolean
CS.Example.Core.IEntity = {}

---@nodiscard
---@param amount System.Int32
---@return System.Int32
function CS.Example.Core.IEntity.TakeDamage(amount) end

---@class Example.Core.Vector2Int: System.ValueType
---@field Length System.Int32
---@field X System.Int32
---@field Y System.Int32
---@field Zero Example.Core.Vector2Int
---@operator add(Example.Core.Vector2Int): Example.Core.Vector2Int
---@operator sub(Example.Core.Vector2Int): Example.Core.Vector2Int
---@operator mul(System.Int32): Example.Core.Vector2Int
---@operator div(System.Int32): Example.Core.Vector2Int
---@operator unm: Example.Core.Vector2Int
---@overload fun(x: System.Int32, y: System.Int32): Example.Core.Vector2Int
CS.Example.Core.Vector2Int = {}

---@param x System.Int32
---@param y System.Int32
---@return Example.Core.Vector2Int
function CS.Example.Core.Vector2Int.__new(x, y) end

---@class Example.Core.Entity.Metadata: System.Object
---@field Version System.String
---@field Empty Example.Core.Entity.Metadata
---@overload fun(): Example.Core.Entity.Metadata
CS.Example.Core.Entity.Metadata = {}

---@return Example.Core.Entity.Metadata
function CS.Example.Core.Entity.Metadata.__new() end
