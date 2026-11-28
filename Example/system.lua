---@meta

-- 生成结果中会引用少量 CLR 基础类型（基类、委托契约），
-- 这里声明最小占位类型，避免 LuaLS 报「未定义类型」。
-- 运行时这些值都是 userdata，因此不做任何表赋值。

---@class System.Object

---@class System.ValueType: System.Object

---@class System.MulticastDelegate: System.Object

---@class System.ICloneable

---@class System.Runtime.Serialization.ISerializable

---@class System.IAsyncResult
