---@meta
--- Auto-generated from Example
--- Namespace: Example.Namespaces.Deep.Inner

---@enum Example.Namespaces.Deep.Inner.DeepKind
CS.Example.Namespaces.Deep.Inner.DeepKind = {
    Alpha = 0,
    Beta = 1,
}

---@alias Example.Namespaces.Deep.Inner.DeepHandler fun(kind: Example.Namespaces.Deep.Inner.DeepKind)

---@class Example.Namespaces.Deep.Inner.DeepType: System.Object
---@field Handler fun(kind: Example.Namespaces.Deep.Inner.DeepKind)
---@field Kind Example.Namespaces.Deep.Inner.DeepKind
---@field Path System.String
---@overload fun(): Example.Namespaces.Deep.Inner.DeepType
CS.Example.Namespaces.Deep.Inner.DeepType = {}

---@return Example.Namespaces.Deep.Inner.DeepType
function CS.Example.Namespaces.Deep.Inner.DeepType.__new() end
