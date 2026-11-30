namespace EmmyLuaDocxgen.Model;

internal enum MemberAccess
{
    Public,
    Protected,
    Package,
    Private
}

internal abstract record LuaTypeRef
{
    public static NamedTypeRef Nil { get; } = new("nil");

    public static NamedTypeRef Integer { get; } = new("integer");

    public static NamedTypeRef Number { get; } = new("number");

    public static NamedTypeRef Boolean { get; } = new("boolean");

    public static NamedTypeRef String { get; } = new("string");

    public static NamedTypeRef Userdata { get; } = new("userdata");

    public static NamedTypeRef Function { get; } = new("function");

    public static NamedTypeRef Any { get; } = new("any");
}

internal sealed record NamedTypeRef(string Name) : LuaTypeRef;

internal sealed record ArrayTypeRef(LuaTypeRef Element) : LuaTypeRef;

internal sealed record MapTypeRef(LuaTypeRef Key, LuaTypeRef Value) : LuaTypeRef;

internal sealed record UnionTypeRef(IReadOnlyList<LuaTypeRef> Members) : LuaTypeRef;

internal sealed record GenericTypeRef(string Name, IReadOnlyList<LuaTypeRef> Arguments) : LuaTypeRef;

internal sealed record FunctionTypeRef(
    IReadOnlyList<ParameterModel> Parameters,
    IReadOnlyList<LuaTypeRef> Returns) : LuaTypeRef;

internal sealed record ParameterModel(
    string Name,
    LuaTypeRef Type,
    bool IsOptional,
    bool IsVariadic)
{
    public const string VariadicName = "...";
}

internal sealed record ReturnModel(string? Name, LuaTypeRef Type);

internal abstract record MemberModel(string Name);

internal sealed record FieldModel(
    string Name,
    LuaTypeRef Type,
    MemberAccess Access,
    string? Documentation) : MemberModel(Name);

internal sealed record MethodModel(
    string Name,
    bool IsStatic,
    MemberAccess Access,
    IReadOnlyList<string> GenericParameters,
    IReadOnlyList<ParameterModel> Parameters,
    IReadOnlyList<ReturnModel> Returns,
    IReadOnlyList<FunctionTypeRef> Overloads,
    bool IsDeprecated,
    bool IsAsync,
    string? Documentation,
    string? UnavailableReason) : MemberModel(Name);

internal sealed record EventModel(
    string Name,
    MemberAccess Access,
    LuaTypeRef HandlerType,
    string? Documentation) : MemberModel(Name);

internal sealed record IndexerModel(
    LuaTypeRef KeyType,
    LuaTypeRef ValueType) : MemberModel("[]");

internal sealed record OperatorModel(
    string Operator,
    LuaTypeRef? InputType,
    LuaTypeRef ResultType) : MemberModel("operator");

internal enum TypeModelKind
{
    Class,
    Enum,
    DelegateAlias
}

internal sealed record EnumMemberModel(string Name, string Value);

internal sealed record TypeModel
{
    public required string Name { get; init; }

    public required string Namespace { get; init; }

    public required TypeModelKind Kind { get; init; }

    public IReadOnlyList<string> GenericParameters { get; init; } = [];

    public LuaTypeRef? BaseType { get; init; }

    public IReadOnlyList<MemberModel> Members { get; init; } = [];

    public IReadOnlyList<EnumMemberModel> EnumMembers { get; init; } = [];

    public LuaTypeRef? AliasType { get; init; }

    public bool IsDeprecated { get; init; }

    public string? Documentation { get; init; }

    public bool IsPlaceholder { get; init; }
}

internal sealed record LuaFileModel(
    string Namespace,
    IReadOnlyList<TypeModel> Types,
    IReadOnlyList<string> Provenance);

internal sealed record LuaGlobalModel(
    IReadOnlyList<string> Namespaces,
    IReadOnlyList<TypeModel> ExternalTypes);
