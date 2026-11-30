---@meta

--- Auto-generated from Example
--- Namespace: Example.Interop

---@class CS.Example.Interop.IndexedSamples
---@field Count integer
---@field private _labels table<string, string>
---@field private _names table<integer, string>
---@field [integer] string
---@operator len: integer
---@overload fun(): CS.Example.Interop.IndexedSamples
CS.Example.Interop.IndexedSamples = {}

---@return CS.System.Collections.IEnumerator
function CS.Example.Interop.IndexedSamples.GetEnumerator() end

---@class CS.Example.Interop.InteropSamples
---@field Changed CS.EventFacade<fun(sender: any, e: CS.System.EventArgs)>
---@overload fun(): CS.Example.Interop.InteropSamples
CS.Example.Interop.InteropSamples = {}

---@param total integer
---@param delta integer
---@return integer
---@return integer
function CS.Example.Interop.InteropSamples.Accumulate(total, delta) end

---@param value integer
---@return nil
---@return integer
function CS.Example.Interop.InteropSamples.Bump(value) end

---@param ... string
---@return integer
function CS.Example.Interop.InteropSamples.Count(...) end

---@param value integer
---@return integer
function CS.Example.Interop.InteropSamples.Double(value) end

function CS.Example.Interop.InteropSamples.Noop() end

function CS.Example.Interop.InteropSamples.Raise() end

---@param value number
---@param factor? number
---@return number
function CS.Example.Interop.InteropSamples.Scale(value, factor) end

---@param value integer
---@return nil
---@return integer
---@return integer
function CS.Example.Interop.InteropSamples.Split(value) end

---@param key string
---@return boolean
---@return string
function CS.Example.Interop.InteropSamples.TryPeek(key) end

---@generic T
---@param generic0 userdata
---@param value T
---@return T
function CS.Example.Interop.InteropSamples.Echo(generic0, value) end

---@class CS.Example.Interop.Registry
---@field Count integer
---@field Version string
CS.Example.Interop.Registry = {}

function CS.Example.Interop.Registry.Track() end

---@class CS.Example.Interop.Registry.Entry
---@field Name string
---@overload fun(): CS.Example.Interop.Registry.Entry
CS.Example.Interop.Registry.Entry = {}

---@class CS.Example.Interop.Vector
---@field X number
---@field Y number
---@operator add(CS.Example.Interop.Vector): CS.Example.Interop.Vector
---@operator sub(CS.Example.Interop.Vector): CS.Example.Interop.Vector
---@operator unm: CS.Example.Interop.Vector
---@operator mul(number): CS.Example.Interop.Vector
---@operator mod(number): CS.Example.Interop.Vector
---@overload fun(x: number, y: number): CS.Example.Interop.Vector
CS.Example.Interop.Vector = {}

---@param other CS.Example.Interop.Vector
---@return integer
function CS.Example.Interop.Vector.CompareTo(other) end
