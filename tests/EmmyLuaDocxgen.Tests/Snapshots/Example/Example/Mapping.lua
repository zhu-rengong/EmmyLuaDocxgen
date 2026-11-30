---@meta
--- Auto-generated from Example
--- Namespace: Example.Mapping

---@class Example.Mapping.ArraySamples: System.Object
---@field Values System.Int32[]
---@field Grid System.Int32[][]
---@field OptionalValues (System.Int32 | nil)[]
---@field Lines System.String[][]
---@field Filters (fun(entity: Example.Core.IEntity, minLevel?: System.Int32): System.Boolean)[]
---@field Groups System.Collections.Generic.List<System.Int32>[]
---@overload fun(): Example.Mapping.ArraySamples
CS.Example.Mapping.ArraySamples = {}

---@return Example.Mapping.ArraySamples
function CS.Example.Mapping.ArraySamples.__new() end

---@class Example.Mapping.CollectionSamples: System.Object
---@field Names System.Collections.Generic.List<System.String>
---@field Scores System.Collections.Generic.Dictionary<System.String, System.Int32>
---@field Ids System.Collections.Generic.HashSet<System.Int32>
---@field Pending System.Collections.Generic.Queue<System.String>
---@field History System.Collections.Generic.Stack<System.Int32>
---@field ReadOnlyNames System.Collections.Generic.IReadOnlyList<System.String>
---@field Sequence System.Collections.Generic.IEnumerable<System.Int32>
---@field Cursor System.Collections.Generic.IEnumerator<System.Int32>
---@field Pair System.Collections.Generic.KeyValuePair<System.String, System.Int32>
---@field Entry System.ValueTuple<System.Int32, System.String>
---@overload fun(): Example.Mapping.CollectionSamples
CS.Example.Mapping.CollectionSamples = {}

---@return Example.Mapping.CollectionSamples
function CS.Example.Mapping.CollectionSamples.__new() end

---@class Example.Mapping.ExternalTypeSamples: System.Object
---@field CreatedAt System.DateTime
---@field UpdatedAt System.DateTimeOffset
---@field Duration System.TimeSpan
---@field Id System.Guid
---@field Location System.Uri
---@field ApiVersion System.Version
---@overload fun(): Example.Mapping.ExternalTypeSamples
CS.Example.Mapping.ExternalTypeSamples = {}

---@return Example.Mapping.ExternalTypeSamples
function CS.Example.Mapping.ExternalTypeSamples.__new() end

---@class Example.Mapping.GenericSamples: System.Object
---@overload fun(): Example.Mapping.GenericSamples
CS.Example.Mapping.GenericSamples = {}

---@nodiscard
---@generic T : userdata
---@param generic0 userdata
---@param value T
---@return T
function CS.Example.Mapping.GenericSamples.Echo(generic0, value) end

---@nodiscard
---@generic T : Example.Core.Entity
---@param generic0 userdata
---@return T
function CS.Example.Mapping.GenericSamples.Pick(generic0) end

---@nodiscard
---@generic TIn : userdata
---@generic TOut : userdata
---@param generic0 userdata
---@param generic1 userdata
---@param input TIn
---@param fallback TOut
---@return TOut
function CS.Example.Mapping.GenericSamples.Convert(generic0, generic1, input, fallback) end

---@nodiscard
---@generic T : Example.Core.IEntity
---@param generic0 userdata
---@param value T
---@return T
function CS.Example.Mapping.GenericSamples.InterfaceBound(generic0, value) end

---@nodiscard
---@generic T : System.ValueType
---@param generic0 userdata
---@param value T
---@return T
function CS.Example.Mapping.GenericSamples.StructBound(generic0, value) end

---@nodiscard
---@generic T
---@param generic0 userdata
---@param value T
---@return T
function CS.Example.Mapping.GenericSamples.Unbound(generic0, value) end

---@nodiscard
---@generic T
---@param generic0 userdata
---@param generic02 System.Int32
---@return T
function CS.Example.Mapping.GenericSamples.Collide(generic0, generic02) end

