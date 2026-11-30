---@meta

--- Auto-generated from Example
--- Namespace: Example.Delegates

---@alias CS.Example.Delegates.BatchHandler fun(values: integer[])

---@class CS.Example.Delegates.DelegateHolder
---@field Batch fun(values: integer[])
---@field Callback fun(value: integer): integer
---@field Converter fun(value: integer): string
---@field Factory fun(): integer
---@field Filter fun(entity: CS.Example.Core.IEntity, minLevel?: integer): boolean
---@field OnNotify fun(message: string)
---@field Selector fun(entity: CS.Example.Core.IEntity, weight: integer): integer
---@overload fun(): CS.Example.Delegates.DelegateHolder
CS.Example.Delegates.DelegateHolder = {}

---@alias CS.Example.Delegates.DelegateHolder.NestedCallback fun(value: integer): integer

---@alias CS.Example.Delegates.GenericConverter<T, TResult> fun(value: T): TResult

---@alias CS.Example.Delegates.GenericFactory<T> fun(): T

---@alias CS.Example.Delegates.LevelFilter fun(entity: CS.Example.Core.IEntity, minLevel?: integer): boolean

---@alias CS.Example.Delegates.NotifyHandler fun(message: string)

---@alias CS.Example.Delegates.ScoreSelector fun(entity: CS.Example.Core.IEntity, weight: integer): integer
