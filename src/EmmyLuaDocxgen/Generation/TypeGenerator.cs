using System.Reflection;
using EmmyLuaDocxgen.Lua;

namespace EmmyLuaDocxgen.Generation;

internal sealed class TypeGenerator
{
    private static readonly BindingFlags AllBindingFlags =
        BindingFlags.Public | BindingFlags.NonPublic |
        BindingFlags.Instance | BindingFlags.Static |
        BindingFlags.DeclaredOnly;

    private static readonly BindingFlags EnumValueFieldFlags =
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

    private readonly TypeMapper _typeMapper;

    public TypeGenerator(TypeMapper typeMapper)
    {
        _typeMapper = typeMapper;
    }

    public LuaType GenerateFromReflection(Type type)
    {
        return type.IsEnum
            ? GenerateEnum(type)
            : GenerateClass(type);
    }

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

    private LuaClass GenerateClass(Type clrType)
    {
        var baseTypes = CollectBaseTypes(clrType, out bool isPrimaryBaseUserdata);

        var luaClass = new LuaClass
        {
            Name = _typeMapper.GetQualifiedTypeName(clrType),
            BaseType = baseTypes.Count > 0 ? string.Join(", ", baseTypes) : null
        };

        GenerateFields(clrType, luaClass, findAllMembers: isPrimaryBaseUserdata);

        GenerateOperators(clrType, luaClass);

        GenerateMethods(clrType, luaClass, findAllMembers: isPrimaryBaseUserdata);

        GenerateGenericMethods(clrType, luaClass, findAllMembers: isPrimaryBaseUserdata);

        GenerateConstructors(clrType, luaClass);

        return luaClass;
    }

    private List<string> CollectBaseTypes(Type clrType, out bool isPrimaryBaseUserdata)
    {
        Type[] interfaces = clrType.GetInterfaces();
        var baseTypes = new List<string>(8 + interfaces.Length);

        var baseType = clrType.BaseType;
        isPrimaryBaseUserdata = false;

        if (baseType != null && !TypeHelper.IsObject(baseType))
        {
            string name = _typeMapper.GetQualifiedTypeName(baseType);
            isPrimaryBaseUserdata = name == "userdata";
            baseTypes.Add(name);
        }
        else if (!clrType.IsInterface && !TypeHelper.IsObject(clrType))
        {
            baseTypes.Add(TypeMapper.Object);
        }

        foreach (Type interfaceType in interfaces)
        {
            if (interfaceType.IsGenericType)
            {
                continue;
            }

            baseTypes.Add(_typeMapper.GetQualifiedTypeName(interfaceType));
        }

        var compositeType = new CompositeType(3);
        compositeType.AddPartsByCollectingFrom(clrType, _typeMapper);

        if (!string.IsNullOrEmpty(compositeType.StringRepresentation))
        {
            baseTypes.Add(compositeType.StringRepresentation);
        }

        return baseTypes;
    }

    private void GenerateFields(Type clrType, LuaClass luaClass, bool findAllMembers = false)
    {
        var types = findAllMembers ? TypeHelper.GetInheritanceHierarchy(clrType) : [clrType];

        HashSet<string> visitedNames = [];

        foreach (PropertyInfo property in types.SelectMany(type => type.GetProperties(AllBindingFlags))
                                            .Where(property => property.GetIndexParameters().Length == 0))
        {
            if (TypeHelper.IsCompilerGenerated(property) || visitedNames.Contains(property.Name))
            {
                continue;
            }

            var field = GenerateField(TypeHelper.GetComplexMemberNameIfNecessary(property), property.PropertyType, property.AccessModifierMappingToLua());
            luaClass.Fields.Add(field);

            visitedNames.Add(property.Name);
        }

        foreach (FieldInfo field in types.SelectMany(type => type.GetFields(AllBindingFlags).OrderBy(field => field.IsStatic)))
        {
            if (TypeHelper.IsCompilerGenerated(field) || visitedNames.Contains(field.Name))
            {
                continue;
            }

            var luaField = GenerateField(TypeHelper.GetComplexMemberNameIfNecessary(field), field.FieldType, field.AccessModifierMappingToLua());
            luaClass.Fields.Add(luaField);

            visitedNames.Add(field.Name);
        }
    }

