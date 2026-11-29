---@meta
--- Auto-generated from Example
--- Namespace: Example.Types

---@class Example.Types.SealedEnemy
---@field Name string
---@field Bounty integer
---@overload fun(name: string): Example.Types.SealedEnemy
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
---@overload fun(message: string): Example.Types.LegacyException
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
---@overload fun(): Example.Types.DuplexStream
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

---@class Example.Types.Box<T>
---@field Value T
---@overload fun(generic0: userdata, value: T): Example.Types.Box<T>
CS.Example.Types.Box = {}

---@nodiscard
---@generic T
---@return T
function CS.Example.Types.Box.Unwrap() end

---@generic T
---@param generic0 userdata
---@param value T
---@return Example.Types.Box<T>
function CS.Example.Types.Box.__new(generic0, value) end

---@class Example.Types.IntBox: Example.Types.Box<integer>
---@field Doubled integer
---@overload fun(value: integer): Example.Types.IntBox
CS.Example.Types.IntBox = {}

---@param value integer
---@return Example.Types.IntBox
function CS.Example.Types.IntBox.__new(value) end

---@class Example.Types.UnitRegistry
---@field Count integer
---@field DefaultName string
CS.Example.Types.UnitRegistry = {}

function CS.Example.Types.UnitRegistry.Register() end

---@class Example.Types.GenericBox<T>
---@field Value T
---@overload fun(generic0: userdata): Example.Types.GenericBox<T>
CS.Example.Types.GenericBox = {}

---@generic T
---@param generic0 userdata
---@return Example.Types.GenericBox<T>
function CS.Example.Types.GenericBox.__new(generic0) end

---@class Example.Types.IRepository<T>
---@field Count integer
CS.Example.Types.IRepository = {}

---@generic T
---@param value T
function CS.Example.Types.IRepository.Add(value) end

---@nodiscard
---@generic T
---@param index integer
---@return T
function CS.Example.Types.IRepository.Get(index) end

---@class Example.Types.IReadOnlyRepository<T>: Example.Types.IRepository<T>
CS.Example.Types.IReadOnlyRepository = {}

---@nodiscard
---@generic T
---@param value T
---@return boolean
function CS.Example.Types.IReadOnlyRepository.Contains(value) end

---@class Example.Types.Repository<T>: Example.Types.IReadOnlyRepository<T>, Example.Types.IRepository<T>
---@field Count integer
---@field private _items System.Collections.Generic.List<T>
---@overload fun(generic0: userdata): Example.Types.Repository<T>
CS.Example.Types.Repository = {}

---@generic T
---@param value T
function CS.Example.Types.Repository.Add(value) end

---@nodiscard
---@generic T
---@param index integer
---@return T
function CS.Example.Types.Repository.Get(index) end

---@nodiscard
---@generic T
---@param value T
---@return boolean
function CS.Example.Types.Repository.Contains(value) end

---@nodiscard
---@generic T
---@param generic0 userdata
---@return Example.Types.Repository<T>
function CS.Example.Types.Repository.Empty(generic0) end

---@generic T
---@param generic0 userdata
---@return Example.Types.Repository<T>
function CS.Example.Types.Repository.__new(generic0) end

---@class Example.Types.Pair<TKey, TValue>
---@field Key TKey
---@field Value TValue
---@overload fun(generic0: userdata, generic1: userdata, key: TKey, value: TValue): Example.Types.Pair<TKey, TValue>
CS.Example.Types.Pair = {}

---@nodiscard
---@generic TKey
---@generic TValue
---@return Example.Types.Pair<TValue, TKey>
function CS.Example.Types.Pair.Swap() end

---@nodiscard
---@generic TKey
---@generic TValue
---@param generic0 userdata
---@param generic1 userdata
---@param key TKey
---@param value TValue
---@return Example.Types.Pair<TKey, TValue>
function CS.Example.Types.Pair.Create(generic0, generic1, key, value) end

---@generic TKey
---@generic TValue
---@param generic0 userdata
---@param generic1 userdata
---@param key TKey
---@param value TValue
---@return Example.Types.Pair<TKey, TValue>
function CS.Example.Types.Pair.__new(generic0, generic1, key, value) end

---@class Example.Types.GenericMeter<T>
---@field Value T
---@overload fun(generic0: userdata, value: T): Example.Types.GenericMeter<T>
CS.Example.Types.GenericMeter = {}

---@nodiscard
---@generic T : System.ValueType
---@param generic0 userdata
---@param value T
---@return Example.Types.GenericMeter<T>
function CS.Example.Types.GenericMeter.Of(generic0, value) end

---@generic T : System.ValueType
---@param generic0 userdata
---@param value T
---@return Example.Types.GenericMeter<T>
function CS.Example.Types.GenericMeter.__new(generic0, value) end

---@class Example.Types.NestedGenericOuter<TOuter>
---@overload fun(generic0: userdata): Example.Types.NestedGenericOuter<TOuter>
CS.Example.Types.NestedGenericOuter = {}

---@generic TOuter
---@param generic0 userdata
---@return Example.Types.NestedGenericOuter<TOuter>
function CS.Example.Types.NestedGenericOuter.__new(generic0) end

---@class Example.Types.NestedGenericOuter.Inner<TOuter, TInner>
---@field OuterValue TOuter
---@field InnerValue TInner
---@overload fun(generic0: userdata, generic1: userdata): Example.Types.NestedGenericOuter.Inner<TOuter, TInner>
CS.Example.Types.NestedGenericOuter.Inner = {}

---@generic TOuter
---@generic TInner
---@param generic0 userdata
---@param generic1 userdata
---@return Example.Types.NestedGenericOuter.Inner<TOuter, TInner>
function CS.Example.Types.NestedGenericOuter.Inner.__new(generic0, generic1) end
