---@meta

--- Auto-generated from Example
--- Namespace: Example.Mapping

---@class CS.Example.Mapping.ArraySamples
---@field Filters (fun(entity: CS.Example.Core.IEntity, minLevel?: integer): boolean)[]
---@field Grid integer[][]
---@field Groups integer[][]
---@field Lines string[][]
---@field OptionalValues (integer | nil)[]
---@field Values integer[]
---@overload fun(): CS.Example.Mapping.ArraySamples
CS.Example.Mapping.ArraySamples = {}

---@class CS.Example.Mapping.CollectionSamples
---@field Cursor CS.System.Collections.Generic.IEnumerator<integer>
---@field Entry CS.System.ValueTuple<integer, string>
---@field History fun(): integer
---@field Ids fun(): integer
---@field Names string[]
---@field Pair CS.System.Collections.Generic.KeyValuePair<string, integer>
---@field Pending fun(): string
---@field ReadOnlyNames fun(): string
---@field Scores table<string, integer>
---@field Sequence fun(): integer
---@overload fun(): CS.Example.Mapping.CollectionSamples
CS.Example.Mapping.CollectionSamples = {}

---@class CS.Example.Mapping.CustomCollection
---@field private _items string[]
---@field [integer] string
---@overload fun(): CS.Example.Mapping.CustomCollection
CS.Example.Mapping.CustomCollection = {}

---@param value string
function CS.Example.Mapping.CustomCollection.Add(value) end

---@class CS.Example.Mapping.ExternalTypeSamples
---@field ApiVersion CS.System.Version
---@field CreatedAt CS.System.DateTime
---@field Duration CS.System.TimeSpan
---@field Id CS.System.Guid
---@field Location CS.System.Uri
---@field UpdatedAt CS.System.DateTimeOffset
---@overload fun(): CS.Example.Mapping.ExternalTypeSamples
CS.Example.Mapping.ExternalTypeSamples = {}

---@class CS.Example.Mapping.GenericContainer<T>
---@field Value T
---@field Default T
---@overload fun(value: T): CS.Example.Mapping.GenericContainer<T>
CS.Example.Mapping.GenericContainer = {}

---@generic TValue
---@param generic0 userdata
---@param value TValue
---@param fallback T
---@return T
function CS.Example.Mapping.GenericContainer.Choose(generic0, value, fallback) end

---@generic TValue
---@param generic0 userdata
---@param value TValue
---@return TValue
function CS.Example.Mapping.GenericContainer.Echo(generic0, value) end

---@class CS.Example.Mapping.GenericHolder
---@field Buckets table<string, integer[]>
---@field Custom CS.Example.Mapping.CustomCollection
---@field Matrix integer[][]
---@field Payload any
---@overload fun(): CS.Example.Mapping.GenericHolder
CS.Example.Mapping.GenericHolder = {}

---@class CS.Example.Mapping.GenericSamples
---@overload fun(): CS.Example.Mapping.GenericSamples
CS.Example.Mapping.GenericSamples = {}

---@generic T
---@param generic0_2 userdata
---@param generic0 integer
---@return T
function CS.Example.Mapping.GenericSamples.Collide(generic0_2, generic0) end

---@generic TIn
---@generic TOut
---@param generic0 userdata
---@param generic1 userdata
---@param input TIn
---@param fallback TOut
---@return TOut
function CS.Example.Mapping.GenericSamples.Convert(generic0, generic1, input, fallback) end

---@generic T
---@param generic0 userdata
---@param value T
---@return T
function CS.Example.Mapping.GenericSamples.Echo(generic0, value) end

---@generic T
---@param generic0 userdata
---@param value T
---@return T
function CS.Example.Mapping.GenericSamples.InterfaceBound(generic0, value) end

---@generic T
---@param generic0 userdata
---@return T
function CS.Example.Mapping.GenericSamples.Pick(generic0) end

---@generic T
---@param generic0 userdata
---@param value T
---@return T
function CS.Example.Mapping.GenericSamples.StructBound(generic0, value) end

---@generic T
---@param generic0 userdata
---@param value T
---@return T
function CS.Example.Mapping.GenericSamples.Unbound(generic0, value) end

---@class CS.Example.Mapping.NullableSamples
---@field Count integer | nil
---@field Filter fun(entity: CS.Example.Core.IEntity, minLevel?: integer): boolean
---@field Position CS.Example.Core.Vector2Int | nil
---@field Priority CS.Example.Enums.Priority | nil
---@field Timestamp CS.System.DateTime | nil
---@overload fun(): CS.Example.Mapping.NullableSamples
CS.Example.Mapping.NullableSamples = {}

---@class CS.Example.Mapping.PrimitiveSamples
---@field Builder CS.System.Text.StringBuilder
---@field ByteValue integer
---@field CharValue string
---@field DecimalValue number
---@field DoubleValue number
---@field Flag boolean
---@field Int16Value integer
---@field Int32Value integer
---@field Int64Value integer
---@field Payload any
---@field Pointer CS.System.IntPtr
---@field SByteValue integer
---@field SingleValue number
---@field Text string
---@field UInt16Value integer
---@field UInt32Value integer
---@field UInt64Value string
---@field UnsignedPointer CS.System.UIntPtr
---@overload fun(): CS.Example.Mapping.PrimitiveSamples
CS.Example.Mapping.PrimitiveSamples = {}
