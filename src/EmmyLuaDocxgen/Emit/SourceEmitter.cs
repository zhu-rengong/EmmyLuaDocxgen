using System.Text;
using EmmyLuaDocxgen.Model;

namespace EmmyLuaDocxgen.Emit;

internal static class SourceEmitter
{
    private const string Indent = "    ";

    public const string RootName = "CS";

    public const string EventFacadeName = "CS.EventFacade";

    public static string EmitFile(LuaFileModel file)
    {
        StringBuilder builder = new();

        builder.Append("---@meta\n\n");

        foreach (string assembly in file.Provenance)
        {
            builder.Append("--- Auto-generated from ").Append(assembly).Append('\n');
        }

        builder.Append("--- Namespace: ").Append(file.Namespace.Length == 0 ? "<global>" : file.Namespace).Append('\n');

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

        builder.Append("\n---@class ").Append(EventFacadeName).Append("<THandler>\n");
        builder.Append("---@field add fun(self: ").Append(EventFacadeName)
            .Append("<THandler>, handler: THandler)\n");
        builder.Append("---@field remove fun(self: ").Append(EventFacadeName)
            .Append("<THandler>, handler: THandler)\n");
        builder.Append(EventFacadeName).Append(" = {}\n");

        foreach (TypeModel external in global.ExternalTypes)
        {
            builder.Append('\n');
            EmitType(builder, external);
        }

        return builder.ToString();
    }

    private static void EmitNamespaceTree(StringBuilder builder, IReadOnlyList<string> namespaces)
    {
        NamespaceNode root = new(RootName);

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
        WriteDocumentation(builder, type.Documentation);
        WriteDeprecated(builder, type.IsDeprecated);
        builder.Append("---@enum ").Append(type.Name).Append('\n');

        if (type.EnumMembers.Count == 0)
        {
            builder.Append(type.Name).Append(" = {}\n");

            return;
        }

        builder.Append(type.Name).Append(" = {\n");

        foreach (EnumMemberModel member in type.EnumMembers)
        {
            builder.Append(Indent).Append(member.Name).Append(" = ").Append(member.Value).Append(",\n");
        }

        builder.Append("}\n");
    }

    private static void EmitDelegateAlias(StringBuilder builder, TypeModel type)
    {
        WriteDocumentation(builder, type.Documentation);
        WriteDeprecated(builder, type.IsDeprecated);
        builder.Append("---@alias ").Append(type.Name);

        if (type.GenericParameters.Count > 0)
        {
            builder.Append('<').Append(string.Join(", ", type.GenericParameters)).Append('>');
        }

        builder.Append(' ').Append(TypeRefEmitter.Print(type.AliasType!)).Append('\n');
    }

    private static void EmitClass(StringBuilder builder, TypeModel type)
    {
        WriteDocumentation(builder, type.Documentation);
        WriteDeprecated(builder, type.IsDeprecated);
        builder.Append("---@class ").Append(type.Name);

        List<string> generics = [.. type.GenericParameters];

        if (generics.Count > 0)
        {
            builder.Append('<').Append(string.Join(", ", generics)).Append('>');
        }

        if (type.BaseType is not null)
        {
            builder.Append(": ").Append(TypeRefEmitter.Print(type.BaseType));
        }

        builder.Append('\n');

        foreach (FieldModel field in type.Members.OfType<FieldModel>())
        {
            WriteDocumentation(builder, field.Documentation);
            builder.Append("---@field ");
            WriteVisibility(builder, field.Access);
            builder.Append(EscapeMemberName(field.Name)).Append(' ')
                .Append(TypeRefEmitter.Print(field.Type)).Append('\n');
        }

        foreach (IndexerModel indexer in type.Members.OfType<IndexerModel>())
        {
            builder.Append("---@field [")
                .Append(TypeRefEmitter.Print(indexer.KeyType))
                .Append("] ")
                .Append(TypeRefEmitter.Print(indexer.ValueType))
                .Append('\n');
        }

        foreach (EventModel eventModel in type.Members.OfType<EventModel>())
        {
            WriteDocumentation(builder, eventModel.Documentation);
            builder.Append("---@field ");
            WriteVisibility(builder, eventModel.Access);
            builder.Append(EscapeMemberName(eventModel.Name)).Append(' ')
                .Append(EventFacadeName).Append('<')
                .Append(TypeRefEmitter.Print(eventModel.HandlerType))
                .Append(">\n");
        }

        foreach (OperatorModel operatorModel in type.Members.OfType<OperatorModel>())
        {
            WriteOperator(builder, operatorModel);
        }

        foreach (MethodModel constructor in type.Members.OfType<MethodModel>().Where(IsConstructor))
        {
            builder.Append("---@overload ")
                .Append(TypeRefEmitter.PrintSignature(constructor.Parameters, constructor.Returns))
                .Append('\n');

            foreach (FunctionTypeRef overload in constructor.Overloads)
            {
                builder.Append("---@overload ").Append(TypeRefEmitter.PrintFunction(overload)).Append('\n');
            }
        }

        builder.Append(type.Name).Append(" = {}\n");

        foreach (MethodModel method in type.Members.OfType<MethodModel>().Where(IsFunction))
        {
            builder.Append('\n');
            EmitFunction(builder, type.Name, method);
        }
    }

