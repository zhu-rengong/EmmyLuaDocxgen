using System.Text;
using EmmyLuaDocxgen.Model;

namespace EmmyLuaDocxgen.Emit;

internal static class SourceEmitter
{
    private const string Indent = "    ";

    public static string EmitFile(LuaFileModel file)
    {
        StringBuilder builder = new();

        builder.Append("---@meta\n");
        builder.Append("--- Auto-generated from ").Append(file.AssemblyName).Append('\n');
        builder.Append("--- Namespace: ")
            .Append(file.Namespace.Length == 0 ? "-" : file.Namespace)
            .Append('\n');

        foreach (TypeModel type in file.Types)
        {
            builder.Append('\n');
            EmitType(builder, type);
        }

        return builder.ToString();
    }

    public static string EmitGlobal(LuaGlobalModel global)
    {
        StringBuilder builder = new();

        builder.Append("---@meta\n\n");
        EmitNamespaceTree(builder, global.Namespaces);

        foreach (TypeModel external in global.ExternalTypes)
        {
            builder.Append('\n');
            EmitPlaceholder(builder, external);
        }

        return builder.ToString();
    }

    private static void EmitNamespaceTree(StringBuilder builder, IReadOnlyList<string> namespaces)
    {
        NamespaceNode root = new(TypeIdentity.ValueRoot);

        foreach (string namespaceName in namespaces)
        {
            NamespaceNode node = root;

            foreach (string part in namespaceName.Split('.'))
            {
                node = node.GetOrCreateChild(part);
            }
        }

        EmitNamespaceNode(builder, root, 0, isLast: true);
    }

    private static void EmitNamespaceNode(StringBuilder builder, NamespaceNode node, int depth, bool isLast)
    {
        WriteIndent(builder, depth);

        if (node.Children.Count == 0)
        {
            builder.Append(node.Name).Append(" = {}").Append(isLast ? string.Empty : ",").Append('\n');

            return;
        }

        builder.Append(node.Name).Append(" = {\n");

        for (int index = 0; index < node.Children.Count; index++)
        {
            EmitNamespaceNode(builder, node.Children[index], depth + 1, index == node.Children.Count - 1);
        }

        WriteIndent(builder, depth);
        builder.Append('}').Append(isLast ? string.Empty : ",").Append('\n');
    }

    private static void EmitPlaceholder(StringBuilder builder, TypeModel type)
    {
        builder.Append("---@class ").Append(type.Name);
        WriteGenericParameters(builder, type.GenericParameters);
        builder.Append('\n');
    }

    private static void EmitType(StringBuilder builder, TypeModel type)
    {
        switch (type.Kind)
        {
            case TypeModelKind.Enum:
                EmitEnum(builder, type);
                break;
            case TypeModelKind.DelegateAlias:
                EmitDelegateAlias(builder, type);
                break;
            default:
                EmitClass(builder, type);
                break;
        }
    }

    private static void EmitEnum(StringBuilder builder, TypeModel type)
    {
        WriteDeprecated(builder, type.IsDeprecated);
        builder.Append("---@enum ").Append(type.Name).Append('\n');
        builder.Append(TypeIdentity.GetValuePath(type.Name));

        if (type.EnumMembers.Count == 0)
        {
            builder.Append(" = {}\n");

            return;
        }

        builder.Append(" = {\n");

        foreach (EnumMemberModel member in type.EnumMembers)
        {
            builder.Append(Indent).Append(member.Name).Append(" = ").Append(member.Value).Append(",\n");
        }

        builder.Append("}\n");
    }

    private static void EmitDelegateAlias(StringBuilder builder, TypeModel type)
    {
        WriteDeprecated(builder, type.IsDeprecated);
        builder.Append("---@alias ").Append(type.Name);
        WriteGenericParameters(builder, type.GenericParameters);
        builder.Append(' ').Append(TypeRefEmitter.Print(type.AliasType!)).Append('\n');
    }

    private static void EmitClass(StringBuilder builder, TypeModel type)
    {
        WriteDeprecated(builder, type.IsDeprecated);
        builder.Append("---@class ").Append(type.Name);
        WriteGenericParameters(builder, type.GenericParameters);

        if (type.BaseTypes.Count > 0)
        {
            builder.Append(": ").Append(string.Join(", ", type.BaseTypes.Select(baseType => TypeRefEmitter.Print(baseType))));
        }

        builder.Append('\n');

        foreach (FieldModel field in type.Members.OfType<FieldModel>())
        {
            builder.Append("---@field ");
            WriteVisibility(builder, field.Access);
            builder.Append(field.Name).Append(' ').Append(TypeRefEmitter.Print(field.Type)).Append('\n');
        }

        foreach (IndexerModel indexer in type.Members.OfType<IndexerModel>())
        {
            builder.Append("---@field [")
                .Append(TypeRefEmitter.Print(indexer.KeyType))
                .Append("] ")
                .Append(TypeRefEmitter.Print(indexer.ValueType))
                .Append('\n');
        }

        foreach (OperatorModel operatorModel in type.Members.OfType<OperatorModel>())
        {
            builder.Append("---@operator ").Append(operatorModel.Operator);

            if (operatorModel.InputType is not null)
            {
                builder.Append('(').Append(TypeRefEmitter.Print(operatorModel.InputType)).Append(')');
            }

            builder.Append(": ").Append(TypeRefEmitter.Print(operatorModel.ResultType)).Append('\n');
        }

        foreach (MethodModel constructor in type.Members.OfType<MethodModel>().Where(IsConstructor))
        {
            builder.Append("---@overload ").Append(TypeRefEmitter.PrintFunction(new FunctionTypeRef(
                constructor.Parameters,
                [.. constructor.Returns.Select(returnModel => returnModel.Type)]))).Append('\n');

            foreach (FunctionTypeRef overload in constructor.Overloads)
            {
                builder.Append("---@overload ").Append(TypeRefEmitter.PrintFunction(overload)).Append('\n');
            }
        }

        builder.Append(TypeIdentity.GetValuePath(type.Name)).Append(" = {}\n");

        foreach (MethodModel method in type.Members.OfType<MethodModel>().Where(method => !IsConstructor(method)))
        {
            builder.Append('\n');
            EmitFunction(builder, type.Name, method);
        }

        foreach (MethodModel constructor in type.Members.OfType<MethodModel>().Where(IsConstructor))
        {
            builder.Append('\n');
            EmitFunction(builder, type.Name, constructor);
        }
    }

