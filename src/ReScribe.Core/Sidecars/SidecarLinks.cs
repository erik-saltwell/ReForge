using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace ReScribe.Core.Sidecars;

internal static class SidecarLinks
{
    private static readonly Regex Selector = new(
        @"^doc/members/member\[@id='([a-zA-Z0-9_-]+)'\]/documentation/", RegexOptions.CultureInvariant);

    public static string GetId(XElement include)
    {
        var match = Selector.Match((string?)include.Attribute("path") ?? "");
        if (!match.Success)
            throw new InvalidDataException("Unexpected ReScribe include selector.");
        return match.Groups[1].Value;
    }

    // Roslyn derives positional record property summaries from literal param tags.
    // On types with primary constructors it also binds included param tags to the
    // wrong symbol. Keep the tag shells in C# and select only their XML children.
    public static bool HasPrimaryConstructor(SyntaxNode node) => node is TypeDeclarationSyntax { ParameterList: not null };

    private static bool IsParameter(XElement e) => e.Name == "param" || e.Name == "typeparam";

    public static string Render(string file, string id, XElement doc, bool primary)
    {
        var prefix = $"doc/members/member[@id='{id}']/documentation/";
        XElement Include(string suffix) => new("include", new XAttribute("file", file), new XAttribute("path", prefix + suffix));
        if (!primary || !doc.Elements().Any(IsParameter))
            return Include("*").ToString();

        var lines = new List<string>();
        if (doc.Elements().Any(e => !IsParameter(e)))
            lines.Add(Include("*[not(self::param or self::typeparam)]").ToString());

        var seen = new HashSet<string>();
        foreach (var e in doc.Elements().Where(IsParameter))
        {
            var name = (string?)e.Attribute("name");
            var selector = $"{e.Name}[@name='{name}']/*";
            if (string.IsNullOrEmpty(name) || name.Contains('\'') || !seen.Add(selector) || e.Attributes().Count() != 1)
                throw new InvalidDataException($"Cannot uniquely include {e.Name} '{name}' on a primary constructor.");
            lines.Add(new XElement(e.Name, new XAttribute("name", name), Include(selector)).ToString(SaveOptions.DisableFormatting));
        }
        return string.Join('\n', lines);
    }

    // Roslyn binds included paramrefs against the record (and its synthesized
    // properties), where constructor parameters are out of scope. Only link a
    // property when its declaration is the positional parameter itself.
    private static string? PositionalProperty(SyntaxNode node, ISymbol symbol, string name)
    {
        if (node is not RecordDeclarationSyntax { ParameterList: { } list } ||
            symbol is not INamedTypeSymbol type)
            return null;

        foreach (var parameter in list.Parameters)
        {
            if (parameter.Identifier.ValueText != name) continue;
            if (type.GetMembers(name).OfType<IPropertySymbol>().Any(p =>
                p.DeclaringSyntaxReferences.Any(r => r.SyntaxTree == node.SyntaxTree && r.Span == parameter.Span)))
                return parameter.Identifier.Text;
        }
        return null;
    }

    // Match only at the start of an actual XML element identified by the reader.
    private static readonly Regex EmptyParamRef = new(
        """\G<paramref\s+name\s*=\s*(?:"[^"]*"|'[^']*')\s*(?:/>|>\s*</paramref\s*>)""",
        RegexOptions.CultureInvariant);

    // The compiler accepts only elements from an include XPath. Wrap bare parameter
    // prose without serializing the authored XML, which would change entities and whitespace.
    public static string PreparePrimaryDocumentation(string raw, SyntaxNode node, ISymbol symbol)
    {
        var fragment = $"<doc>{raw}</doc>";
        var text = SourceText.From(fragment);
        using var reader = XmlReader.Create(new StringReader(fragment),
            new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
        var info = (IXmlLineInfo)reader;
        int Offset() => text.Lines[info.LineNumber - 1].Start + info.LinePosition - 1;
        var edits = new List<TextChange>();
        int start = -1;
        bool hasElements = false, hasText = false;
        while (reader.Read())
        {
            if (reader.NodeType == XmlNodeType.Element && reader.Name == "paramref" &&
                reader.NamespaceURI.Length == 0 && reader.GetAttribute("name") is { } name &&
                PositionalProperty(node, symbol, name) is { } property)
            {
                var match = EmptyParamRef.Match(fragment, Offset() - 1);
                if (match.Success)
                    edits.Add(new TextChange(new TextSpan(match.Index, match.Length), $"<see cref=\"{property}\"/>"));
            }

            if (reader.Depth == 1 && reader.NodeType == XmlNodeType.Element && reader.Name is "param" or "typeparam")
            {
                if (reader.IsEmptyElement)
                    throw new InvalidDataException("Provide documentation for the empty primary constructor parameter.");
                start = fragment.IndexOf('>', Offset()) + 1;
                hasElements = hasText = false;
            }
            else if (start >= 0 && reader.Depth == 2)
            {
                if (reader.NodeType == XmlNodeType.Element) hasElements = true;
                if (reader.NodeType is XmlNodeType.Text or XmlNodeType.CDATA) hasText = true;
            }
            else if (start >= 0 && reader.Depth == 1 && reader.NodeType == XmlNodeType.EndElement)
            {
                if (!hasElements || hasText)
                {
                    edits.Add(new TextChange(new TextSpan(start, 0), "<para>"));
                    edits.Add(new TextChange(new TextSpan(Offset() - 2, 0), "</para>"));
                }
                start = -1;
            }
        }
        return edits.Count == 0 ? raw : text.WithChanges(edits).ToString()[5..^6];
    }
}
