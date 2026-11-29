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
        "System.Enum",
        "System.Delegate",
        "System.MulticastDelegate"
    }.ToFrozenSet(StringComparer.Ordinal);

    private readonly BindingFlags _memberBindingFlags;
    private readonly TypeMapper _typeMapper;

    public TypeGenerator(TypeMapper typeMapper, bool includeNonPublic = true)
    {
        _typeMapper = typeMapper;
        _memberBindingFlags = includeNonPublic
            ? AllBindingFlags
            : AllBindingFlags & ~BindingFlags.NonPublic;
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
        GenericParameters = _typeMapper.GetGenericParameterNames(delegateType),
        Signature = _typeMapper.MapRequired(delegateType)
    };

    private LuaClass GenerateClass(Type clrType)
    {
        IReadOnlyList<string> genericParameters = _typeMapper.GetGenericParameterNames(clrType);

        var luaClass = new LuaClass
        {
            Name = _typeMapper.GetQualifiedTypeName(clrType),
            GenericParameters = genericParameters,
            BaseTypes = CollectBaseTypes(clrType),
            IsDeprecated = TypeHelper.IsObsolete(clrType)
        };

        GenerateFields(clrType, luaClass);
        GenerateIndexers(clrType, luaClass);
        GenerateOperators(clrType, luaClass);
        GenerateMethods(clrType, luaClass);
        GenerateGenericMethods(clrType, luaClass);
        GenerateConstructors(clrType, luaClass, genericParameters);

        return luaClass;
    }

    private List<LuaTypeExpr> CollectBaseTypes(Type clrType)
    {
        var baseTypes = new List<LuaTypeExpr>(4);
        string typeName = _typeMapper.GetQualifiedTypeName(clrType);

        Type? baseType = clrType.BaseType;

        if (baseType != null
            && !IsOmittedBaseType(baseType)
            && _typeMapper.GetQualifiedTypeName(baseType) != typeName)
        {
            baseTypes.Add(_typeMapper.MapRequired(baseType));
        }

        if (_typeMapper.TryGetLuaPrimitiveName(clrType, out string? primitiveName))
        {
            baseTypes.Add(new LuaNameType(primitiveName));
        }

        foreach (Type interfaceType in clrType.GetInterfaces())
        {
            if (interfaceType.Assembly != clrType.Assembly
                || _typeMapper.GetQualifiedTypeName(interfaceType) == typeName)
            {
                continue;
            }

            baseTypes.Add(_typeMapper.MapRequired(interfaceType));
        }

        return baseTypes;
    }

    private static bool IsOmittedBaseType(Type type) =>
        type.FullName is { } fullName && OmittedBaseTypeNames.Contains(fullName);

    private void GenerateFields(Type clrType, LuaClass luaClass)
    {
        HashSet<string> visitedNames = [];

        foreach (PropertyInfo property in clrType.GetProperties(_memberBindingFlags)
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

        foreach (FieldInfo field in clrType.GetFields(_memberBindingFlags).OrderBy(field => field.IsStatic))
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

        foreach (PropertyInfo property in clrType.GetProperties(_memberBindingFlags))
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
        var methods = clrType.GetMethods(_memberBindingFlags)
            .Where(method => method.IsSpecialName
                && !TypeHelper.IsGenericMethod(method)
                && !TypeHelper.IsCompilerGenerated(method));

        foreach (var method in methods)
        {
            Type[] parameterTypes = method.GetParameters()
                .Select(parameter => parameter.ParameterType)
                .ToArray();

            if (parameterTypes.Length < 1 || !IsDeclaringType(parameterTypes[0], clrType))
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

    private static bool IsDeclaringType(Type parameterType, Type clrType)
    {
        if (parameterType.IsGenericType && clrType.IsGenericTypeDefinition)
        {
            return parameterType.GetGenericTypeDefinition() == clrType;
        }

        return parameterType == clrType;
    }

    private void GenerateMethods(Type clrType, LuaClass luaClass)
    {
        var methodGroups = clrType.GetMethods(_memberBindingFlags)
            .Where(method => !method.IsSpecialName
                && !TypeHelper.IsGenericMethod(method)
                && !TypeHelper.IsCompilerGenerated(method))
            .GroupBy(method => new
            {
                Name = TypeHelper.GetSimpleMemberName(method),
                AccessModifier = method.AccessModifierMappingToLua(),
                IsAsync = TypeHelper.IsAsyncMethod(method)
            });

        foreach (var methodGroup in methodGroups)
        {
            List<MethodInfo> overloads = methodGroup
                .OrderBy(method => method.GetParameters().Length)
                .ToList();

            MethodInfo primaryMethod = overloads[0];
            IReadOnlyList<LuaGenericParameter> genericParameters =
                primaryMethod.IsStatic || clrType.IsGenericType
                    ? GenerateClassGenericParameters(clrType)
                    : [];
            int leadingGenericCount = primaryMethod.IsStatic ? genericParameters.Count : 0;

            var luaMethod = new LuaMethod
            {
                Name = methodGroup.Key.Name,
                IsAsync = methodGroup.Key.IsAsync,
                IsNodiscard = !TypeHelper.IsVoid(primaryMethod.ReturnType),
                IsDeprecated = TypeHelper.IsObsolete(primaryMethod),
                AccessModifier = methodGroup.Key.AccessModifier,
                GenericParameters = [.. genericParameters],
                Parameters = SignatureBuilder.GenerateParameters(primaryMethod, _typeMapper, leadingGenericCount),
                ReturnTypes = SignatureBuilder.GenerateReturnTypes(primaryMethod, _typeMapper)
            };

            luaMethod.Overloads.AddRange(overloads.Skip(1).Select(overloadMethod => new LuaFunctionType(
                SignatureBuilder.GenerateParameters(
                    overloadMethod,
                    _typeMapper,
                    overloadMethod.IsStatic ? genericParameters.Count : 0),
                SignatureBuilder.GenerateReturnTypes(overloadMethod, _typeMapper))));

            luaClass.Methods.Add(luaMethod);
        }
    }

    private void GenerateGenericMethods(Type clrType, LuaClass luaClass)
    {
        var genericMethods = clrType.GetMethods(_memberBindingFlags)
            .Where(method => !method.IsSpecialName
                && TypeHelper.IsGenericMethod(method)
                && !TypeHelper.IsCompilerGenerated(method));

        foreach (MethodInfo method in genericMethods)
        {
            List<LuaGenericParameter> methodGenericParameters = SignatureBuilder.GenerateGenericParameters(method, _typeMapper);
            List<LuaGenericParameter> genericParameters = method.IsStatic || clrType.IsGenericType
                ? [.. GenerateClassGenericParameters(clrType), .. methodGenericParameters]
                : methodGenericParameters;
            int leadingGenericCount = method.IsStatic ? genericParameters.Count : methodGenericParameters.Count;

            luaClass.Methods.Add(new LuaMethod
            {
                Name = TypeHelper.GetSimpleMemberName(method),
                IsAsync = TypeHelper.IsAsyncMethod(method),
                IsNodiscard = !TypeHelper.IsVoid(method.ReturnType),
                IsDeprecated = TypeHelper.IsObsolete(method),
                AccessModifier = method.AccessModifierMappingToLua(),
                GenericParameters = genericParameters,
                Parameters = SignatureBuilder.GenerateParameters(method, _typeMapper, leadingGenericCount),
                ReturnTypes = SignatureBuilder.GenerateReturnTypes(method, _typeMapper)
            });
        }
    }

    private void GenerateConstructors(Type clrType, LuaClass luaClass, IReadOnlyList<string> genericParameters)
    {
        string className = _typeMapper.GetQualifiedTypeName(clrType);
        var constructors = clrType.GetConstructors(PublicInstanceConstructorFlags)
            .OrderBy(constructor => constructor.GetParameters().Length)
            .ToList();

        if (constructors.Count == 0)
        {
            return;
        }

        List<LuaGenericParameter> classGenericParameters = clrType.IsGenericType
            ? SignatureBuilder.GenerateGenericParameters(clrType.GetGenericArguments(), _typeMapper)
            : [];
        LuaTypeExpr returnType = CreateTypeReference(className, genericParameters);
        int leadingGenericCount = genericParameters.Count;

        ConstructorInfo primaryConstructor = constructors[0];

        var luaConstructor = new LuaConstructor
        {
            IsDeprecated = TypeHelper.IsObsolete(primaryConstructor),
            AccessModifier = primaryConstructor.AccessModifierMappingToLua(),
            GenericParameters = classGenericParameters,
            Parameters = SignatureBuilder.GenerateParameters(primaryConstructor, _typeMapper, leadingGenericCount),
            ReturnTypes = [new LuaReturnType(returnType)]
        };

        luaConstructor.Overloads.AddRange(constructors.Skip(1).Select(overloadConstructor => new LuaFunctionType(
            SignatureBuilder.GenerateParameters(overloadConstructor, _typeMapper, leadingGenericCount),
            [new LuaReturnType(returnType)])));

        luaClass.Constructors.Add(luaConstructor);
    }

    private List<LuaGenericParameter> GenerateClassGenericParameters(Type clrType) =>
        clrType.IsGenericType
            ? SignatureBuilder.GenerateGenericParameters(clrType.GetGenericArguments(), _typeMapper)
            : [];

    private static LuaTypeExpr CreateTypeReference(string className, IReadOnlyList<string> genericParameters) =>
        genericParameters.Count == 0
            ? new LuaNameType(className)
            : new LuaGenericType(
                className,
                genericParameters.Select(parameter => (LuaTypeExpr)new LuaNameType(parameter)).ToList());
}
