using EmmyLuaDocxgen.Lua.Doc;

namespace EmmyLuaDocxgen.Lua.Printing;

internal sealed class LuaSourcePrinter
{
    public string PrintFile(LuaFile file)
    {
        var writer = new LuaTextWriter();

        LuaDocPrinter.Print(writer, new LuaDocBlock()
            .Add(new LuaMarkerTag(LuaMarker.Meta))
            .Add(new LuaDocText($"Auto-generated from {file.AssemblyName}"))
            .Add(new LuaDocText($"Namespace: {FormatNamespaceName(file.Namespace.Name)}")));

        foreach (var luaType in file.Namespace.LuaTypes)
        {
            writer.WriteBlankLine();
            PrintType(writer, luaType);
        }

        return writer.ToSource();
    }

    public string PrintGlobal(LuaGlobal global)
    {
        var writer = new LuaTextWriter();

        LuaDocPrinter.Print(writer, new LuaDocBlock().Add(new LuaMarkerTag(LuaMarker.Meta)));
        writer.WriteBlankLine();
        PrintNamespaceTree(writer, LuaNamespaceTree.Construct(global.Namespaces), isLast: true);

        foreach (var externalType in global.ExternalTypes)
        {
            writer.WriteBlankLine();
            LuaDocPrinter.Print(writer, externalType.CreateDocBlock());
        }

        return writer.ToSource();
    }

    private static string FormatNamespaceName(string namespaceName) =>
        string.IsNullOrEmpty(namespaceName) ? "-" : namespaceName;

    private static void PrintType(LuaTextWriter writer, LuaType luaType)
    {
        switch (luaType)
        {
            case LuaClass luaClass:
                PrintClass(writer, luaClass);
                break;
            case LuaEnum luaEnum:
                PrintEnum(writer, luaEnum);
                break;
            case LuaDelegateAlias delegateAlias:
                LuaDocPrinter.Print(writer, delegateAlias.CreateDocBlock());
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(luaType), luaType, null);
        }
    }

    private static void PrintClass(LuaTextWriter writer, LuaClass luaClass)
    {
        LuaDocPrinter.Print(writer, luaClass.CreateDocBlock());
        writer.WriteLine($"CS.{luaClass.Name} = {{}}");

        foreach (var method in luaClass.Methods)
        {
            PrintCallable(writer, luaClass.Name, method);
        }

        foreach (var constructor in luaClass.Constructors)
        {
            PrintCallable(writer, luaClass.Name, constructor);
        }
    }

    private static void PrintCallable(LuaTextWriter writer, string className, LuaCallable callable)
    {
        writer.WriteBlankLine();
        LuaDocPrinter.Print(writer, callable.CreateDocBlock());
        writer.WriteLine($"function CS.{className}.{callable.Name}({LuaTypePrinter.PrintArgumentList(callable.Parameters)}) end");
    }

    private static void PrintEnum(LuaTextWriter writer, LuaEnum luaEnum)
    {
        LuaDocPrinter.Print(writer, luaEnum.CreateDocBlock());

        if (luaEnum.Members.Count == 0)
        {
            writer.WriteLine($"CS.{luaEnum.Name} = {{}}");

            return;
        }

        writer.WriteLine($"CS.{luaEnum.Name} = {{");
        writer.Indent++;

        foreach (var member in luaEnum.Members)
        {
            writer.WriteLine($"{member.Name} = {member.Value},");
        }

        writer.Indent--;
        writer.WriteLine("}");
    }

    private static void PrintNamespaceTree(LuaTextWriter writer, LuaNamespaceTree tree, bool isLast)
    {
        if (tree.Children.Count == 0)
        {
            writer.WriteLine($"{tree.Name} = {{}}{(isLast ? string.Empty : ",")}");

            return;
        }

        writer.WriteLine($"{tree.Name} = {{");
        writer.Indent++;

        var index = 0;

        foreach (var child in tree.Children.Values)
        {
            index++;
            PrintNamespaceTree(writer, child, isLast: index == tree.Children.Count);
        }

        writer.Indent--;
        writer.WriteLine($"}}{(isLast ? string.Empty : ",")}");
    }
}