---@return Example.Mapping.GenericSamples
function CS.Example.Mapping.GenericSamples.__new() end

---@class Example.Mapping.GenericContainer<T>: System.Object
---@field Value T
---@field Default T
---@overload fun(generic0: userdata, value: T): Example.Mapping.GenericContainer<T>
CS.Example.Mapping.GenericContainer = {}

---@nodiscard
---@generic T
---@return T
function CS.Example.Mapping.GenericContainer.Unwrap() end

---@nodiscard
---@generic T
---@param generic0 userdata
---@param value T
---@return Example.Mapping.GenericContainer<T>
function CS.Example.Mapping.GenericContainer.Create(generic0, value) end

---@nodiscard
---@generic T
---@param generic0 userdata
---@return System.Int32
function CS.Example.Mapping.GenericContainer.Count(generic0) end

---@nodiscard
---@generic T
---@generic TValue
---@param generic0 userdata
---@param value TValue
---@return TValue
function CS.Example.Mapping.GenericContainer.Echo(generic0, value) end

---@nodiscard
---@generic T
---@generic TValue
---@param generic0 userdata
---@param generic1 userdata
---@param value TValue
---@param fallback T
---@return T
function CS.Example.Mapping.GenericContainer.Choose(generic0, generic1, value, fallback) end

---@generic T
---@param generic0 userdata
---@param value T
---@return Example.Mapping.GenericContainer<T>
function CS.Example.Mapping.GenericContainer.__new(generic0, value) end

---@class Example.Mapping.NullableSamples: System.Object
---@field Count System.Int32 | nil
---@field Priority Example.Enums.Priority | nil
---@field Position Example.Core.Vector2Int | nil
---@field Filter fun(entity: Example.Core.IEntity, minLevel?: System.Int32): System.Boolean
---@field Timestamp System.DateTime | nil
---@overload fun(): Example.Mapping.NullableSamples
CS.Example.Mapping.NullableSamples = {}

---@return Example.Mapping.NullableSamples
function CS.Example.Mapping.NullableSamples.__new() end

---@class Example.Mapping.PrimitiveSamples: System.Object
---@field Flag System.Boolean
---@field SByteValue System.SByte
---@field Int16Value System.Int16
---@field Int32Value System.Int32
---@field Int64Value System.Int64
---@field ByteValue System.Byte
---@field UInt16Value System.UInt16
---@field UInt32Value System.UInt32
---@field UInt64Value System.UInt64
---@field SingleValue System.Single
---@field DoubleValue System.Double
---@field DecimalValue System.Decimal
---@field CharValue System.Char
---@field Text System.String
---@field Builder System.Text.StringBuilder
---@field Pointer System.IntPtr
---@field UnsignedPointer System.UIntPtr
---@field Payload System.Object
---@overload fun(): Example.Mapping.PrimitiveSamples
CS.Example.Mapping.PrimitiveSamples = {}

---@return Example.Mapping.PrimitiveSamples
function CS.Example.Mapping.PrimitiveSamples.__new() end

---@class Example.Mapping.CustomCollection: System.Object
---@field private _items System.Collections.Generic.List<System.String>
---@field [System.Int32] System.String
---@overload fun(): Example.Mapping.CustomCollection
CS.Example.Mapping.CustomCollection = {}

---@param value System.String
function CS.Example.Mapping.CustomCollection.Add(value) end

---@return Example.Mapping.CustomCollection
function CS.Example.Mapping.CustomCollection.__new() end

---@class Example.Mapping.GenericHolder: System.Object
---@field Payload System.Object
---@field Matrix System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>
---@field Buckets System.Collections.Generic.Dictionary<System.String, System.Collections.Generic.List<System.Int32>>
---@field Custom Example.Mapping.CustomCollection
---@overload fun(): Example.Mapping.GenericHolder
CS.Example.Mapping.GenericHolder = {}

---@return Example.Mapping.GenericHolder
function CS.Example.Mapping.GenericHolder.__new() end
