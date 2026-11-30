---@meta
--- Auto-generated from Example.Second
--- Namespace: Example.Second

---@enum Example.Second.ToolKind
CS.Example.Second.ToolKind = {
    Hand = 0,
    Drill = 1,
}

---@class Example.Second.Toolbox: System.Object
---@field Name System.String
---@field Tools Example.Second.ToolKind[]
---@field Current Example.Second.ToolKind
---@overload fun(): Example.Second.Toolbox
---@overload fun(name: System.String, ...: Example.Second.ToolKind): Example.Second.Toolbox
CS.Example.Second.Toolbox = {}

---@param tool Example.Second.ToolKind
function CS.Example.Second.Toolbox.Select(tool) end

---@nodiscard
---@return Example.Second.Toolbox
function CS.Example.Second.Toolbox.CreateDefault() end

---@overload fun(name: System.String, ...: Example.Second.ToolKind): Example.Second.Toolbox
---@return Example.Second.Toolbox
function CS.Example.Second.Toolbox.__new() end