    private static void EmitFunction(StringBuilder builder, string className, MethodModel method)
    {
        WriteDocumentation(builder, method.Documentation);

        if (method.UnavailableReason is not null)
        {
            builder.Append("--- ").Append(method.UnavailableReason).Append('\n');
        }

        WriteVisibilityTag(builder, method.Access);
        WriteDeprecated(builder, method.IsDeprecated);

        if (method.IsAsync)
        {
            builder.Append("---@async\n");
        }

        foreach (string generic in method.GenericParameters)
        {
            builder.Append("---@generic ").Append(generic).Append('\n');
        }

        WriteParameters(builder, method.Parameters);
        WriteReturns(builder, method.Returns);

        foreach (FunctionTypeRef overload in method.Overloads)
        {
            builder.Append("---@overload ").Append(TypeRefEmitter.PrintFunction(overload)).Append('\n');
        }

        if (LuaKeywords.IsStatementKeyword(method.Name) || NeedsQuoting(method.Name))
        {
            builder.Append(className).Append('[').Append(Quote(method.Name)).Append("] = function(")
                .Append(TypeRefEmitter.PrintArgumentList(method.Parameters)).Append(") end\n");

            return;
        }

        builder.Append("function ").Append(className).Append('.')
            .Append(method.Name)
            .Append('(').Append(TypeRefEmitter.PrintArgumentList(method.Parameters)).Append(") end\n");
    }

    private static void WriteParameters(StringBuilder builder, IReadOnlyList<ParameterModel> parameters)
    {
        foreach (ParameterModel parameter in parameters)
        {
            if (parameter.IsVariadic)
            {
                builder.Append("---@param ... ").Append(TypeRefEmitter.Print(parameter.Type)).Append('\n');

                continue;
            }

            builder.Append("---@param ")
                .Append(LuaKeywords.EscapeIfKeyword(parameter.Name))
                .Append(parameter.IsOptional ? "? " : " ")
                .Append(TypeRefEmitter.Print(parameter.Type))
                .Append('\n');
        }
    }

    private static void WriteReturns(StringBuilder builder, IReadOnlyList<ReturnModel> returns)
    {
        foreach (ReturnModel returnModel in returns)
        {
            builder.Append("---@return ").Append(TypeRefEmitter.Print(returnModel.Type)).Append('\n');
        }
    }

    private static void WriteOperator(StringBuilder builder, OperatorModel operatorModel)
    {
        builder.Append("---@operator ").Append(operatorModel.Operator);

        if (operatorModel.InputType is not null)
        {
            builder.Append('(').Append(TypeRefEmitter.Print(operatorModel.InputType)).Append(')');
        }

        builder.Append(": ").Append(TypeRefEmitter.Print(operatorModel.ResultType)).Append('\n');
    }

    private static bool IsConstructor(MethodModel method) =>
        method.Name == "__new" && method.IsStatic;

    private static bool IsFunction(MethodModel method) => !IsConstructor(method);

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

    private static string EscapeMemberName(string name) =>
        LuaKeywords.IsStatementKeyword(name) || NeedsQuoting(name) ? $"[\"{name}\"]" : name;

    private static string Quote(string name) => $"\"{name}\"";

    private static bool NeedsQuoting(string name) =>
        name.Contains('.', StringComparison.Ordinal)
        || name.Contains('<', StringComparison.Ordinal)
        || name.Contains('>', StringComparison.Ordinal)
        || name.Contains('[', StringComparison.Ordinal)
        || name.Contains(']', StringComparison.Ordinal);

    private static void WriteDeprecated(StringBuilder builder, bool isDeprecated)
    {
        if (isDeprecated)
        {
            builder.Append("---@deprecated\n");
        }
    }

    private static void WriteDocumentation(StringBuilder builder, string? documentation)
    {
        if (string.IsNullOrWhiteSpace(documentation))
        {
            return;
        }

        foreach (string line in documentation.Split(
                     '\n',
                     StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            builder.Append("--- ").Append(line).Append('\n');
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
