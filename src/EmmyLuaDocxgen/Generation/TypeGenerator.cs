using System.Collections.Frozen;
using System.Reflection;
using EmmyLuaDocxgen.Lua;
using EmmyLuaDocxgen.Lua.Doc;
using EmmyLuaDocxgen.Lua.Printing;

namespace EmmyLuaDocxgen.Generation;

internal sealed class TypeGenerator
{
    private static readonly BindingFlags AllBindingFlags =
        BindingFlags.Public | BindingFlags.NonPublic |
        BindingFlags.Instance | BindingFlags.Static |
        BindingFlags.DeclaredOnly;

    private static readonly BindingFlags EnumValueFieldFlags =
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

    private static readonly BindingFlags PublicInstanceConstructorFlags =
        BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly;

    private static readonly FrozenSet<string> OmittedBaseTypeNames = new[]
    {
        "System.Object",
        "System.ValueType",
        "System.Enum",
        "System.Delegate",
        "System.MulticastDelegate"
    }.ToFrozenSet(StringComparer.Ordinal);

    private readonly TypeMapper _typeMapper;

    public TypeGenerator(TypeMapper typeMapper)
    {
        _typeMapper = typeMapper;
    }

    public LuaType GenerateFromReflection(Type type) => type switch
    {
        { IsEnum: true } => GenerateEnum(type),
        _ when TypeHelper.IsDelegateType(type) => GenerateDelegate(type),
        _ => GenerateClass(type)
    };

    private LuaEnum GenerateEnum(Type enumType)
    {
        var luaEnum = new LuaEnum
        {
            Name = _typeMapper.GetQualifiedTypeName(enumType)
        };

        var underlyingTypeName = enumType.GetField("value__", EnumValueFieldFlags)?.FieldType.FullName ?? "System.Int32";

        var members = enumType.GetFields(BindingFlags.Public | BindingFlags.Static)
            .Select(field => (field.Name, Value: field.GetRawConstantValue()))
            .Where(member => member.Value is not null)
            .OrderBy(member => ToUnsignedValue(member.Value!, underlyingTypeName))
            .Select(member => new LuaEnumMember(member.Name, Convert.ToInt32(member.Value).ToString()));

        luaEnum.Members.AddRange(members);

        return luaEnum;
    }

    private static ulong ToUnsignedValue(object value, string underlyingTypeName) => underlyingTypeName switch
    {
        "System.SByte" => unchecked((ulong)Convert.ToSByte(value)),
        "System.Int16" => unchecked((ulong)Convert.ToInt16(value)),
        "System.Int32" => unchecked((ulong)Convert.ToInt32(value)),
        "System.Int64" => unchecked((ulong)Convert.ToInt64(value)),
        "System.Byte" => Convert.ToByte(value),
        "System.UInt16" => Convert.ToUInt16(value),
        "System.UInt32" => Convert.ToUInt32(value),
        "System.UInt64" => Convert.ToUInt64(value),
        _ => Convert.ToUInt64(value)
    };

    private LuaDelegateAlias GenerateDelegate(Type delegateType) => new()
    {
        Name = _typeMapper.GetQualifiedTypeName(delegateType),
        Signature = _typeMapper.MapRequired(delegateType)
    };

    private LuaClass GenerateClass(Type clrType)
    {
        (List<string> baseTypes, bool includeInheritedMembers) = CollectBaseTypes(clrType);

        var luaClass = new LuaClass
        {
            Name = _typeMapper.GetQualifiedTypeName(clrType),
            BaseTypes = baseTypes,
            IsDeprecated = TypeHelper.IsObsolete(clrType)
        };

        GenerateFields(clrType, luaClass, includeInheritedMembers);

        GenerateIndexers(clrType, luaClass);

        GenerateOperators(clrType, luaClass);

        GenerateMethods(clrType, luaClass, includeInheritedMembers);

        GenerateGenericMethods(clrType, luaClass, includeInheritedMembers);

        GenerateConstructors(clrType, luaClass);

        return luaClass;
    }

