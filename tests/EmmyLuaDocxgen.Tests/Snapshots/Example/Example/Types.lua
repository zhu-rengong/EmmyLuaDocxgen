---@meta
--- Auto-generated from Example
--- Namespace: Example.Types

---@class Example.Types.SealedEnemy
---@field Name string
---@field Bounty integer
CS.Example.Types.SealedEnemy = {}

function CS.Example.Types.SealedEnemy.Flee() end

---@param name string
---@return Example.Types.SealedEnemy
function CS.Example.Types.SealedEnemy.__new(name) end

---@class Example.Types.AbstractUnit
---@field Armor integer
---@field Role string
CS.Example.Types.AbstractUnit = {}

---@nodiscard
---@return integer
function CS.Example.Types.AbstractUnit.Power() end

function CS.Example.Types.AbstractUnit.Boost() end

---@class Example.Types.LegacyException: System.Exception
---@field Code integer
CS.Example.Types.LegacyException = {}

---@param message string
---@return Example.Types.LegacyException
function CS.Example.Types.LegacyException.__new(message) end

---@class Example.Types.IReadable
CS.Example.Types.IReadable = {}

---@nodiscard
---@return string
function CS.Example.Types.IReadable.Read() end

---@class Example.Types.IWritable
CS.Example.Types.IWritable = {}

---@param value string
function CS.Example.Types.IWritable.Write(value) end

---@class Example.Types.IDuplex: Example.Types.IReadable, Example.Types.IWritable
---@field IsOpen boolean
CS.Example.Types.IDuplex = {}

---@class Example.Types.DuplexStream: Example.Types.IDuplex, Example.Types.IReadable, Example.Types.IWritable
---@field IsOpen boolean
CS.Example.Types.DuplexStream = {}

---@nodiscard
---@return string
function CS.Example.Types.DuplexStream.Read() end

---@param value string
function CS.Example.Types.DuplexStream.Write(value) end

---@return Example.Types.DuplexStream
function CS.Example.Types.DuplexStream.__new() end

---@class Example.Types.NoPublicCtor
---@field Tag string
CS.Example.Types.NoPublicCtor = {}

---@nodiscard
---@return Example.Types.NoPublicCtor
function CS.Example.Types.NoPublicCtor.Create() end

---@class Example.Types.IntBox: userdata
---@field Doubled integer
---@field Value integer
CS.Example.Types.IntBox = {}

---@nodiscard
---@return integer
function CS.Example.Types.IntBox.Unwrap() end

---@nodiscard
---@return System.Type
function CS.Example.Types.IntBox.GetType() end

---@nodiscard
---@return userdata
function CS.Example.Types.IntBox.MemberwiseClone() end

---@protected
function CS.Example.Types.IntBox.Finalize() end

---@nodiscard
---@return string
function CS.Example.Types.IntBox.ToString() end

---@nodiscard
---@param obj userdata
---@return boolean
function CS.Example.Types.IntBox.Equals(obj) end

---@nodiscard
---@param objA userdata
---@param objB userdata
---@return boolean
function CS.Example.Types.IntBox.Equals(objA, objB) end

---@nodiscard
---@param objA userdata
---@param objB userdata
---@return boolean
function CS.Example.Types.IntBox.ReferenceEquals(objA, objB) end

---@nodiscard
---@return integer
function CS.Example.Types.IntBox.GetHashCode() end

---@param value integer
---@return Example.Types.IntBox
function CS.Example.Types.IntBox.__new(value) end

---@class Example.Types.UnitRegistry
---@field Count integer
---@field DefaultName string
CS.Example.Types.UnitRegistry = {}

function CS.Example.Types.UnitRegistry.Register() end
