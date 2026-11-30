using System.Reflection;
using EmmyLuaDocxgen.Documentation;
using Microsoft.Extensions.Logging.Abstractions;

namespace EmmyLuaDocxgen.Tests;

public sealed class XmlDocTests
{
    [Fact]
    public void TypeIdMatchesClrFullName()
    {
        Type nested = typeof(Outer).GetNestedType("Inner")!;

        Assert.Equal($"T:{nested.FullName}", DocumentationId.ForType(nested));
    }

    [Fact]
    public void GenericMethodIdUsesBacktickCount()
    {
        MethodInfo method = typeof(Outer).GetMethod(nameof(Outer.Generic))!.MakeGenericMethod(typeof(int));

        Assert.Contains("``1", DocumentationId.ForMethod(method), StringComparison.Ordinal);
    }

    [Fact]
    public void ByRefParameterIdUsesAtSuffix()
    {
        MethodInfo method = typeof(Outer).GetMethod(nameof(Outer.ByRef))!;

        Assert.EndsWith("(System.Int32@)", DocumentationId.ForMethod(method), StringComparison.Ordinal);
    }

    [Fact]
    public void ArrayParameterIdUsesBrackets()
    {
        MethodInfo method = typeof(Outer).GetMethod(nameof(Outer.Array))!;

        Assert.EndsWith("(System.Int32[])", DocumentationId.ForMethod(method), StringComparison.Ordinal);
    }

    [Fact]
    public void GenericParameterIdUsesCurlyBraces()
    {
        MethodInfo method = typeof(Outer).GetMethod(nameof(Outer.List))!;

        Assert.Contains("{System.Int32}", DocumentationId.ForMethod(method), StringComparison.Ordinal);
    }

    [Fact]
    public void MissingXmlFileYieldsEmptyIndex()
    {
        string path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.dll");
        File.WriteAllText(path, string.Empty);

        try
        {
            XmlDocumentation documentation = XmlDocumentation.Load(path, NullLogger.Instance);

            Assert.Null(documentation.GetTypeSummary(typeof(Outer)));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void SummaryIsReadAndNormalized()
    {
        string directory = Path.Combine(Path.GetTempPath(), $"EmmyLuaDocxgen.Xml.{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        string assemblyPath = Path.Combine(directory, "Fixture.dll");
        File.WriteAllText(assemblyPath, string.Empty);

        try
        {
            File.WriteAllText(
                Path.ChangeExtension(assemblyPath, ".xml"),
                $"""
                 <?xml version="1.0"?>
                 <doc>
                   <members>
                     <member name="T:{typeof(Outer).FullName}">
                       <summary>
                       Outer type
                       description.
                       </summary>
                     </member>
                     <member name="M:{typeof(Outer).FullName}.ByRef(System.Int32@)">
                       <summary>Mutates <paramref name="value"/>.</summary>
                       <param name="value">The value.</param>
                       <returns>Nothing.</returns>
                     </member>
                   </members>
                 </doc>
                 """);

            XmlDocumentation documentation = XmlDocumentation.Load(assemblyPath, NullLogger.Instance);

            Assert.Equal("Outer type description.", documentation.GetTypeSummary(typeof(Outer)));
            Assert.Equal("Mutates value.", documentation.GetMemberSummary(typeof(Outer).GetMethod(nameof(Outer.ByRef))!));
            Assert.Equal("The value.", documentation.GetParameterSummary(typeof(Outer).GetMethod(nameof(Outer.ByRef))!, "value"));
            Assert.Equal("Nothing.", documentation.GetReturnsSummary(typeof(Outer).GetMethod(nameof(Outer.ByRef))!));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    public sealed class Outer
    {
        public T Generic<T>(T value) => value;

        public void ByRef(ref int value)
        {
            value++;
        }

        public void Array(int[] values)
        {
        }

        public void List(List<int> values)
        {
        }

        public sealed class Inner
        {
            public int Value { get; set; }
        }
    }
}