    private (List<string> BaseTypes, bool IncludeInheritedMembers) CollectBaseTypes(Type clrType)
    {
        var baseTypes = new List<string>(4);
        bool includeInheritedMembers = false;

        Type? baseType = clrType.BaseType;

        if (baseType != null && !IsOmittedBaseType(baseType))
        {
            string baseTypeName = _typeMapper.GetQualifiedTypeName(baseType);
            includeInheritedMembers = baseTypeName == TypeMapper.UserdataTypeName;
            baseTypes.Add(baseTypeName);
        }

        foreach (Type interfaceType in clrType.GetInterfaces())
        {
            if (interfaceType.IsGenericType || interfaceType.Assembly != clrType.Assembly)
            {
                continue;
            }

            baseTypes.Add(_typeMapper.GetQualifiedTypeName(interfaceType));
        }

        return (baseTypes, includeInheritedMembers);
    }

    private static bool IsOmittedBaseType(Type type) =>
        type.FullName is { } fullName && OmittedBaseTypeNames.Contains(fullName);

    private void GenerateFields(Type clrType, LuaClass luaClass, bool includeInheritedMembers)
    {
        IEnumerable<Type> types = includeInheritedMembers ? TypeHelper.GetInheritanceHierarchy(clrType) : [clrType];

        HashSet<string> visitedNames = [];

        foreach (PropertyInfo property in types.SelectMany(type => type.GetProperties(AllBindingFlags))
                                            .Where(property => property.GetIndexParameters().Length == 0))
        {
            if (TypeHelper.IsCompilerGenerated(property) || visitedNames.Contains(property.Name))
            {
                continue;
            }

            luaClass.Fields.Add(new LuaFieldTag(
                TypeHelper.GetComplexMemberNameIfNecessary(property),
                _typeMapper.MapRequired(property.PropertyType),
                property.AccessModifierMappingToLua()));

            visitedNames.Add(property.Name);
        }

        foreach (FieldInfo field in types.SelectMany(type => type.GetFields(AllBindingFlags).OrderBy(field => field.IsStatic)))
        {
            if (TypeHelper.IsCompilerGenerated(field) || visitedNames.Contains(field.Name))
            {
                continue;
            }

            luaClass.Fields.Add(new LuaFieldTag(
                TypeHelper.GetComplexMemberNameIfNecessary(field),
                _typeMapper.MapRequired(field.FieldType),
                field.AccessModifierMappingToLua()));

            visitedNames.Add(field.Name);
        }
    }

    private void GenerateIndexers(Type clrType, LuaClass luaClass)
    {
        HashSet<string> visitedKeys = [];

        foreach (PropertyInfo property in clrType.GetProperties(AllBindingFlags))
        {
            ParameterInfo[] indexParameters = property.GetIndexParameters();

            if (indexParameters.Length != 1 || TypeHelper.IsCompilerGenerated(property))
            {
                continue;
            }

            LuaTypeExpr keyType = _typeMapper.MapRequired(indexParameters[0].ParameterType);

            if (visitedKeys.Add(LuaTypePrinter.Print(keyType, LuaTypePrecedence.Union)))
            {
                luaClass.Indexers.Add(new LuaIndexFieldTag(keyType, _typeMapper.MapRequired(property.PropertyType)));
            }
        }
    }

    private void GenerateOperators(Type clrType, LuaClass luaClass)
    {
        var methods = clrType.GetMethods(AllBindingFlags)
            .Where(method => method.IsSpecialName
                && !TypeHelper.IsGenericMethod(method)
                && !TypeHelper.IsCompilerGenerated(method));

        foreach (var method in methods)
        {
            Type[] parameterTypes = method.GetParameters()
                .Select(parameter => parameter.ParameterType)
                .ToArray();

            if (parameterTypes.Length < 1 || parameterTypes[0] != clrType)
            {
                continue;
            }

            (string Name, bool Binary)? mapping = method.Name switch
            {
                "op_Addition" => ("add", true),
                "op_Subtraction" => ("sub", true),
                "op_Multiply" => ("mul", true),
                "op_Division" => ("div", true),
                "op_UnaryNegation" => ("unm", false),
                _ => null
            };

            if (mapping is not { } luaOperator)
            {
                continue;
            }

            LuaTypeExpr? inputType = luaOperator.Binary && parameterTypes.Length > 1
                ? _typeMapper.MapRequired(parameterTypes[1])
                : null;

            luaClass.Operators.Add(new LuaOperatorTag(
                luaOperator.Name,
                inputType,
                _typeMapper.MapRequired(method.ReturnType)));
        }
    }

