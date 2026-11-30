using System.Collections.Frozen;
using EmmyLuaDocxgen.Lua.Doc;

namespace EmmyLuaDocxgen.Lua.Validation;

internal sealed class LuaDocValidationException(string message) : Exception(message);

internal static class LuaDocValidator
{
    private static readonly FrozenSet<char> InvalidNameCharacters =
        new[] { ':', ',', '(', ')', '[', ']', '{', '}', '|', '?', '#', '*', '&' }.ToFrozenSet();

    public static void Validate(LuaFile file)
    {
        string namespaceContext = $"namespace '{FormatName(file.Namespace.Name)}'";

        foreach (LuaType luaType in file.Namespace.LuaTypes)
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
        foreach (LuaClassStub externalType in global.ExternalTypes)
        {
            string context = $"external type '{externalType.Name}'";

            ValidateName(externalType.Name, context);
            ValidateGenericParameters(externalType.GenericParameters, context);
        }

        foreach (string namespaceName in global.Namespaces)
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

        foreach (LuaTypeExpr baseType in luaClass.BaseTypes)
        {
            ValidateType(baseType, $"{context}, base type");
        }

        HashSet<string> fieldNames = new(StringComparer.Ordinal);

        foreach (LuaFieldTag fieldTag in luaClass.Fields)
        {
            string fieldContext = $"{context}, field '{fieldTag.Name}'";

            ValidateName(fieldTag.Name, fieldContext);
            ValidateType(fieldTag.Type, fieldContext);

            if (!fieldNames.Add(fieldTag.Name))
            {
                throw new LuaDocValidationException($"{fieldContext}: duplicate member name.");
            }
        }

        foreach (LuaIndexFieldTag indexFieldTag in luaClass.Indexers)
        {
            ValidateType(indexFieldTag.KeyType, $"{context}, indexer key");
            ValidateType(indexFieldTag.ValueType, $"{context}, indexer value");
        }

        foreach (LuaOperatorTag operatorTag in luaClass.Operators)
        {
            string operatorContext = $"{context}, operator '{operatorTag.Operator}'";

            if (operatorTag.InputType is not null)
            {
                ValidateType(operatorTag.InputType, operatorContext);
            }

            ValidateType(operatorTag.ResultType, operatorContext);
        }

        HashSet<string> methodNames = new(StringComparer.Ordinal);

        foreach (LuaMethod method in luaClass.Methods)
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

        foreach (LuaConstructor constructor in luaClass.Constructors)
        {
            ValidateCallable(constructor, $"{context}, constructor");
        }
    }

    private static void ValidateEnum(LuaEnum luaEnum, string context)
    {
        ValidateName(luaEnum.Name, context);

        HashSet<string> memberNames = new(StringComparer.Ordinal);

        foreach (LuaEnumMember member in luaEnum.Members)
        {
            string memberContext = $"{context}, member '{member.Name}'";

            ValidateName(member.Name, memberContext);

            if (!memberNames.Add(member.Name))
            {
                throw new LuaDocValidationException($"{memberContext}: duplicate member name.");
            }
        }
    }

    private static void ValidateDelegateAlias(LuaDelegateAlias delegateAlias, string context)
    {
        ValidateName(delegateAlias.Name, context);
        ValidateGenericParameters(delegateAlias.GenericParameters, context);
        ValidateType(delegateAlias.Signature, context);
    }

    private static void ValidateCallable(LuaCallable callable, string context)
    {
        HashSet<string> genericNames = new(StringComparer.Ordinal);

        foreach (LuaGenericParameter genericParameter in callable.GenericParameters)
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

        foreach (LuaFunctionType overload in callable.Overloads)
        {
            ValidateSignature(overload.Parameters, overload.ReturnTypes, $"{context}, overload");
        }
    }

    private static void ValidateSignature(
        IReadOnlyList<LuaParameter> parameters,
        IReadOnlyList<LuaReturnType> returnTypes,
        string context)
    {
        foreach (LuaParameter parameter in parameters)
        {
            string parameterContext = $"{context}, parameter '{parameter.Name}'";

            ValidateName(parameter.Name, parameterContext);
            ValidateType(parameter.Type, parameterContext);
        }

        foreach (LuaReturnType returnType in returnTypes)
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
                foreach (LuaTypeExpr member in unionType.Members)
                {
                    ValidateType(member, context);
                }

                break;
            case LuaArrayType arrayType:
                ValidateType(arrayType.ElementType, context);
                break;
            case LuaGenericType genericType:
                ValidateName(genericType.Name, context);

                foreach (LuaTypeExpr argument in genericType.Arguments)
                {
                    ValidateType(argument, $"{context}, generic type argument");
                }

                break;
            case LuaFunctionType functionType:
                ValidateSignature(functionType.Parameters, functionType.ReturnTypes, context);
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
