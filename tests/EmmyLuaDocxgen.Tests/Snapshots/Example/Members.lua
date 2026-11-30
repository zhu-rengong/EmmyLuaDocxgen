---@meta

--- Auto-generated from Example
--- Namespace: Example.Members

---@class CS.Example.Members.AsyncSamples
---@overload fun(): CS.Example.Members.AsyncSamples
CS.Example.Members.AsyncSamples = {}

function CS.Example.Members.AsyncSamples.FireAndForget() end

--- ValueTask is not registered in LuaCs and cannot be converted
---@async
---@return CS.System.Threading.Tasks.ValueTask
function CS.Example.Members.AsyncSamples.FlushAsync() end

---@async
---@param id integer
---@return CS.System.Threading.Tasks.Task<integer>
function CS.Example.Members.AsyncSamples.LoadAsync(id) end

---@async
---@return CS.System.Threading.Tasks.Task
function CS.Example.Members.AsyncSamples.PingAsync() end

--- ValueTask is not registered in LuaCs and cannot be converted
---@async
---@param key string
---@return CS.System.Threading.Tasks.ValueTask<string>
function CS.Example.Members.AsyncSamples.ReadAsync(key) end

--- ValueTask is not registered in LuaCs and cannot be converted
---@async
---@return CS.System.Threading.Tasks.ValueTask<integer>
function CS.Example.Members.AsyncSamples.TryReadCount() end

---@class CS.Example.Members.ConstructorSamples
---@field Id integer
---@field Name string
---@field Tags string[]
---@overload fun(): CS.Example.Members.ConstructorSamples
---@overload fun(id: integer): CS.Example.Members.ConstructorSamples
---@overload fun(id: integer, name: string, ...: string): CS.Example.Members.ConstructorSamples
CS.Example.Members.ConstructorSamples = {}

---@class CS.Example.Members.ExplicitImplementationSamples
---@field private ["Example.Core.IEntity.Id"] integer
---@field private ["Example.Core.IEntity.IsAlive"] boolean
---@field private ["Example.Core.IEntity.Name"] string
---@overload fun(): CS.Example.Members.ExplicitImplementationSamples
CS.Example.Members.ExplicitImplementationSamples = {}

---@param amount integer
---@return integer
function CS.Example.Members.ExplicitImplementationSamples.Damage(amount) end

---@private
---@param amount integer
---@return integer
---@overload fun(reason: string): string
function CS.Example.Members.ExplicitImplementationSamples.TakeDamage(amount) end

---@alias CS.Example.Members.FieldHandler fun()

---@enum CS.Example.Members.FieldKind
CS.Example.Members.FieldKind = {
    None = 0,
    Fire = 1,
}

---@class CS.Example.Members.FieldSamples
---@field Used integer
---@field protected Capacity integer
---@field Handler fun()
---@field Kind CS.Example.Members.FieldKind
---@field package Tag string
---@field private _used integer
---@field Empty CS.Example.Members.FieldSamples
---@field MaxSlots integer
---@field Prefix string
---@overload fun(): CS.Example.Members.FieldSamples
CS.Example.Members.FieldSamples = {}

function CS.Example.Members.FieldSamples.Fill() end

---@class CS.Example.Members.IndexerSamples
---@field private _byPriority table<CS.Example.Enums.Priority, string>
---@field private _values string[]
---@field [integer] string
---@field [CS.Example.Enums.Priority] string
---@overload fun(): CS.Example.Members.IndexerSamples
CS.Example.Members.IndexerSamples = {}

---@class CS.Example.Members.InternalCtorOnly
---@overload fun(): CS.Example.Members.InternalCtorOnly
CS.Example.Members.InternalCtorOnly = {}

---@return CS.Example.Members.InternalCtorOnly
function CS.Example.Members.InternalCtorOnly.Create() end

---@class CS.Example.Members.Meter
---@field Value number
---@operator add(CS.Example.Members.Meter): CS.Example.Members.Meter
---@operator sub(CS.Example.Members.Meter): CS.Example.Members.Meter
---@operator mul(number): CS.Example.Members.Meter
---@operator div(number): CS.Example.Members.Meter
---@overload fun(value: number): CS.Example.Members.Meter
CS.Example.Members.Meter = {}

---@class CS.Example.Members.OddAdder
---@field Value integer
---@operator add(CS.Example.Members.OddAdder): CS.Example.Members.OddAdder
---@overload fun(value: integer): CS.Example.Members.OddAdder
CS.Example.Members.OddAdder = {}

---@class CS.Example.Members.OperatorSamples
---@field Value integer
---@operator add(CS.Example.Members.OperatorSamples): CS.Example.Members.OperatorSamples
---@operator sub(CS.Example.Members.OperatorSamples): CS.Example.Members.OperatorSamples
---@operator unm: CS.Example.Members.OperatorSamples
---@overload fun(value: integer): CS.Example.Members.OperatorSamples
CS.Example.Members.OperatorSamples = {}

---@class CS.Example.Members.PrivateCtorOnly
---@field Instance CS.Example.Members.PrivateCtorOnly
---@overload fun(): CS.Example.Members.PrivateCtorOnly
CS.Example.Members.PrivateCtorOnly = {}

---@class CS.Example.Members.PropertyBase
---@field Label string
---@field Weight integer
CS.Example.Members.PropertyBase = {}

---@class CS.Example.Members.PropertySamples: CS.Example.Members.PropertyBase
---@field Count integer
---@field Doubled integer
---@field Label string
---@field Name string
---@field ReadOnlyName string
---@field Shared integer
---@field Tag string
---@field Weight integer
---@operator len: integer
---@overload fun(name: string): CS.Example.Members.PropertySamples
CS.Example.Members.PropertySamples = {}

function CS.Example.Members.PropertySamples.Increment() end

---@class CS.Example.Members.ProtectedCtorOnly
---@field Name string
---@overload fun(): CS.Example.Members.ProtectedCtorOnly
CS.Example.Members.ProtectedCtorOnly = {}

---@class CS.Example.Members.VisibilitySamples
---@field HiddenValue integer
---@field Visible integer
---@field protected Guarded integer
---@field package Shared integer
---@field private _hidden integer
---@overload fun(): CS.Example.Members.VisibilitySamples
CS.Example.Members.VisibilitySamples = {}

---@private
function CS.Example.Members.VisibilitySamples.Hidden() end

---@package
function CS.Example.Members.VisibilitySamples.Local() end

---@protected
function CS.Example.Members.VisibilitySamples.Shielded() end

function CS.Example.Members.VisibilitySamples.Touch() end
