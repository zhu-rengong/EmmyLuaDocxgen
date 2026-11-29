using System.Collections.Frozen;
using System.Globalization;
using EmmyLuaDocxgen.Lua.Doc;

namespace EmmyLuaDocxgen.Lua.Validation;

public sealed class LuaDocValidationException(string message) : Exception(message);

internal static class LuaDocValidator
{
    private const string ConstructorName = "__new";

    private static readonly FrozenSet<string> OperatorNames =
        new[] { "add", "sub", "mul", "div", "unm" }.ToFrozenSet(StringComparer.Ordinal);

    private static readonly FrozenSet<char> InvalidNameCharacters =
        new[] { ':', ',', '(', ')', '[', ']', '{', '}', '|', '?', '#', '*', '&' }.ToFrozenSet();

    public static void Validate(LuaFile file)
    {
        string namespaceContext = $"namespace '{FormatName(file.Namespace.Name)}'";

        foreach (var luaType in file.Namespace.LuaTypes)
        {
            if (string.IsNullOrWhiteSpace(luaType.Name))
            {
                throw new LuaDocValidationException($"{namespaceContext}: type name must not be empty.");
            }

            string context = $"{namespaceContext}, type '{luaType.Name}'";

            switch (luaType)
            {
                case LuaClass luaClass:
                    ValidateClass(luaClass, context);
                    break;
                case LuaEnum luaEnum:
                    ValidateEnum(luaEnum, context);
                    break;
                case LuaDelegateAlias delegateAlias:
                    ValidateDelegateAlias(delegateAlias, context);
                    break;
                default:
                    throw new LuaDocValidationException($"{context}: unsupported type declaration.");
            }
        }
    }

    public static void Validate(LuaGlobal global)
    {
        foreach (var externalType in global.ExternalTypes)
        {
            string context = $"external type '{externalType.Name}'";

            ValidateName(externalType.Name, context);
            ValidateGenericParameters(externalType.GenericParameters, context);
        }

        foreach (var namespaceName in global.Namespaces)
        {
            if (string.IsNullOrEmpty(namespaceName))
            {
                continue;
            }

            foreach (string part in namespaceName.Split('.'))
            {
                ValidateName(part, $"namespace '{namespaceName}'");
            }
        }
    }

    private static string FormatName(string name) => string.IsNullOrEmpty(name) ? "-" : name;

    private static void ValidateClass(LuaClass luaClass, string context)
    {
        ValidateName(luaClass.Name, context);
        ValidateGenericParameters(luaClass.GenericParameters, context);

        var classTags = luaClass.CreateDocBlock().Lines.OfType<LuaClassTag>().ToList();

        if (classTags.Count != 1
            || classTags[0].Name != luaClass.Name
            || !classTags[0].GenericParameters.SequenceEqual(luaClass.GenericParameters, StringComparer.Ordinal))
        {
            throw new LuaDocValidationException($"{context}: class tag must describe the class and its generic parameters.");
        }

        foreach (var baseType in luaClass.BaseTypes)
        {
            ValidateType(baseType, $"{context}, base type");
        }

        HashSet<string> fieldNames = new(StringComparer.Ordinal);

        foreach (var fieldTag in luaClass.Fields)
        {
            string fieldContext = $"{context}, field '{fieldTag.Name}'";

            ValidateName(fieldTag.Name, fieldContext);
            ValidateType(fieldTag.Type, fieldContext);

            if (!fieldNames.Add(fieldTag.Name))
            {
                throw new LuaDocValidationException($"{fieldContext}: duplicate member name.");
            }
        }

        foreach (var indexFieldTag in luaClass.Indexers)
        {
            ValidateType(indexFieldTag.KeyType, $"{context}, indexer key");
            ValidateType(indexFieldTag.ValueType, $"{context}, indexer value");
        }

        foreach (var operatorTag in luaClass.Operators)
        {
            string operatorContext = $"{context}, operator '{operatorTag.Operator}'";

            if (!OperatorNames.Contains(operatorTag.Operator))
            {
                throw new LuaDocValidationException($"{operatorContext}: unsupported operator.");
            }

            if (operatorTag.InputType is not null)
            {
                ValidateType(operatorTag.InputType, operatorContext);
            }

            ValidateType(operatorTag.ResultType, operatorContext);
        }

        HashSet<string> methodNames = new(StringComparer.Ordinal);

        foreach (var method in luaClass.Methods)
        {
            string methodContext = $"{context}, method '{method.Name}'";

            ValidateName(method.Name, methodContext);
            ValidateCallable(method, methodContext);
            methodNames.Add(method.Name);
        }

        foreach (string methodName in methodNames)
        {
            if (fieldNames.Contains(methodName))
            {
                throw new LuaDocValidationException($"{context}: field and method '{methodName}' share the same name.");
            }
        }

        foreach (var constructor in luaClass.Constructors)
        {
            if (constructor.Name != ConstructorName)
            {
                throw new LuaDocValidationException($"{context}: constructor must be declared as '{ConstructorName}'.");
            }

            ValidateCallable(constructor, $"{context}, constructor");
        }
    }

