---@meta

--- Auto-generated from Example
--- Namespace: <global>

---@class CS.GlobalEntity
---@field Kind CS.GlobalKind
---@field Name string
---@field OnChanged fun(message: string)
---@overload fun(): CS.GlobalEntity
CS.GlobalEntity = {}

function CS.GlobalEntity.Raise() end

---@alias CS.GlobalHandler fun(message: string)

---@enum CS.GlobalKind
CS.GlobalKind = {
    None = 0,
    Custom = 1,
}
