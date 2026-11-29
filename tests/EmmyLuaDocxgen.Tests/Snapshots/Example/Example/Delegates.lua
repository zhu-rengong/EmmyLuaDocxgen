---@meta
--- Auto-generated from Example
--- Namespace: Example.Delegates

---@alias Example.Delegates.NotifyHandler fun(message: string)

---@alias Example.Delegates.ScoreSelector fun(entity: Example.Core.IEntity, weight: integer): integer

---@alias Example.Delegates.LevelFilter fun(entity: Example.Core.IEntity, minLevel?: integer): boolean

---@alias Example.Delegates.BatchHandler fun(...: integer)

---@class Example.Delegates.DelegateHolder
---@field OnNotify fun(message: string)
---@field Selector fun(entity: Example.Core.IEntity, weight: integer): integer
---@field Filter fun(entity: Example.Core.IEntity, minLevel?: integer): boolean
---@field Batch fun(...: integer)
---@field Factory fun(): integer
---@field Callback fun(value: integer): integer
CS.Example.Delegates.DelegateHolder = {}

---@return Example.Delegates.DelegateHolder
function CS.Example.Delegates.DelegateHolder.__new() end

---@alias Example.Delegates.DelegateHolder.NestedCallback fun(value: integer): integer
