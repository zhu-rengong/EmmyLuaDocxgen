---@meta
--- Auto-generated from Example
--- Namespace: Example.Mapping

---@class Example.Mapping.ArraySamples
---@field Values integer[]
---@field Grid integer[][]
---@field OptionalValues (integer | nil)[]
---@field Lines string[][]
---@field Filters (fun(entity: Example.Core.IEntity, minLevel?: integer): boolean)[]
---@field Groups (userdata | { [integer]: integer } | (fun(): integer))[]
CS.Example.Mapping.ArraySamples = {}

---@return Example.Mapping.ArraySamples
function CS.Example.Mapping.ArraySamples.__new() end

---@class Example.Mapping.CollectionSamples
---@field Names userdata | { [integer]: string } | (fun(): string)
---@field Scores userdata | { [string]: integer } | (fun(): userdata)
---@field Ids userdata | (fun(): integer)
---@field Pending userdata | (fun(): string)
---@field History userdata | (fun(): integer)
---@field ReadOnlyNames userdata | { [integer]: string } | (fun(): string)
---@field Sequence userdata | (fun(): integer)
---@field Cursor userdata | (fun(): integer)
---@field Pair userdata
---@field Entry userdata
CS.Example.Mapping.CollectionSamples = {}

---@return Example.Mapping.CollectionSamples
function CS.Example.Mapping.CollectionSamples.__new() end

---@class Example.Mapping.ExternalTypeSamples
---@field CreatedAt System.DateTime
---@field UpdatedAt System.DateTimeOffset
---@field Duration System.TimeSpan
---@field Id System.Guid
---@field Location System.Uri
---@field ApiVersion System.Version
CS.Example.Mapping.ExternalTypeSamples = {}

---@return Example.Mapping.ExternalTypeSamples
function CS.Example.Mapping.ExternalTypeSamples.__new() end

---@class Example.Mapping.GenericSamples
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
---@generic T : System.ValueType
---@param generic0 userdata
---@param value T
---@return T
function CS.Example.Mapping.GenericSamples.StructBound(generic0, value) end

---@return Example.Mapping.GenericSamples
function CS.Example.Mapping.GenericSamples.__new() end

---@class Example.Mapping.NullableSamples
---@field Count integer | nil
---@field Priority Example.Enums.Priority | nil
---@field Position Example.Core.Vector2Int | nil
---@field Filter fun(entity: Example.Core.IEntity, minLevel?: integer): boolean
---@field Timestamp System.DateTime | nil
CS.Example.Mapping.NullableSamples = {}

---@return Example.Mapping.NullableSamples
function CS.Example.Mapping.NullableSamples.__new() end

---@class Example.Mapping.PrimitiveSamples
---@field Flag boolean
---@field SByteValue integer
---@field Int16Value integer
---@field Int32Value integer
---@field Int64Value integer
---@field ByteValue integer
---@field UInt16Value integer
---@field UInt32Value integer
---@field UInt64Value integer
---@field SingleValue number
---@field DoubleValue number
---@field DecimalValue number
---@field CharValue string
---@field Text string
---@field Builder string
---@field Pointer integer
---@field UnsignedPointer integer
---@field Payload userdata
CS.Example.Mapping.PrimitiveSamples = {}

---@return Example.Mapping.PrimitiveSamples
function CS.Example.Mapping.PrimitiveSamples.__new() end

---@class Example.Mapping.CustomCollection
---@field private _items userdata | { [integer]: string } | (fun(): string)
---@field [integer] string
CS.Example.Mapping.CustomCollection = {}

---@param value string
function CS.Example.Mapping.CustomCollection.Add(value) end

---@return Example.Mapping.CustomCollection
function CS.Example.Mapping.CustomCollection.__new() end

---@class Example.Mapping.GenericHolder
---@field Payload userdata
---@field Matrix userdata | { [integer]: userdata | { [integer]: integer } | (fun(): integer) } | (fun(): (userdata | { [integer]: integer } | (fun(): integer)))
---@field Buckets userdata | { [string]: userdata | { [integer]: integer } | (fun(): integer) } | (fun(): userdata)
---@field Custom Example.Mapping.CustomCollection
CS.Example.Mapping.GenericHolder = {}

---@return Example.Mapping.GenericHolder
function CS.Example.Mapping.GenericHolder.__new() end