    private LuaField GenerateField(string name, Type fieldType, LuaAccessModifier accessModifier)
    {
        var field = new LuaField
        {
            Name = name,
            Type = _typeMapper.MapToLuaType(fieldType),
            AccessModifier = accessModifier
        };

        return field;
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

            LuaOperator? luaOperator = new()
            {
                ResultingType = _typeMapper.MapToLuaType(method.ReturnType)
            };

            luaOperator = method switch
            {
                { Name: "op_Addition" } => luaOperator with { Name = "add", Binary = true },
                { Name: "op_Subtraction" } => luaOperator with { Name = "sub", Binary = true },
                { Name: "op_Multiply" } => luaOperator with { Name = "mul", Binary = true },
                { Name: "op_Division" } => luaOperator with { Name = "div", Binary = true },
                { Name: "op_UnaryNegation" } => luaOperator with { Name = "unm", Binary = false },
                _ => null
            };

            if (luaOperator != null)
            {
                if (luaOperator.Binary)
                {
                    luaOperator = luaOperator with
                    {
                        InputType = _typeMapper.MapToLuaType(parameterTypes[1])
                    };
                }

                luaClass.Operators.Add(luaOperator);
            }
        }
    }

    private void GenerateMethods(Type clrType, LuaClass luaClass, bool findAllMembers = false)
    {
        var className = _typeMapper.GetQualifiedTypeName(clrType);

        var methodGroups = (findAllMembers ? TypeHelper.GetInheritanceHierarchy(clrType) : [clrType])
            .SelectMany(type => type.GetMethods(AllBindingFlags))
            .Where(method => !TypeHelper.IsGenericMethod(method) && !TypeHelper.IsCompilerGenerated(method))
            .GroupBy(method => new
            {
                Name = TypeHelper.GetSimpleMemberName(method),
                AccessModifier = method.AccessModifierMappingToLua(),
                IsMethodCallWithImplicitSelf = !method.IsStatic,
                IsAsync = TypeHelper.IsAsyncMethod(method)
            })
            .Select(group => new
            {
                group.Key.Name,
                group.Key.AccessModifier,
                group.Key.IsMethodCallWithImplicitSelf,
                group.Key.IsAsync,
                Overloads = group.ToList()
            });

        foreach (var methodGroup in methodGroups)
        {
            var primaryMethod = methodGroup.Overloads[0];

            var luaMethod = new LuaMethod
            {
                ClassName = className,
                Name = methodGroup.Name,
                IsMethodCallWithImplicitSelf = methodGroup.IsMethodCallWithImplicitSelf,
                IsAsync = methodGroup.IsAsync,
                AccessModifier = methodGroup.AccessModifier,
                Parameters = SignatureBuilder.GenerateParameters(primaryMethod, _typeMapper),
                ReturnTypes = SignatureBuilder.GenerateReturnTypes(primaryMethod, _typeMapper)
            };

            luaMethod.Overloads.AddRange(methodGroup.Overloads.Skip(1).Select(overloadMethod =>
            {
                return new LuaOverloadFunction
                {
                    IsMethodCallWithImplicitSelf = !overloadMethod.IsStatic,
                    Parameters = SignatureBuilder.GenerateParameters(overloadMethod, _typeMapper, considerOpPrec: true),
                    ReturnTypes = SignatureBuilder.GenerateReturnTypes(overloadMethod, _typeMapper)
                };
            }));

            luaClass.Methods.Add(luaMethod);
        }
    }

    private void GenerateGenericMethods(Type clrType, LuaClass luaClass, bool findAllMembers = false)
    {
        var className = _typeMapper.GetQualifiedTypeName(clrType);

        var genericMethods = (findAllMembers ? TypeHelper.GetInheritanceHierarchy(clrType) : [clrType])
            .SelectMany(type => type.GetMethods(AllBindingFlags))
            .Where(method => TypeHelper.IsSupportedGenericMethod(method) && !TypeHelper.IsCompilerGenerated(method));

        foreach (var method in genericMethods)
        {
            var luaMethod = new LuaGenericMethod
            {
                ClassName = className,
                Name = TypeHelper.GetSimpleMemberName(method),
                IsMethodCallWithImplicitSelf = !method.IsStatic,
                IsAsync = TypeHelper.IsAsyncMethod(method),
                AccessModifier = method.AccessModifierMappingToLua(),
                GenericParameters = SignatureBuilder.GenerateGenericParameters(method, _typeMapper, checkGeneric: false),
                Parameters = SignatureBuilder.GenerateParameters(method, _typeMapper, prependGenericArgs: true),
                ReturnTypes = SignatureBuilder.GenerateReturnTypes(method, _typeMapper)
            };

            luaClass.Methods.Add(luaMethod);
        }
    }

    private void GenerateConstructors(Type clrType, LuaClass luaClass)
    {
        string className = _typeMapper.GetQualifiedTypeName(clrType);
        var constructors = clrType.GetConstructors(AllBindingFlags).ToList();

        if (constructors.Count == 0)
        {
            return;
        }

        var primaryConstructor = constructors[0];
        var luaConstructor = new LuaConstructor
        {
            ClassName = className,
            AccessModifier = primaryConstructor.AccessModifierMappingToLua(),
            Parameters = SignatureBuilder.GenerateParameters(primaryConstructor, _typeMapper)
        };

        luaConstructor.Overloads.AddRange(constructors.Skip(1).Select(overloadConstructor => new LuaOverloadFunction
        {
            IsMethodCallWithImplicitSelf = false,
            Parameters = SignatureBuilder.GenerateParameters(overloadConstructor, _typeMapper, considerOpPrec: true),
            ReturnTypes = [new LuaReturnType(className)]
        }));

        luaClass.Constructors.Add(luaConstructor);
    }
}