    private void GenerateMethods(Type clrType, LuaClass luaClass, bool includeInheritedMembers)
    {
        IEnumerable<Type> types = includeInheritedMembers ? TypeHelper.GetInheritanceHierarchy(clrType) : [clrType];

        var methodGroups = types
            .SelectMany(type => type.GetMethods(AllBindingFlags))
            .Where(method => !method.IsSpecialName
                && !TypeHelper.IsGenericMethod(method)
                && !TypeHelper.IsCompilerGenerated(method))
            .GroupBy(method => new
            {
                Name = TypeHelper.GetSimpleMemberName(method),
                AccessModifier = method.AccessModifierMappingToLua(),
                IsStatic = method.IsStatic,
                IsAsync = TypeHelper.IsAsyncMethod(method)
            });

        foreach (var methodGroup in methodGroups)
        {
            List<MethodInfo> overloads = methodGroup
                .OrderBy(method => method.GetParameters().Length)
                .ToList();

            MethodInfo primaryMethod = overloads[0];

            var luaMethod = new LuaMethod
            {
                Name = methodGroup.Key.Name,
                IsAsync = methodGroup.Key.IsAsync,
                IsNodiscard = !TypeHelper.IsVoid(primaryMethod.ReturnType),
                IsDeprecated = TypeHelper.IsObsolete(primaryMethod),
                AccessModifier = methodGroup.Key.AccessModifier,
                Parameters = SignatureBuilder.GenerateParameters(primaryMethod, _typeMapper),
                ReturnTypes = SignatureBuilder.GenerateReturnTypes(primaryMethod, _typeMapper)
            };

            luaMethod.Overloads.AddRange(overloads.Skip(1).Select(overloadMethod => new LuaFunctionType(
                SignatureBuilder.GenerateParameters(overloadMethod, _typeMapper),
                SignatureBuilder.GenerateReturnTypes(overloadMethod, _typeMapper))));

            luaClass.Methods.Add(luaMethod);
        }
    }

    private void GenerateGenericMethods(Type clrType, LuaClass luaClass, bool includeInheritedMembers)
    {
        IEnumerable<Type> types = includeInheritedMembers ? TypeHelper.GetInheritanceHierarchy(clrType) : [clrType];

        var genericMethods = types
            .SelectMany(type => type.GetMethods(AllBindingFlags))
            .Where(method => !method.IsSpecialName
                && TypeHelper.IsSupportedGenericMethod(method)
                && !TypeHelper.IsCompilerGenerated(method));

        foreach (MethodInfo method in genericMethods)
        {
            luaClass.Methods.Add(new LuaMethod
            {
                Name = TypeHelper.GetSimpleMemberName(method),
                IsAsync = TypeHelper.IsAsyncMethod(method),
                IsNodiscard = !TypeHelper.IsVoid(method.ReturnType),
                IsDeprecated = TypeHelper.IsObsolete(method),
                AccessModifier = method.AccessModifierMappingToLua(),
                GenericParameters = SignatureBuilder.GenerateGenericParameters(method, _typeMapper, checkGeneric: false),
                Parameters = SignatureBuilder.GenerateParameters(method, _typeMapper, prependGenericArgs: true),
                ReturnTypes = SignatureBuilder.GenerateReturnTypes(method, _typeMapper)
            });
        }
    }

    private void GenerateConstructors(Type clrType, LuaClass luaClass)
    {
        string className = _typeMapper.GetQualifiedTypeName(clrType);
        var constructors = clrType.GetConstructors(PublicInstanceConstructorFlags)
            .OrderBy(constructor => constructor.GetParameters().Length)
            .ToList();

        if (constructors.Count == 0)
        {
            return;
        }

        ConstructorInfo primaryConstructor = constructors[0];

        var luaConstructor = new LuaConstructor
        {
            IsDeprecated = TypeHelper.IsObsolete(primaryConstructor),
            AccessModifier = primaryConstructor.AccessModifierMappingToLua(),
            Parameters = SignatureBuilder.GenerateParameters(primaryConstructor, _typeMapper),
            ReturnTypes = [new LuaReturnType(new LuaNameType(className))]
        };

        luaConstructor.Overloads.AddRange(constructors.Skip(1).Select(overloadConstructor => new LuaFunctionType(
            SignatureBuilder.GenerateParameters(overloadConstructor, _typeMapper),
            [new LuaReturnType(new LuaNameType(className))])));

        luaClass.Constructors.Add(luaConstructor);
    }
}