    private static void EmitFunction(StringBuilder builder, string typeName, MethodModel method)
    {
        WriteVisibilityTag(builder, method.Access);
        WriteDeprecated(builder, method.IsDeprecated);

        if (method.IsNodiscard)
        {
            builder.Append("---@nodiscard\n");
        }

        if (method.IsAsync)
        {
            builder.Append("---@async\n");
        }

        foreach (GenericParameterModel generic in method.GenericParameters)
        {
            builder.Append("---@generic ").Append(generic.Name);

            if (generic.Constraint is not null)
            {
                builder.Append(" : ").Append(TypeRefEmitter.Print(generic.Constraint));
            }

            builder.Append('\n');
        }

        foreach (FunctionTypeRef overload in method.Overloads)
        {
            builder.Append("---@overload ").Append(TypeRefEmitter.PrintFunction(overload)).Append('\n');
        }

        foreach (ParameterModel parameter in method.Parameters)
        {
            if (parameter.IsVariadic)
            {
                builder.Append("---@param ... ").Append(TypeRefEmitter.Print(parameter.Type)).Append('\n');

                continue;
            }

            builder.Append("---@param ").Append(parameter.Name).Append(parameter.IsOptional ? "? " : " ")
                .Append(TypeRefEmitter.Print(parameter.Type)).Append('\n');
        }

        foreach (ReturnModel returnModel in method.Returns)
        {
            builder.Append("---@return ").Append(TypeRefEmitter.Print(returnModel.Type));

            if (returnModel.Name is not null)
            {
                builder.Append(" # ").Append(returnModel.Name);
            }

            builder.Append('\n');
        }

        builder.Append("function ").Append(TypeIdentity.GetValuePath(typeName)).Append('.')
            .Append(method.Name)
            .Append('(').Append(TypeRefEmitter.PrintArgumentList(method.Parameters)).Append(") end\n");
    }

    private static void WriteGenericParameters(StringBuilder builder, IReadOnlyList<GenericParameterModel> parameters)
    {
        if (parameters.Count == 0)
        {
            return;
        }

        builder.Append('<').Append(string.Join(", ", parameters.Select(parameter => parameter.Name))).Append('>');
    }

    private static bool IsConstructor(MethodModel method) => method.Name == MemberCollectorNames.Constructor;

    private static bool IsVoidMethod(MethodModel method) => method.Returns.Count == 0;

    private static void WriteVisibility(StringBuilder builder, MemberAccess access)
    {
        if (access is MemberAccess.Private or MemberAccess.Protected or MemberAccess.Package)
        {
            builder.Append(AccessName(access)).Append(' ');
        }
    }

    private static void WriteVisibilityTag(StringBuilder builder, MemberAccess access)
    {
        if (access is MemberAccess.Private or MemberAccess.Protected or MemberAccess.Package)
        {
            builder.Append("---@").Append(AccessName(access)).Append('\n');
        }
    }

    private static string AccessName(MemberAccess access) => access switch
    {
        MemberAccess.Private => "private",
        MemberAccess.Protected => "protected",
        MemberAccess.Package => "package",
        _ => "public"
    };

    private static void WriteDeprecated(StringBuilder builder, bool isDeprecated)
    {
        if (isDeprecated)
        {
            builder.Append("---@deprecated\n");
        }
    }

    private static void WriteIndent(StringBuilder builder, int depth)
    {
        for (int index = 0; index < depth; index++)
        {
            builder.Append(Indent);
        }
    }

    private sealed class NamespaceNode(string name)
    {
        private readonly SortedDictionary<string, NamespaceNode> _children = new(StringComparer.Ordinal);

        public string Name { get; } = name;

        public IReadOnlyList<NamespaceNode> Children => [.. _children.Values];

        public NamespaceNode GetOrCreateChild(string childName)
        {
            if (!_children.TryGetValue(childName, out NamespaceNode? child))
            {
                child = new NamespaceNode(childName);
                _children[childName] = child;
            }

            return child;
        }
    }
}

internal static class MemberCollectorNames
{
    public const string Constructor = "__new";
}
