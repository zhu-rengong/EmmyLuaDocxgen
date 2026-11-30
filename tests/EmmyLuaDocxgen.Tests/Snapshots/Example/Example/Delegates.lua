---@meta
--- Auto-generated from Example
--- Namespace: Example.Delegates

---@alias Example.Delegates.NotifyHandler fun(message: System.String)

---@alias Example.Delegates.ScoreSelector fun(entity: Example.Core.IEntity, weight: System.Int32): System.Int32

---@alias Example.Delegates.LevelFilter fun(entity: Example.Core.IEntity, minLevel?: System.Int32): System.Boolean

---@alias Example.Delegates.BatchHandler fun(...: System.Int32)

---@alias Example.Delegates.GenericFactory<T> fun(): T

---@alias Example.Delegates.GenericConverter<T, TResult> fun(value: T): TResult

---@class Example.Delegates.DelegateHolder: System.Object
---@field OnNotify fun(message: System.String)
---@field Selector fun(entity: Example.Core.IEntity, weight: System.Int32): System.Int32
---@field Filter fun(entity: Example.Core.IEntity, minLevel?: System.Int32): System.Boolean
---@field Batch fun(...: System.Int32)
---@field Factory fun(): System.Int32
---@field Converter fun(value: System.Int32): System.String
---@field Callback fun(value: System.Int32): System.Int32
---@overload fun(): Example.Delegates.DelegateHolder
CS.Example.Delegates.DelegateHolder = {}

---@return Example.Delegates.DelegateHolder
function CS.Example.Delegates.DelegateHolder.__new() end

---@alias Example.Delegates.DelegateHolder.NestedCallback fun(value: System.Int32): System.Int32
