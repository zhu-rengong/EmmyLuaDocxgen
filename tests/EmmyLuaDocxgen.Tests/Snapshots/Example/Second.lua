---@meta

--- Auto-generated from Example.Second
--- Namespace: Example.Second

---@enum CS.Example.Second.ToolKind
CS.Example.Second.ToolKind = {
    Hand = 0,
    Drill = 1,
}

---@class CS.Example.Second.Toolbox
---@field Current CS.Example.Second.ToolKind
---@field Name string
---@field Tools CS.Example.Second.ToolKind[]
---@overload fun(): CS.Example.Second.Toolbox
---@overload fun(name: string, ...: CS.Example.Second.ToolKind): CS.Example.Second.Toolbox
CS.Example.Second.Toolbox = {}

---@return CS.Example.Second.Toolbox
function CS.Example.Second.Toolbox.CreateDefault() end

---@param tool CS.Example.Second.ToolKind
function CS.Example.Second.Toolbox.Select(tool) end
