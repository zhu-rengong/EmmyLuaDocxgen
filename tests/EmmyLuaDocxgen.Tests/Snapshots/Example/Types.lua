---@meta

--- Auto-generated from Example
--- Namespace: Example.Types

---@class CS.Example.Types.AbstractUnit
---@field Armor integer
---@field Role string
CS.Example.Types.AbstractUnit = {}

function CS.Example.Types.AbstractUnit.Boost() end

---@return integer
function CS.Example.Types.AbstractUnit.Power() end

---@class CS.Example.Types.Box<T>
---@field Value T
---@overload fun(value: T): CS.Example.Types.Box<T>
CS.Example.Types.Box = {}

---@class CS.Example.Types.DuplexStream
---@field IsOpen boolean
---@overload fun(): CS.Example.Types.DuplexStream
CS.Example.Types.DuplexStream = {}

---@return string
function CS.Example.Types.DuplexStream.Read() end

---@param value string
function CS.Example.Types.DuplexStream.Write(value) end

---@class CS.Example.Types.GenericBox<T>
---@field Value T
---@overload fun(): CS.Example.Types.GenericBox<T>
CS.Example.Types.GenericBox = {}

---@class CS.Example.Types.GenericMeter<T>
---@field Value T
---@overload fun(value: T): CS.Example.Types.GenericMeter<T>
CS.Example.Types.GenericMeter = {}

---@class CS.Example.Types.IDuplex: CS.Example.Types.IReadable
---@field IsOpen boolean
CS.Example.Types.IDuplex = {}

---@class CS.Example.Types.IReadOnlyRepository<T>: CS.Example.Types.IRepository<T>
CS.Example.Types.IReadOnlyRepository = {}

---@class CS.Example.Types.IReadable
CS.Example.Types.IReadable = {}

---@return string
function CS.Example.Types.IReadable.Read() end

---@class CS.Example.Types.IRepository<T>
---@field Count integer
---@operator len: integer
CS.Example.Types.IRepository = {}

---@class CS.Example.Types.IWritable
CS.Example.Types.IWritable = {}

---@param value string
function CS.Example.Types.IWritable.Write(value) end

---@class CS.Example.Types.IntBox: CS.Example.Types.Box<integer>
---@field Doubled integer
---@overload fun(value: integer): CS.Example.Types.IntBox
CS.Example.Types.IntBox = {}

---@class CS.Example.Types.LegacyException: CS.System.Exception
---@field Code integer
---@overload fun(message: string): CS.Example.Types.LegacyException
CS.Example.Types.LegacyException = {}

---@class CS.Example.Types.NestedGenericOuter<TOuter>
---@overload fun(): CS.Example.Types.NestedGenericOuter<TOuter>
CS.Example.Types.NestedGenericOuter = {}

---@class CS.Example.Types.NestedGenericOuter.Inner<TOuter, TInner>
---@field InnerValue TInner
---@field OuterValue TOuter
---@overload fun(): CS.Example.Types.NestedGenericOuter.Inner<TOuter, TInner>
CS.Example.Types.NestedGenericOuter.Inner = {}

---@class CS.Example.Types.NoPublicCtor
---@field Tag string
---@overload fun(): CS.Example.Types.NoPublicCtor
CS.Example.Types.NoPublicCtor = {}

---@return CS.Example.Types.NoPublicCtor
function CS.Example.Types.NoPublicCtor.Create() end

---@class CS.Example.Types.Pair<TKey, TValue>
---@field Key TKey
---@field Value TValue
---@overload fun(key: TKey, value: TValue): CS.Example.Types.Pair<TKey, TValue>
CS.Example.Types.Pair = {}

---@class CS.Example.Types.Repository<T>
---@field Count integer
---@field private _items T[]
---@operator len: integer
---@overload fun(): CS.Example.Types.Repository<T>
CS.Example.Types.Repository = {}

---@class CS.Example.Types.SealedEnemy
---@field Bounty integer
---@field Name string
---@overload fun(name: string): CS.Example.Types.SealedEnemy
CS.Example.Types.SealedEnemy = {}

function CS.Example.Types.SealedEnemy.Flee() end

---@class CS.Example.Types.UnitRegistry
---@field Count integer
---@field DefaultName string
CS.Example.Types.UnitRegistry = {}

function CS.Example.Types.UnitRegistry.Register() end
