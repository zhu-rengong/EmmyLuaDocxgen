---@meta
--- Auto-generated from Example
--- Namespace: Example.Enums

---@enum Example.Enums.Priority
CS.Example.Enums.Priority = {
    Normal = 0,
    High = 1,
    Critical = 2,
    Low = -1,
}

---@enum Example.Enums.SignalFlags
CS.Example.Enums.SignalFlags = {
    None = 0,
    Ready = 1,
    Busy = 2,
    Dead = 4,
}

---@enum Example.Enums.AliasCode
CS.Example.Enums.AliasCode = {
    None = 0,
    Default = 0,
    Unknown = 99,
}

---@enum Example.Enums.BigId
CS.Example.Enums.BigId = {
    First = 1,
    Second = 2,
    Max = 2147483647,
    BeyondInt32 = 2147483648,
    Min = -9223372036854775808,
}

---@enum Example.Enums.EmptyKind
CS.Example.Enums.EmptyKind = {}

---@class Example.Enums.KindContainer: System.Object
---@field Kind Example.Enums.KindContainer.NestedKind
---@overload fun(): Example.Enums.KindContainer
CS.Example.Enums.KindContainer = {}

---@return Example.Enums.KindContainer
function CS.Example.Enums.KindContainer.__new() end

---@enum Example.Enums.KindContainer.NestedKind
CS.Example.Enums.KindContainer.NestedKind = {
    Alpha = 0,
    Beta = 1,
}
