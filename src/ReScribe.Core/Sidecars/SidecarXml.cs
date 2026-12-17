using System.Security;
using System.Xml;
using System.Xml.Linq;
using Microsoft.CodeAnalysis.Text;

namespace ReScribe.Core.Sidecars;

internal sealed record Contract(string Id, string Name, string Signature, string Raw, string? Inherits);

/// <include file="SidecarXml.rescribe.xml" path="doc/members/member[@id='3483445c77c2419c']/documentation/*" />
internal sealed class SidecarXml
{
    internal sealed record Entry(Contract Contract, TextSpan Span, int Line);

    private readonly SourceText _text;
    private readonly int _insert;
    private readonly string _newline;
    public Dictionary<string, Entry> Entries { get; } = new(StringComparer.Ordinal);

    public SidecarXml(string? content, string newline)
    {
        content ??= $"<doc owner=\"ReScribe\">{newline}  <members>{newline}  </members>{newline}</doc>{newline}";
        _text = SourceText.From(content);
        _newline = content.Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : "\n";
        using var reader = Read(content);
        var root = XDocument.Load(reader, LoadOptions.SetLineInfo | LoadOptions.PreserveWhitespace).Root;
        if (root?.Name != "doc" || (string?)root.Attribute("owner") != "ReScribe" ||
            root.Elements("members").Count() != 1 || root.Element("members")!.IsEmpty)
            throw new InvalidDataException("Expected a ReScribe-owned doc/members container. Refusing to replace unrelated XML.");

        // XElement exposes the start position. The reader also gives the matching end tag,
        // even when the authored documentation contains comments, CDATA or nested elements.
        using var tags = Read(content);
        var ends = new Dictionary<int, int>();
        var stack = new Stack<int>();
        while (tags.Read())
        {
            if (tags.NodeType == XmlNodeType.Element && !tags.IsEmptyElement)
                stack.Push(Offset((IXmlLineInfo)tags));
            else if (tags.NodeType == XmlNodeType.EndElement)
                ends.Add(stack.Pop(), Offset((IXmlLineInfo)tags) - 1);
        }

        var members = root.Element("members")!;
        _insert = ends[Offset(members)];
        var line = _text.Lines.GetLineFromPosition(_insert);
        if (string.IsNullOrWhiteSpace(content[line.Start.._insert]))
            _insert = line.Start;

        foreach (var member in members.Elements("member"))
        {
            var id = Required(member, "id");
            var name = Required(member, "name");
            var signature = member.Element("signature");
            var doc = member.Element("documentation");
            if (signature is null || doc is null || doc.IsEmpty || member.Elements().Count() != 2 ||
                member.Attributes().Any(a => a.Name != "id" && a.Name != "name" && a.Name != "inherits") ||
                member.Nodes().Any(x => x is not XElement && (x is not XText t || !string.IsNullOrWhiteSpace(t.Value))) ||
                signature.HasAttributes || signature.Nodes().Any(n => n is not XText) || doc.HasAttributes ||
                doc.Descendants("include").Any() || !doc.HasElements ||
                doc.Nodes().OfType<XText>().Any(t => !string.IsNullOrWhiteSpace(t.Value)))
                throw new InvalidDataException($"Unsupported or empty entry '{id}'. Preserve its content and resolve it manually.");

            var start = Offset(doc);
            var raw = content[(content.IndexOf('>', start) + 1)..ends[start]].ReplaceLineEndings("\n");
            if (raw.StartsWith('\n') && raw.EndsWith("\n      ", StringComparison.Ordinal))
                raw = string.Join('\n', raw[1..^7].Split('\n').Select(l => l.StartsWith("        ", StringComparison.Ordinal) ? l[8..] : l));
            var contract = new Contract(id, name, signature.Value, raw, (string?)member.Attribute("inherits"));
            var span = TextSpan.FromBounds(Offset(member), content.IndexOf('>', ends[Offset(member)]) + 1);
            if (!Entries.TryAdd(id, new Entry(contract, span, ((IXmlLineInfo)doc.Elements().First()).LineNumber)))
                throw new InvalidDataException($"Duplicate sidecar ID '{id}'.");
        }
    }

    private static XmlReader Read(string text) => XmlReader.Create(new StringReader(text),
        new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });

    private int Offset(IXmlLineInfo node) => _text.Lines[node.LineNumber - 1].Start + node.LinePosition - 2;

    private static string Required(XElement node, string key) =>
        (string?)node.Attribute(key) is { Length: > 0 } value ? value :
            throw new InvalidDataException($"Missing member {key}.");

    public string Render(IReadOnlyList<Contract> contracts, IEnumerable<string> removed)
    {
        var changes = new List<TextChange>();
        foreach (var id in removed)
        {
            var span = Entries[id].Span;
            var first = _text.Lines.GetLineFromPosition(span.Start);
            var last = _text.Lines.GetLineFromPosition(span.End);
            if (string.IsNullOrWhiteSpace(_text.ToString(TextSpan.FromBounds(first.Start, span.Start))) &&
                string.IsNullOrWhiteSpace(_text.ToString(TextSpan.FromBounds(span.End, last.End))))
                span = TextSpan.FromBounds(first.Start, last.EndIncludingLineBreak);
            changes.Add(new TextChange(span, ""));
        }
        var additions = new List<string>();
        foreach (var contract in contracts)
        {
            if (Entries.TryGetValue(contract.Id, out var old) && old.Contract == contract)
                continue;

            var inherits = contract.Inherits is null ? "" : $" inherits=\"{SecurityElement.Escape(contract.Inherits)}\"";
            var text = string.Join(_newline,
                $"<member id=\"{SecurityElement.Escape(contract.Id)}\" name=\"{SecurityElement.Escape(contract.Name)}\"{inherits}>",
                $"      <signature>{SecurityElement.Escape(contract.Signature)}</signature>",
                "      <documentation>",
                "        " + contract.Raw.Replace("\n", _newline + "        ", StringComparison.Ordinal),
                "      </documentation>",
                "    </member>");
            if (old is null)
                additions.Add("    " + text + _newline);
            else
                changes.Add(new TextChange(old.Span, text));
        }

        if (additions.Count > 0)
            changes.Add(new TextChange(new TextSpan(_insert, 0), string.Concat(additions)));
        return _text.WithChanges(changes).ToString();
    }
}
