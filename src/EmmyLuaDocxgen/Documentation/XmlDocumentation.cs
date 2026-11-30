using System.Reflection;
using System.Xml.Linq;
using Microsoft.Extensions.Logging;

namespace EmmyLuaDocxgen.Documentation;

internal sealed record TypeDocumentation(
    string? Summary,
    IReadOnlyDictionary<string, string> Parameters,
    string? Returns);

internal sealed class XmlDocumentation
{
    private const string MemberPrefix = "M:";
    private const string PropertyPrefix = "P:";
    private const string FieldPrefix = "F:";

    private static readonly XmlDocumentation Empty = new(new Dictionary<string, TypeDocumentation>(StringComparer.Ordinal));

    private readonly Dictionary<string, TypeDocumentation> _entries;

    private XmlDocumentation(Dictionary<string, TypeDocumentation> entries)
    {
        _entries = entries;
    }

    public static XmlDocumentation EmptyDocumentation => Empty;

    public static XmlDocumentation Load(string assemblyPath, ILogger logger)
    {
        string xmlPath = Path.ChangeExtension(assemblyPath, ".xml");

        if (!File.Exists(xmlPath))
        {
            return Empty;
        }

        try
        {
            XDocument document = XDocument.Load(xmlPath, LoadOptions.PreserveWhitespace);
            Dictionary<string, TypeDocumentation> entries = new(StringComparer.Ordinal);
            HashSet<string> seen = new(StringComparer.Ordinal);
            int duplicates = 0;
            int invalid = 0;

            foreach (XElement member in document.Descendants("member"))
            {
                string? name = member.Attribute("name")?.Value;

                if (string.IsNullOrWhiteSpace(name))
                {
                    continue;
                }

                if (!seen.Add(name))
                {
                    duplicates++;

                    continue;
                }

                TypeDocumentation? entry = Parse(name, member, ref invalid);

                if (entry is not null)
                {
                    entries[name] = entry;
                }
            }

            if (duplicates > 0 || invalid > 0)
            {
                logger.LogDebug(
                    "XML documentation {File}: {DuplicateCount} duplicates, {InvalidCount} unusable entries",
                    xmlPath,
                    duplicates,
                    invalid);
            }

            logger.LogDebug("Loaded {Count} XML documentation entries from {File}", entries.Count, xmlPath);

            return new XmlDocumentation(entries);
        }
        catch (Exception exception)
        {
            logger.LogWarning("Failed to read XML documentation {File}: {Message}", xmlPath, exception.Message);

            return Empty;
        }
    }

    public string? GetTypeSummary(Type type) => Lookup(DocumentationId.ForType(type))?.Summary;

    public string? GetMemberSummary(MemberInfo member) =>
        _entries.TryGetValue(DocumentationId.ForMember(member), out TypeDocumentation? entry)
            ? entry.Summary
            : null;

    public string? GetParameterSummary(MemberInfo member, string parameterName)
    {
        string key = DocumentationId.ForMember(member);

        return _entries.TryGetValue(key, out TypeDocumentation? entry)
            && entry.Parameters.TryGetValue(parameterName, out string? summary)
                ? summary
                : null;
    }

    public string? GetReturnsSummary(MemberInfo member) =>
        _entries.TryGetValue(DocumentationId.ForMember(member), out TypeDocumentation? entry)
            ? entry.Returns
            : null;

    private TypeDocumentation? Lookup(string key) => _entries.GetValueOrDefault(key);

    private static TypeDocumentation? Parse(string name, XElement member, ref int invalid)
    {
        if (!name.StartsWith(MemberPrefix, StringComparison.Ordinal)
            && !name.StartsWith(PropertyPrefix, StringComparison.Ordinal)
            && !name.StartsWith(FieldPrefix, StringComparison.Ordinal)
            && !name.StartsWith("T:", StringComparison.Ordinal)
            && !name.StartsWith("E:", StringComparison.Ordinal))
        {
            invalid++;

            return null;
        }

        string? summary = Normalize(member.Element("summary"));
        Dictionary<string, string> parameters = new(StringComparer.Ordinal);

        foreach (XElement element in member.Elements("param"))
        {
            string? parameterName = element.Attribute("name")?.Value;
            string? text = Normalize(element);

            if (!string.IsNullOrWhiteSpace(parameterName) && !string.IsNullOrWhiteSpace(text))
            {
                parameters[parameterName] = text;
            }
        }

        return new TypeDocumentation(summary, parameters, Normalize(member.Element("returns")));
    }

    private static string? Normalize(XElement? element)
    {
        if (element is null)
        {
            return null;
        }

        string raw = string.Concat(element.Nodes().Select(Flatten));
        List<string> words = [.. raw
            .Split([' ', '\t', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)];

        return words.Count == 0 ? null : string.Join(' ', words);
    }

    private static string Flatten(XNode node) => node switch
    {
        XText text => text.Value,
        XElement element => element.Name.LocalName switch
        {
            "see" or "seealso" => element.Attribute("cref")?.Value is string cref
                ? ShortenCref(cref)
                : element.Value,
            "paramref" or "typeparamref" => element.Attribute("name")?.Value ?? element.Value,
            "c" or "code" or "para" => element.Value,
            _ => element.Value
        },
        _ => node.ToString()
    };

    private static string ShortenCref(string cref)
    {
        string value = cref;

        if (value.Length > 2 && value[1] == ':')
        {
            value = value[2..];
        }

        int lastDot = value.LastIndexOf('.');
        string name = lastDot >= 0 ? value[(lastDot + 1)..] : value;

        return name.Length == 0 ? value : name;
    }
}
