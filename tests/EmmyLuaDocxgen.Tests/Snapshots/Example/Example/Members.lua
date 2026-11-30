---@meta
--- Auto-generated from Example
--- Namespace: Example.Members

---@class Example.Members.AsyncSamples: System.Object
---@overload fun(): Example.Members.AsyncSamples
CS.Example.Members.AsyncSamples = {}

---@nodiscard
---@async
---@return System.Threading.Tasks.Task
function CS.Example.Members.AsyncSamples.PingAsync() end

---@nodiscard
---@async
---@param id System.Int32
---@return System.Threading.Tasks.Task<System.Int32>
function CS.Example.Members.AsyncSamples.LoadAsync(id) end

---@nodiscard
---@async
---@return System.Threading.Tasks.ValueTask
function CS.Example.Members.AsyncSamples.FlushAsync() end

---@nodiscard
---@async
---@param key System.String
---@return System.Threading.Tasks.ValueTask<System.String>
function CS.Example.Members.AsyncSamples.ReadAsync(key) end

---@async
function CS.Example.Members.AsyncSamples.FireAndForget() end

---@nodiscard
---@async
---@return System.Threading.Tasks.ValueTask<System.Int32>
function CS.Example.Members.AsyncSamples.TryReadCount() end

---@return Example.Members.AsyncSamples
function CS.Example.Members.AsyncSamples.__new() end

---@class Example.Members.ConstructorSamples: System.Object
---@field Id System.Int32
---@field Name System.String
---@field Tags System.String[]
---@overload fun(): Example.Members.ConstructorSamples
---@overload fun(id: System.Int32): Example.Members.ConstructorSamples
---@overload fun(id: System.Int32, name: System.String, ...: System.String): Example.Members.ConstructorSamples
CS.Example.Members.ConstructorSamples = {}

---@overload fun(id: System.Int32): Example.Members.ConstructorSamples
---@overload fun(id: System.Int32, name: System.String, ...: System.String): Example.Members.ConstructorSamples
---@return Example.Members.ConstructorSamples
function CS.Example.Members.ConstructorSamples.__new() end

---@class Example.Members.PrivateCtorOnly: System.Object
---@field Instance Example.Members.PrivateCtorOnly
CS.Example.Members.PrivateCtorOnly = {}

---@class Example.Members.InternalCtorOnly: System.Object
CS.Example.Members.InternalCtorOnly = {}

---@nodiscard
---@return Example.Members.InternalCtorOnly
function CS.Example.Members.InternalCtorOnly.Create() end

---@class Example.Members.ProtectedCtorOnly: System.Object
---@field Name System.String
CS.Example.Members.ProtectedCtorOnly = {}

---@class Example.Members.ExplicitImplementationSamples: System.Object, Example.Core.IEntity
---@field private ["Example.Core.IEntity.Id"] System.Int32
---@field private ["Example.Core.IEntity.Name"] System.String
---@field private ["Example.Core.IEntity.IsAlive"] System.Boolean
---@overload fun(): Example.Members.ExplicitImplementationSamples
CS.Example.Members.ExplicitImplementationSamples = {}

---@private
---@nodiscard
---@param amount System.Int32
---@return System.Int32
function CS.Example.Members.ExplicitImplementationSamples.TakeDamage(amount) end

---@nodiscard
---@param amount System.Int32
---@return System.Int32
function CS.Example.Members.ExplicitImplementationSamples.Damage(amount) end

---@nodiscard
---@param reason System.String
---@return System.String
function CS.Example.Members.ExplicitImplementationSamples.TakeDamage(reason) end

---@return Example.Members.ExplicitImplementationSamples
function CS.Example.Members.ExplicitImplementationSamples.__new() end

---@enum Example.Members.FieldKind
CS.Example.Members.FieldKind = {
    None = 0,
    Fire = 1,
}

---@alias Example.Members.FieldHandler fun()

---@class Example.Members.FieldSamples: System.Object
---@field Used System.Int32
---@field Kind Example.Members.FieldKind
---@field Handler fun()
---@field protected Capacity System.Int32
---@field package Tag System.String
---@field private _used System.Int32
---@field MaxSlots System.Int32
---@field Prefix System.String
---@field Empty Example.Members.FieldSamples
---@overload fun(): Example.Members.FieldSamples
CS.Example.Members.FieldSamples = {}

function CS.Example.Members.FieldSamples.Fill() end

---@return Example.Members.FieldSamples
function CS.Example.Members.FieldSamples.__new() end

---@class Example.Members.IndexerSamples: System.Object
---@field private _values System.Collections.Generic.List<System.String>
---@field private _byPriority System.Collections.Generic.Dictionary<Example.Enums.Priority, System.String>
---@field [System.Int32] System.String
---@field [System.String] System.String
---@field [Example.Enums.Priority] System.String
---@overload fun(): Example.Members.IndexerSamples
CS.Example.Members.IndexerSamples = {}

---@return Example.Members.IndexerSamples
function CS.Example.Members.IndexerSamples.__new() end

---@class Example.Members.OperatorSamples: System.Object
---@field Value System.Int32
---@operator add(Example.Members.OperatorSamples): Example.Members.OperatorSamples
---@operator sub(Example.Members.OperatorSamples): Example.Members.OperatorSamples
---@operator unm: Example.Members.OperatorSamples
---@overload fun(value: System.Int32): Example.Members.OperatorSamples
CS.Example.Members.OperatorSamples = {}

---@param value System.Int32
---@return Example.Members.OperatorSamples
function CS.Example.Members.OperatorSamples.__new(value) end

---@class Example.Members.Meter: System.ValueType
---@field Value System.Double
---@operator add(Example.Members.Meter): Example.Members.Meter
---@operator sub(Example.Members.Meter): Example.Members.Meter
---@operator mul(System.Double): Example.Members.Meter
---@operator div(System.Double): Example.Members.Meter
---@overload fun(value: System.Double): Example.Members.Meter
CS.Example.Members.Meter = {}

---@param value System.Double
---@return Example.Members.Meter
function CS.Example.Members.Meter.__new(value) end

---@class Example.Members.OddAdder: System.Object
---@field Value System.Int32
---@overload fun(value: System.Int32): Example.Members.OddAdder
CS.Example.Members.OddAdder = {}

---@param value System.Int32
---@return Example.Members.OddAdder
function CS.Example.Members.OddAdder.__new(value) end

---@class Example.Members.PropertyBase: System.Object
---@field Label System.String
---@field Weight System.Int32
CS.Example.Members.PropertyBase = {}

---@class Example.Members.PropertySamples: Example.Members.PropertyBase
---@field Name System.String
---@field ReadOnlyName System.String
---@field Count System.Int32
---@field Shared System.Int32
---@field Tag System.String
---@field Label System.String
---@field Weight System.Int32
---@field Doubled System.Int32
---@overload fun(name: System.String): Example.Members.PropertySamples
CS.Example.Members.PropertySamples = {}

function CS.Example.Members.PropertySamples.Increment() end

---@param name System.String
---@return Example.Members.PropertySamples
function CS.Example.Members.PropertySamples.__new(name) end

---@class Example.Members.VisibilitySamples: System.Object
---@field Visible System.Int32
---@field HiddenValue System.Int32
---@field private _hidden System.Int32
---@field protected Guarded System.Int32
---@field package Shared System.Int32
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
