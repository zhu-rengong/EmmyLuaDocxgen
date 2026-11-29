---@meta
--- Auto-generated from Example
--- Namespace: -

---@enum GlobalKind
CS.GlobalKind = {
    None = 0,
    Custom = 1,
}

---@alias GlobalHandler fun(message: System.String)

---@class GlobalEntity: System.Object
---@field Name System.String
---@field Kind GlobalKind
---@field OnChanged fun(message: System.String)
---@overload fun(): GlobalEntity
CS.GlobalEntity = {}

function CS.GlobalEntity.Raise() end

---@return GlobalEntity
function CS.GlobalEntity.__new() end
