---@meta

--- Auto-generated from Example
--- Namespace: Example.Namespaces.Deep.Inner

---@alias CS.Example.Namespaces.Deep.Inner.DeepHandler fun(kind: CS.Example.Namespaces.Deep.Inner.DeepKind)

---@enum CS.Example.Namespaces.Deep.Inner.DeepKind
CS.Example.Namespaces.Deep.Inner.DeepKind = {
    Alpha = 0,
    Beta = 1,
}

---@class CS.Example.Namespaces.Deep.Inner.DeepType
---@field Handler fun(kind: CS.Example.Namespaces.Deep.Inner.DeepKind)
---@field Kind CS.Example.Namespaces.Deep.Inner.DeepKind
---@field Path string
---@overload fun(): CS.Example.Namespaces.Deep.Inner.DeepType
CS.Example.Namespaces.Deep.Inner.DeepType = {}
