---@meta
--- Auto-generated from Example
--- Namespace: Example.Types

---@class Example.Types.SealedEnemy: System.Object
---@field Name System.String
---@field Bounty System.Int32
---@overload fun(name: System.String): Example.Types.SealedEnemy
CS.Example.Types.SealedEnemy = {}

function CS.Example.Types.SealedEnemy.Flee() end

---@param name System.String
---@return Example.Types.SealedEnemy
function CS.Example.Types.SealedEnemy.__new(name) end

---@class Example.Types.AbstractUnit: System.Object
---@field Armor System.Int32
---@field Role System.String
CS.Example.Types.AbstractUnit = {}

---@nodiscard
---@return System.Int32
function CS.Example.Types.AbstractUnit.Power() end

function CS.Example.Types.AbstractUnit.Boost() end

---@class Example.Types.LegacyException: System.Exception
---@field Code System.Int32
---@overload fun(message: System.String): Example.Types.LegacyException
CS.Example.Types.LegacyException = {}

---@param message System.String
---@return Example.Types.LegacyException
function CS.Example.Types.LegacyException.__new(message) end

---@class Example.Types.IReadable
CS.Example.Types.IReadable = {}

---@nodiscard
---@return System.String
function CS.Example.Types.IReadable.Read() end

---@class Example.Types.IWritable
CS.Example.Types.IWritable = {}

---@param value System.String
function CS.Example.Types.IWritable.Write(value) end

---@class Example.Types.IDuplex: Example.Types.IReadable, Example.Types.IWritable
---@field IsOpen System.Boolean
CS.Example.Types.IDuplex = {}

---@class Example.Types.DuplexStream: System.Object, Example.Types.IDuplex, Example.Types.IReadable, Example.Types.IWritable
---@field IsOpen System.Boolean
---@overload fun(): Example.Types.DuplexStream
CS.Example.Types.DuplexStream = {}

---@nodiscard
---@return System.String
function CS.Example.Types.DuplexStream.Read() end

---@param value System.String
function CS.Example.Types.DuplexStream.Write(value) end

---@return Example.Types.DuplexStream
function CS.Example.Types.DuplexStream.__new() end

---@class Example.Types.NoPublicCtor: System.Object
---@field Tag System.String
CS.Example.Types.NoPublicCtor = {}

---@nodiscard
---@return Example.Types.NoPublicCtor
function CS.Example.Types.NoPublicCtor.Create() end

---@class Example.Types.Box<T>: System.Object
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

---@class Example.Types.IntBox: Example.Types.Box<System.Int32>
---@field Doubled System.Int32
---@overload fun(value: System.Int32): Example.Types.IntBox
CS.Example.Types.IntBox = {}

---@param value System.Int32
---@return Example.Types.IntBox
function CS.Example.Types.IntBox.__new(value) end

---@class Example.Types.UnitRegistry: System.Object
---@field Count System.Int32
---@field DefaultName System.String
CS.Example.Types.UnitRegistry = {}

function CS.Example.Types.UnitRegistry.Register() end

---@class Example.Types.GenericBox<T>: System.Object
---@field Value T
---@overload fun(generic0: userdata): Example.Types.GenericBox<T>
CS.Example.Types.GenericBox = {}

---@generic T
---@param generic0 userdata
---@return Example.Types.GenericBox<T>
function CS.Example.Types.GenericBox.__new(generic0) end

---@class Example.Types.IRepository<T>
---@field Count System.Int32
CS.Example.Types.IRepository = {}

---@generic T
---@param value T
function CS.Example.Types.IRepository.Add(value) end

---@nodiscard
---@generic T
---@param index System.Int32
---@return T
function CS.Example.Types.IRepository.Get(index) end

---@class Example.Types.IReadOnlyRepository<T>: Example.Types.IRepository<T>
CS.Example.Types.IReadOnlyRepository = {}

---@nodiscard
---@generic T
---@param value T
---@return System.Boolean
function CS.Example.Types.IReadOnlyRepository.Contains(value) end

---@class Example.Types.Repository<T>: System.Object, Example.Types.IReadOnlyRepository<T>, Example.Types.IRepository<T>
---@field Count System.Int32
---@field private _items System.Collections.Generic.List<T>
---@overload fun(generic0: userdata): Example.Types.Repository<T>
CS.Example.Types.Repository = {}

---@generic T
---@param value T
function CS.Example.Types.Repository.Add(value) end

---@nodiscard
---@generic T
---@param index System.Int32
---@return T
function CS.Example.Types.Repository.Get(index) end

---@nodiscard
---@generic T
---@param value T
---@return System.Boolean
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

---@class Example.Types.Pair<TKey, TValue>: System.Object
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

---@class Example.Types.GenericMeter<T>: System.ValueType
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

---@class Example.Types.NestedGenericOuter<TOuter>: System.Object
---@overload fun(generic0: userdata): Example.Types.NestedGenericOuter<TOuter>
CS.Example.Types.NestedGenericOuter = {}

---@generic TOuter
---@param generic0 userdata
---@return Example.Types.NestedGenericOuter<TOuter>
function CS.Example.Types.NestedGenericOuter.__new(generic0) end

---@class Example.Types.NestedGenericOuter.Inner<TOuter, TInner>: System.Object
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