    private static void ValidateEnum(LuaEnum luaEnum, string context)
    {
        ValidateName(luaEnum.Name, context);

        HashSet<string> memberNames = new(StringComparer.Ordinal);

        foreach (var member in luaEnum.Members)
        {
            string memberContext = $"{context}, member '{member.Name}'";

            ValidateName(member.Name, memberContext);

            if (!memberNames.Add(member.Name))
            {
                throw new LuaDocValidationException($"{memberContext}: duplicate member name.");
            }

            if (!long.TryParse(member.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
            {
                throw new LuaDocValidationException($"{memberContext}: value '{member.Value}' is not an integer.");
            }
        }
    }

    private static void ValidateDelegateAlias(LuaDelegateAlias delegateAlias, string context)
    {
        ValidateName(delegateAlias.Name, context);
        ValidateGenericParameters(delegateAlias.GenericParameters, context);

        var aliasTags = delegateAlias.CreateDocBlock().Lines.OfType<LuaAliasTag>().ToList();

        if (aliasTags.Count != 1
            || aliasTags[0].Name != delegateAlias.Name
            || !aliasTags[0].GenericParameters.SequenceEqual(delegateAlias.GenericParameters, StringComparer.Ordinal))
        {
            throw new LuaDocValidationException($"{context}: alias tag must describe the alias and its generic parameters.");
        }

        ValidateType(delegateAlias.Signature, context);
    }

    private static void ValidateCallable(LuaCallable callable, string context)
    {
        HashSet<string> genericNames = new(StringComparer.Ordinal);

        foreach (var genericParameter in callable.GenericParameters)
        {
            string genericContext = $"{context}, generic parameter '{genericParameter.Name}'";

            ValidateName(genericParameter.Name, genericContext);

            if (!genericNames.Add(genericParameter.Name))
            {
                throw new LuaDocValidationException($"{genericContext}: duplicate generic parameter name.");
            }

            if (genericParameter.Constraint is not null)
            {
                ValidateType(genericParameter.Constraint, genericContext);
            }
        }

        ValidateSignature(callable.Parameters, callable.ReturnTypes, context);

        foreach (var overload in callable.Overloads)
        {
            ValidateSignature(overload.Parameters, overload.ReturnTypes, $"{context}, overload");
        }
    }

    private static void ValidateFunction(LuaFunctionType function, string context) =>
        ValidateSignature(function.Parameters, function.ReturnTypes, context);

    private static void ValidateSignature(
        IReadOnlyList<LuaParameter> parameters,
        IReadOnlyList<LuaReturnType> returnTypes,
        string context)
    {
        foreach (var parameter in parameters)
        {
            string parameterContext = $"{context}, parameter '{parameter.Name}'";

            ValidateName(parameter.Name, parameterContext);
            ValidateType(parameter.Type, parameterContext);
        }

        foreach (var returnType in returnTypes)
        {
            ValidateType(returnType.Type, $"{context}, return type");
        }
    }

    private static void ValidateType(LuaTypeExpr type, string context)
    {
        switch (type)
        {
            case LuaNameType nameType:
                ValidateName(nameType.Name, context);
                break;
            case LuaUnionType unionType:
                if (unionType.Members.Count < 2)
                {
                    throw new LuaDocValidationException($"{context}: union type requires at least two members.");
                }

                foreach (var member in unionType.Members)
                {
                    ValidateType(member, context);
                }

                break;
            case LuaArrayType arrayType:
                ValidateType(arrayType.ElementType, context);
                break;
            case LuaTableType tableType:
                ValidateType(tableType.KeyType, $"{context}, table key");
                ValidateType(tableType.ValueType, $"{context}, table value");
                break;
            case LuaGenericType genericType:
                ValidateName(genericType.Name, context);

                if (genericType.Arguments.Count == 0)
                {
                    throw new LuaDocValidationException($"{context}: generic type requires at least one type argument.");
                }

                foreach (var argument in genericType.Arguments)
                {
                    ValidateType(argument, $"{context}, generic type argument");
                }

                break;
            case LuaFunctionType functionType:
                ValidateFunction(functionType, context);
                break;
            default:
                throw new LuaDocValidationException($"{context}: unsupported type expression.");
        }
    }

    private static void ValidateGenericParameters(IReadOnlyList<string> genericParameters, string context)
    {
        HashSet<string> names = new(StringComparer.Ordinal);

        foreach (string name in genericParameters)
        {
            string parameterContext = $"{context}, generic parameter '{name}'";

            ValidateName(name, parameterContext);

            if (!names.Add(name))
            {
                throw new LuaDocValidationException($"{parameterContext}: duplicate generic parameter name.");
            }
        }
    }

    private static void ValidateName(string name, string context)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new LuaDocValidationException($"{context}: name must not be empty.");
        }

        if (IsQuotedName(name))
        {
            string innerName = name[2..^2];

            if (innerName.Length == 0 || innerName.Any(character => character is '"' or '\n' or '\r'))
            {
                throw new LuaDocValidationException($"{context}: quoted name '{name}' is invalid.");
            }

            return;
        }

        if (name.Any(char.IsWhiteSpace) || name.Any(InvalidNameCharacters.Contains))
        {
            throw new LuaDocValidationException($"{context}: name '{name}' contains unsupported characters.");
        }
    }

    private static bool IsQuotedName(string name) =>
        name.Length > 4
        && name.StartsWith("[\"", StringComparison.Ordinal)
        && name.EndsWith("\"]", StringComparison.Ordinal);
}