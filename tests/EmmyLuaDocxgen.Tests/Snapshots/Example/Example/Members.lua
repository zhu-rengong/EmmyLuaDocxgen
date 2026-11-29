---@meta
--- Auto-generated from Example
--- Namespace: Example.Members

---@class Example.Members.AsyncSamples
---@overload fun(): Example.Members.AsyncSamples
CS.Example.Members.AsyncSamples = {}

---@nodiscard
---@async
---@return System.Threading.Tasks.Task
function CS.Example.Members.AsyncSamples.PingAsync() end

---@nodiscard
---@async
---@param id integer
---@return System.Threading.Tasks.Task<integer>
function CS.Example.Members.AsyncSamples.LoadAsync(id) end

---@nodiscard
---@async
---@return System.Threading.Tasks.ValueTask
function CS.Example.Members.AsyncSamples.FlushAsync() end

---@nodiscard
---@async
---@param key string
---@return System.Threading.Tasks.ValueTask<string>
function CS.Example.Members.AsyncSamples.ReadAsync(key) end

---@async
function CS.Example.Members.AsyncSamples.FireAndForget() end

---@return Example.Members.AsyncSamples
function CS.Example.Members.AsyncSamples.__new() end

---@class Example.Members.ConstructorSamples
---@field Id integer
---@field Name string
---@field Tags string[]
---@overload fun(): Example.Members.ConstructorSamples
---@overload fun(id: integer): Example.Members.ConstructorSamples
---@overload fun(id: integer, name: string, ...: string): Example.Members.ConstructorSamples
CS.Example.Members.ConstructorSamples = {}

---@overload fun(id: integer): Example.Members.ConstructorSamples
---@overload fun(id: integer, name: string, ...: string): Example.Members.ConstructorSamples
---@return Example.Members.ConstructorSamples
function CS.Example.Members.ConstructorSamples.__new() end

---@class Example.Members.PrivateCtorOnly
---@field Instance Example.Members.PrivateCtorOnly
CS.Example.Members.PrivateCtorOnly = {}

---@class Example.Members.InternalCtorOnly
CS.Example.Members.InternalCtorOnly = {}

---@nodiscard
---@return Example.Members.InternalCtorOnly
function CS.Example.Members.InternalCtorOnly.Create() end

---@class Example.Members.ProtectedCtorOnly
---@field Name string
CS.Example.Members.ProtectedCtorOnly = {}

---@class Example.Members.ExplicitImplementationSamples: Example.Core.IEntity
---@field private ["Example.Core.IEntity.Id"] integer
---@field private ["Example.Core.IEntity.Name"] string
---@field private ["Example.Core.IEntity.IsAlive"] boolean
---@overload fun(): Example.Members.ExplicitImplementationSamples
CS.Example.Members.ExplicitImplementationSamples = {}

---@private
---@nodiscard
---@param amount integer
---@return integer
function CS.Example.Members.ExplicitImplementationSamples.TakeDamage(amount) end

---@nodiscard
---@param amount integer
---@return integer
function CS.Example.Members.ExplicitImplementationSamples.Damage(amount) end

---@return Example.Members.ExplicitImplementationSamples
function CS.Example.Members.ExplicitImplementationSamples.__new() end

---@enum Example.Members.FieldKind
CS.Example.Members.FieldKind = {
    None = 0,
    Fire = 1,
}

---@alias Example.Members.FieldHandler fun()

---@class Example.Members.FieldSamples
---@field Used integer
---@field Kind Example.Members.FieldKind
---@field Handler fun()
---@field protected Capacity integer
---@field package Tag string
---@field private _used integer
---@field MaxSlots integer
---@field Prefix string
---@field Empty Example.Members.FieldSamples
---@overload fun(): Example.Members.FieldSamples
CS.Example.Members.FieldSamples = {}

function CS.Example.Members.FieldSamples.Fill() end

---@return Example.Members.FieldSamples
function CS.Example.Members.FieldSamples.__new() end

---@class Example.Members.IndexerSamples
---@field private _values System.Collections.Generic.List<string>
---@field private _byPriority System.Collections.Generic.Dictionary<Example.Enums.Priority, string>
---@field [integer] string
---@field [string] string
---@field [Example.Enums.Priority] string
---@overload fun(): Example.Members.IndexerSamples
CS.Example.Members.IndexerSamples = {}

---@return Example.Members.IndexerSamples
function CS.Example.Members.IndexerSamples.__new() end

---@class Example.Members.OperatorSamples
---@field Value integer
---@operator add(Example.Members.OperatorSamples): Example.Members.OperatorSamples
---@operator sub(Example.Members.OperatorSamples): Example.Members.OperatorSamples
---@operator unm: Example.Members.OperatorSamples
---@overload fun(value: integer): Example.Members.OperatorSamples
CS.Example.Members.OperatorSamples = {}

---@param value integer
---@return Example.Members.OperatorSamples
function CS.Example.Members.OperatorSamples.__new(value) end

---@class Example.Members.Meter
---@field Value number
---@operator add(Example.Members.Meter): Example.Members.Meter
---@operator sub(Example.Members.Meter): Example.Members.Meter
---@operator mul(number): Example.Members.Meter
---@operator div(number): Example.Members.Meter
---@overload fun(value: number): Example.Members.Meter
CS.Example.Members.Meter = {}

---@param value number
---@return Example.Members.Meter
function CS.Example.Members.Meter.__new(value) end

---@class Example.Members.OddAdder
---@field Value integer
---@overload fun(value: integer): Example.Members.OddAdder
CS.Example.Members.OddAdder = {}

---@param value integer
---@return Example.Members.OddAdder
function CS.Example.Members.OddAdder.__new(value) end

---@class Example.Members.PropertyBase
---@field Label string
---@field Weight integer
CS.Example.Members.PropertyBase = {}

---@class Example.Members.PropertySamples: Example.Members.PropertyBase
---@field Name string
---@field ReadOnlyName string
---@field Count integer
---@field Shared integer
---@field Tag string
---@field Label string
---@field Weight integer
---@field Doubled integer
---@overload fun(name: string): Example.Members.PropertySamples
CS.Example.Members.PropertySamples = {}

function CS.Example.Members.PropertySamples.Increment() end

---@param name string
---@return Example.Members.PropertySamples
function CS.Example.Members.PropertySamples.__new(name) end

---@class Example.Members.VisibilitySamples
---@field Visible integer
---@field HiddenValue integer
---@field private _hidden integer
---@field protected Guarded integer
---@field package Shared integer
---@overload fun(): Example.Members.VisibilitySamples
CS.Example.Members.VisibilitySamples = {}

function CS.Example.Members.VisibilitySamples.Touch() end

---@private
function CS.Example.Members.VisibilitySamples.Hidden() end

---@protected
function CS.Example.Members.VisibilitySamples.Shielded() end

---@package
function CS.Example.Members.VisibilitySamples.Local() end

---@return Example.Members.VisibilitySamples
function CS.Example.Members.VisibilitySamples.__new() end
