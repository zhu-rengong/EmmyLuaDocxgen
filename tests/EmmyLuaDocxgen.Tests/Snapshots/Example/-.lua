---@meta
--- Auto-generated from Example
--- Namespace: -

---@enum GlobalKind
CS.GlobalKind = {
    None = 0,
    Custom = 1,
}

---@alias GlobalHandler fun(message: string)

---@class GlobalEntity
---@field Name string
---@field Kind GlobalKind
---@field OnChanged fun(message: string)
---@overload fun(): GlobalEntity
CS.GlobalEntity = {}

function CS.GlobalEntity.Raise() end

---@return GlobalEntity
function CS.GlobalEntity.__new() end
