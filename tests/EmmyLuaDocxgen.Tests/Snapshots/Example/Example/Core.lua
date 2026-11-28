---@meta
---Auto-generated from Example
---Namespace: Example.Core

---@class Example.Core.Entity: System.Object, Example.Core.IEntity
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

---@return boolean
function CS.Example.Core.Entity.get_IsAlive() end

---@return integer
function CS.Example.Core.Entity.get_Health() end

---@return string
function CS.Example.Core.Entity.get_Archetype() end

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

---@param filter fun(entity: Example.Core.IEntity, minLevel?: integer): boolean
---@return boolean
function CS.Example.Core.Entity.Matches(filter) end

---@generic T : Example.Core.Entity
---@param __genericMethodMaker_T T
---@return T
function CS.Example.Core.Entity.Create(__genericMethodMaker_T) end

do
---@protected
---@param id integer
---@param name string
---@param maxHealth? integer
---@return Example.Core.Entity
local __ctor = function(id, name, maxHealth) end
CS.Example.Core.Entity = __ctor
CS.Example.Core.Entity.__new = __ctor
end

---@class Example.Core.EntityFilter: System.MulticastDelegate, System.ICloneable, System.Runtime.Serialization.ISerializable
CS.Example.Core.EntityFilter = {}

---@param entity Example.Core.IEntity
---@param minLevel? integer
---@return boolean
function CS.Example.Core.EntityFilter.Invoke(entity, minLevel) end

---@param entity Example.Core.IEntity
---@param minLevel integer
---@param callback fun(ar: System.IAsyncResult)
---@param object userdata
---@return System.IAsyncResult
function CS.Example.Core.EntityFilter.BeginInvoke(entity, minLevel, callback, object) end

---@param result System.IAsyncResult
---@return boolean
function CS.Example.Core.EntityFilter.EndInvoke(result) end

do
---@param object userdata
---@param method integer
---@return Example.Core.EntityFilter
local __ctor = function(object, method) end
CS.Example.Core.EntityFilter = __ctor
CS.Example.Core.EntityFilter.__new = __ctor
end

---@class Example.Core.GameMath: System.Object
---@field MaxLevel integer
CS.Example.Core.GameMath = {}

---@overload fun(value: number, min: number, max: number): number
---@param value integer
---@param min integer
---@param max integer
---@return integer
function CS.Example.Core.GameMath.Clamp(value, min, max) end

---@param from number
---@param to number
---@param t? number
---@return number
function CS.Example.Core.GameMath.Lerp(from, to, t) end

---@param ... integer
---@return integer
function CS.Example.Core.GameMath.Sum(...) end

---@param entities userdata | (fun(): Example.Core.IEntity)
---@param filter fun(entity: Example.Core.IEntity, minLevel?: integer): boolean
---@return boolean
function CS.Example.Core.GameMath.Any(entities, filter) end


---@class Example.Core.IEntity
---@field Id integer
---@field Name string
---@field IsAlive boolean
CS.Example.Core.IEntity = {}

---@return integer
function CS.Example.Core.IEntity.get_Id() end

---@return string
function CS.Example.Core.IEntity.get_Name() end

---@return boolean
function CS.Example.Core.IEntity.get_IsAlive() end

---@param amount integer
---@return integer
function CS.Example.Core.IEntity.TakeDamage(amount) end


---@class Example.Core.Vector2Int: System.ValueType
---@field Length integer
---@field X integer
---@field Y integer
---@field Zero Example.Core.Vector2Int
---@operator add(Example.Core.Vector2Int): Example.Core.Vector2Int
---@operator sub(Example.Core.Vector2Int): Example.Core.Vector2Int
---@operator mul(integer): Example.Core.Vector2Int
---@operator div(integer): Example.Core.Vector2Int
---@operator unm: Example.Core.Vector2Int
CS.Example.Core.Vector2Int = {}

---@return integer
function CS.Example.Core.Vector2Int.get_Length() end

---@param a Example.Core.Vector2Int
---@param b Example.Core.Vector2Int
---@return Example.Core.Vector2Int
function CS.Example.Core.Vector2Int.op_Addition(a, b) end

---@param a Example.Core.Vector2Int
---@param b Example.Core.Vector2Int
---@return Example.Core.Vector2Int
function CS.Example.Core.Vector2Int.op_Subtraction(a, b) end

---@param a Example.Core.Vector2Int
---@param scale integer
---@return Example.Core.Vector2Int
function CS.Example.Core.Vector2Int.op_Multiply(a, scale) end

---@param a Example.Core.Vector2Int
---@param divisor integer
---@return Example.Core.Vector2Int
function CS.Example.Core.Vector2Int.op_Division(a, divisor) end

---@param a Example.Core.Vector2Int
---@return Example.Core.Vector2Int
function CS.Example.Core.Vector2Int.op_UnaryNegation(a) end

do
---@overload fun(): Example.Core.Vector2Int
---@param x integer
---@param y integer
---@return Example.Core.Vector2Int
local __ctor = function(x, y) end
CS.Example.Core.Vector2Int = __ctor
CS.Example.Core.Vector2Int.__new = __ctor
end

---@class Example.Core.Entity.Metadata: System.Object
---@field Version string
---@field Empty Example.Core.Entity.Metadata
CS.Example.Core.Entity.Metadata = {}

do
---@overload fun(): Example.Core.Entity.Metadata
---@return Example.Core.Entity.Metadata
local __ctor = function() end
CS.Example.Core.Entity.Metadata = __ctor
CS.Example.Core.Entity.Metadata.__new = __ctor
end

