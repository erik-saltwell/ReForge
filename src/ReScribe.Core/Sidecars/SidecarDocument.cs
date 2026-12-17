using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using ReScribe.Core.Editing;
using ReScribe.Core.Models;
using ReScribe.Core.Roslyn;
using ReScribe.Core.Workspace;

namespace ReScribe.Core.Sidecars;

/// <include file="SidecarDocument.rescribe.xml" path="doc/members/member[@id='fa7eb154e3e74f3f']/documentation/*" />
internal sealed class SidecarDocument
{
    private static readonly SymbolDisplayFormat Signature = new(
        typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypesAndNamespaces,
        genericsOptions: SymbolDisplayGenericsOptions.IncludeTypeParameters | SymbolDisplayGenericsOptions.IncludeTypeConstraints,
        memberOptions: SymbolDisplayMemberOptions.IncludeType | SymbolDisplayMemberOptions.IncludeAccessibility |
            SymbolDisplayMemberOptions.IncludeModifiers | SymbolDisplayMemberOptions.IncludeParameters |
            SymbolDisplayMemberOptions.IncludeContainingType | SymbolDisplayMemberOptions.IncludeExplicitInterface |
            SymbolDisplayMemberOptions.IncludeRef,
        parameterOptions: SymbolDisplayParameterOptions.IncludeParamsRefOut | SymbolDisplayParameterOptions.IncludeName |
            SymbolDisplayParameterOptions.IncludeType | SymbolDisplayParameterOptions.IncludeDefaultValue,
        miscellaneousOptions: SymbolDisplayMiscellaneousOptions.UseSpecialTypes | SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier |
            SymbolDisplayMiscellaneousOptions.EscapeKeywordIdentifiers,
        propertyStyle: SymbolDisplayPropertyStyle.ShowReadWriteDescriptor,
        delegateStyle: SymbolDisplayDelegateStyle.NameAndSignature,
        kindOptions: SymbolDisplayKindOptions.IncludeTypeKeyword);

    private static string DisplaySignature(ISymbol symbol, SyntaxNode node, SemanticModel model, CancellationToken token)
    {
        var display = symbol.ToDisplayString(Signature);
        if (node is not TypeDeclarationSyntax { ParameterList: { } list })
            return display;

        var type = symbol.ToDisplayString(Signature.WithGenericsOptions(SymbolDisplayGenericsOptions.IncludeTypeParameters));
        var parameters = list.Parameters.Select(p => model.GetDeclaredSymbol(p, token)?.ToDisplayString(Signature) ?? p.ToString());
        return display.Insert(type.Length, $"({string.Join(", ", parameters)})");
    }

    private readonly Dictionary<string, string> _links = new(StringComparer.Ordinal);
    private readonly Dictionary<string, (int Line, int Column)> _locations = new(StringComparer.Ordinal);
    private readonly string _newline;
    private readonly string _relative;
    private SidecarXml _xml;
    private readonly SourceText _physical;
    private readonly string? _originalXml;
    public string FilePath { get; }
    public string XmlPath { get; }
    public bool HasInline { get; private set; }
    public bool HasContracts => _xml.Entries.Count > 0;

    public SidecarDocument(string path, string xmlPath, SourceText physical)
    {
        FilePath = path;
        XmlPath = xmlPath;
        _relative = Path.GetRelativePath(Path.GetDirectoryName(path)!, xmlPath).Replace(Path.DirectorySeparatorChar, '/');
        _physical = physical;
        _newline = physical.ToString().Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : "\n";
        _originalXml = File.Exists(xmlPath) ? File.ReadAllText(xmlPath) : null;
        _xml = new SidecarXml(_originalXml, _newline);
    }

    public FindingItem Locate(FindingItem item)
    {
        if (!_locations.TryGetValue(item.Member, out var pos))
            return item;

        item = item with { Line = pos.Line, Column = pos.Column };
        if (_links.TryGetValue(item.Member, out var id) && _xml.Entries.TryGetValue(id, out var entry))
            item = item with { SidecarFile = XmlPath, SidecarLine = entry.Line };
        return item;
    }

    private static string Raw(DocumentationCommentTriviaSyntax doc) =>
        XmlDocSyntaxHelper.ExtractRawInnerXml(doc).TrimEnd('\n');

    private static string Indent(SourceText text, int position)
    {
        var line = text.Lines.GetLineFromPosition(position);
        var prefix = text.ToString(TextSpan.FromBounds(line.Start, position));
        return string.IsNullOrWhiteSpace(prefix) ? prefix : "";
    }

    private string Inline(string raw, string indent) =>
        "/// " + raw.Replace("\n", _newline + indent + "/// ", StringComparison.Ordinal) + _newline;

    private static IEnumerable<(SyntaxNode Node, ISymbol Symbol, string Name, DocumentationCommentTriviaSyntax? Doc)> Declarations(
        SemanticModel model, CancellationToken token)
    {
        var tree = model.SyntaxTree;
        foreach (var node in MemberCollector.EnumerateDeclarationNodes(tree.GetRoot(token)))
        {
            var symbol = model.GetDeclaredSymbol(node, token);
            if (symbol is null || symbol.IsImplicitlyDeclared || GeneratedCodeDetector.IsGeneratedMemberInTree(symbol, tree))
                continue;

            var doc = XmlDocSyntaxHelper.GetDocumentationCommentTrivia(node);
            yield return (node, symbol, symbol.GetDocumentationCommentId() ?? symbol.ToDisplayString(), doc);
        }
    }

    public async Task<SourceText> ExpandAsync(Document document, CancellationToken token)
    {
        var model = (await document.GetSemanticModelAsync(token))!;
        var changes = new List<TextChange>();
        var claimed = new HashSet<string>(StringComparer.Ordinal);
        var inline = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var (node, symbol, name, doc) in Declarations(model, token))
        {
            var pos = node.GetLocation().GetLineSpan().StartLinePosition;
            _locations.TryAdd(name, (pos.Line + 1, pos.Character + 1));
            if (doc is null) continue;
            var host = XmlDocSyntaxHelper.GetTriviaHostNode(node);
            if (host.GetLeadingTrivia().Count(t => t.GetStructure() is DocumentationCommentTriviaSyntax) != 1)
                throw new InvalidDataException($"Multiple documentation blocks on {name}. Merge them before migrating.");
            var raw = Raw(doc);
            if (!XmlDocSyntaxHelper.TryParseXmlFragment(raw, out var root, out _))
            {
                if (raw.Contains(SidecarPaths.Suffix, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException($"Malformed include on {name}.");
                continue;
            }

            var includes = root!.Descendants("include").ToArray();
            if (includes.Length == 0)
            {
                if (root.Nodes().OfType<XText>().Any(t => !string.IsNullOrWhiteSpace(t.Value)) &&
                    root.Elements().All(e => e.Name.LocalName is "see" or "c" or "paramref" or "typeparamref"))
                {
                    raw = $"<summary>{raw}</summary>";
                    if (host is BaseFieldDeclarationSyntax { Declaration.Variables.Count: > 1 })
                        throw new InvalidDataException($"Split the shared declaration for {name} before migrating.");
                    changes.Add(new TextChange(doc.FullSpan, Inline(raw, Indent(_physical, doc.FullSpan.Start))));
                }
                if (root.HasElements || !string.IsNullOrWhiteSpace(root.Value))
                {
                    HasInline = true;
                    if (HasContracts)
                        inline[name] = SidecarLinks.HasPrimaryConstructor(node) ? SidecarLinks.PreparePrimaryDocumentation(raw, node, symbol) : raw;
                }
                continue;
            }

            var owned = includes.FirstOrDefault(e =>
                ((string?)e.Attribute("file"))?.EndsWith(SidecarPaths.Suffix, StringComparison.OrdinalIgnoreCase) == true);
            if (owned is null) continue;
            var id = SidecarLinks.GetId(owned);
            var referenced = Path.GetFullPath(owned.Attribute("file")!.Value, Path.GetDirectoryName(FilePath)!);
            if (!SidecarPaths.Comparer.Equals(referenced, XmlPath))
                throw new InvalidDataException($"Include on {name} refers to '{referenced}'. Expected '{XmlPath}'. Move the owned entry and update the link together.");
            if (!_xml.Entries.TryGetValue(id, out var entry))
                throw new InvalidDataException($"No entry '{id}' in '{XmlPath}' for {name}.");
            var expected = SidecarLinks.Render(_relative, id, XElement.Parse("<doc>" + entry.Contract.Raw + "</doc>"),
                SidecarLinks.HasPrimaryConstructor(node));
            if (!XNode.DeepEquals(XElement.Parse("<doc>" + raw + "</doc>"), XElement.Parse("<doc>" + expected + "</doc>")))
                throw new InvalidDataException($"Unexpected or mixed ReScribe include on {name}. Check the generated links.");
            if (!claimed.Add(id) || !_links.TryAdd(name, id))
                throw new InvalidDataException($"Shared or ambiguous documentation '{id}' on {name}. Check for a copied include.");

            var indent = Indent(_physical, doc.FullSpan.Start);
            changes.Add(new TextChange(doc.FullSpan, Inline(entry.Contract.Raw, indent)));
        }

        foreach (var (name, id) in _links)
        {
            var previous = _xml.Entries[id].Contract.Name;
            if (previous != name && _locations.ContainsKey(previous))
                throw new InvalidDataException($"Include '{id}' on {name} belongs to another live declaration, {previous}.");
        }

        foreach (var entry in _xml.Entries.Values.Where(e => !claimed.Contains(e.Contract.Id)))
        {
            var c = entry.Contract;
            // The XML write may have finished before an interrupted migration replaced the source.
            if (!inline.TryGetValue(c.Name, out var raw) || raw != c.Raw || !_links.TryAdd(c.Name, c.Id))
                throw new InvalidDataException($"Unreferenced or conflicting entry '{c.Id}' ({c.Name}) in '{XmlPath}'. Review before removing or reconnecting it.");
        }
        return changes.Count == 0 ? _physical : _physical.WithChanges(changes);
    }

    public async Task<Projection?> ProjectAsync(Document document, IReadOnlyList<AppliedEdit> applied, CancellationToken token)
    {
        var model = (await document.GetSemanticModelAsync(token))!;
        var text = await document.GetTextAsync(token);
        var edits = new List<TextChange>();
        var normalized = new List<TextChange>();
        var contracts = new List<Contract>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var positions = new List<(string Name, int Position)>();
        foreach (var (node, symbol, name, doc) in Declarations(model, token))
        {
            positions.Add((name, node.SpanStart));
            if (doc is null) continue;
            var raw = Raw(doc);
            if (!XmlDocSyntaxHelper.TryParseXmlFragment(raw, out var root, out _) ||
                !root!.HasElements || root.Descendants("include").Any())
                continue;

            var host = XmlDocSyntaxHelper.GetTriviaHostNode(node);
            if (host is BaseFieldDeclarationSyntax { Declaration.Variables.Count: > 1 } ||
                host.GetLeadingTrivia().Count(t => t.GetStructure() is DocumentationCommentTriviaSyntax) != 1 ||
                !seen.Add(name))
                throw new InvalidDataException($"Cannot uniquely associate documentation with {name}. Split shared declaration or comment blocks.");

            string? inherits = null;
            var inherit = doc.Content.FirstOrDefault(n => XmlDocSyntaxHelper.GetTopLevelElementName(n) == "inheritdoc");
            if (inherit is not null)
                inherits = new InheritDocResolver().Resolve(symbol, inherit, model, model.Compilation).TargetSymbol?.GetDocumentationCommentId();

            if (!_links.TryGetValue(name, out var id))
                id = Guid.NewGuid().ToString("N")[..16];
            var primary = SidecarLinks.HasPrimaryConstructor(node);
            var indent = Indent(text, doc.FullSpan.Start);
            if (primary)
            {
                var prepared = SidecarLinks.PreparePrimaryDocumentation(raw, node, symbol);
                if (prepared != raw)
                    normalized.Add(new TextChange(doc.FullSpan, Inline(prepared, indent)));
                raw = prepared;
            }
            contracts.Add(new Contract(id, name, DisplaySignature(symbol, node, model, token), raw, inherits));
            var link = Inline(SidecarLinks.Render(_relative, id, root, primary), indent);
            var span = doc.FullSpan;
            if (doc.ParentTrivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia))
            {
                var line = text.Lines.GetLineFromPosition(span.End);
                var tail = text.ToString(TextSpan.FromBounds(span.End, line.End));
                if (string.IsNullOrWhiteSpace(tail))
                    link = link.TrimEnd('\r', '\n');
                else
                {
                    link += indent;
                    span = TextSpan.FromBounds(span.Start, span.End + tail.Length - tail.TrimStart().Length);
                }
            }
            edits.Add(new TextChange(span, link));
        }

        var removed = applied.Where(e => e.Action == AppliedEditAction.Removed).Select(e => e.Member).ToHashSet();
        if (_links.Keys.Any(k => !seen.Contains(k) && !removed.Contains(k)) ||
            applied.Any(e => e.Action != AppliedEditAction.Removed && !seen.Contains(e.Member)))
            throw new InvalidDataException("An edit would detach a contract. Review the affected XML before continuing.");
        if (contracts.Count == 0 && !HasContracts && applied.Count == 0) return null;

        var source = text.WithChanges(edits);
        var xmlText = _xml.Render(contracts, _links.Where(p => !seen.Contains(p.Key)).Select(p => p.Value));
        var xml = new SidecarXml(xmlText, _newline);
        if (xml.Entries.Count != contracts.Count || contracts.Any(c => !xml.Entries.TryGetValue(c.Id, out var saved) || saved.Contract != c))
            throw new InvalidDataException($"Could not verify the documentation in '{XmlPath}'.");

        new PostEditVerificationGate().VerifyOrThrow(FilePath, _physical, source,
            (CSharpParseOptions)model.SyntaxTree.Options, source.GetTextChanges(_physical).ToList());

        var locations = new Dictionary<string, (int, int)>(StringComparer.Ordinal);
        var projected = CSharpSyntaxTree.ParseText(source, (CSharpParseOptions)model.SyntaxTree.Options, cancellationToken: token);
        var declarations = MemberCollector.EnumerateDeclarationNodes(projected.GetRoot(token))
            .Where(n => !n.IsMissing).ToDictionary(n => n.SpanStart);
        var byName = contracts.ToDictionary(c => c.Name);
        int change = 0, shift = 0;
        foreach (var (name, start) in positions)
        {
            while (change < edits.Count && edits[change].Span.End <= start)
            {
                var edit = edits[change++];
                shift += edit.NewText!.Length - edit.Span.Length;
            }
            if (byName.TryGetValue(name, out var contract))
            {
                if (!declarations.TryGetValue(start + shift, out var node) ||
                    XmlDocSyntaxHelper.GetDocumentationCommentTrivia(node) is not { } link ||
                    !Raw(link).Equals(SidecarLinks.Render(_relative, contract.Id,
                        XElement.Parse("<doc>" + contract.Raw + "</doc>"), SidecarLinks.HasPrimaryConstructor(node)), StringComparison.Ordinal))
                    throw new InvalidDataException($"Could not verify the generated include for {name}.");
            }
            var pos = source.Lines.GetLinePosition(start + shift);
            locations.TryAdd(name, (pos.Line + 1, pos.Character + 1));
        }
        return new Projection(source, xmlText, xml, locations, normalized.Count == 0 ? null : text.WithChanges(normalized));
    }

    internal sealed record Projection(SourceText Source, string Text, SidecarXml Xml, Dictionary<string, (int, int)> Locations,
        SourceText? NormalizedDocument);

    public async Task SaveAsync(Projection output, Dictionary<string, string> written, CancellationToken token)
    {
        var source = output.Source.ToString();
        var oldSource = _physical.ToString();
        if (_originalXml != output.Text || source != oldSource)
        {
            if (File.ReadAllText(FilePath) != oldSource ||
                (File.Exists(XmlPath) ? File.ReadAllText(XmlPath) : null) != _originalXml)
                throw new IOException("Source or sidecar changed during analysis. Rerun ReScribe.");
            if (_originalXml != output.Text && (output.Xml.Entries.Count > 0 || _originalXml is not null))
            {
                await AtomicFileWriter.WriteAtomicAsync(XmlPath, output.Text, cancellationToken: token);
                if (File.ReadAllText(XmlPath) != output.Text) throw new IOException($"Failed to verify '{XmlPath}'.");
                written[XmlPath] = output.Text;
            }
            if (source != oldSource)
            {
                try
                {
                    if (File.ReadAllText(FilePath) != oldSource) throw new IOException("Source changed during sidecar update.");
                    await AtomicFileWriter.WriteAtomicAsync(FilePath, source, cancellationToken: CancellationToken.None);
                    written[FilePath] = source;
                }
                catch (Exception ex) when (SidecarSession.IsStorageError(ex))
                {
                    // Undo only our own write. Never replace an intervening external edit.
                    if (written.ContainsKey(XmlPath) && File.ReadAllText(XmlPath) == output.Text)
                    {
                        if (_originalXml is null) File.Delete(XmlPath);
                        else await AtomicFileWriter.WriteAtomicAsync(XmlPath, _originalXml, cancellationToken: CancellationToken.None);
                        written.Remove(XmlPath);
                    }
                    throw;
                }
            }
        }
        _xml = output.Xml;
        _links.Clear();
        foreach (var e in _xml.Entries.Values)
            _links.Add(e.Contract.Name, e.Contract.Id);
        _locations.Clear();
        foreach (var (name, pos) in output.Locations)
            _locations.Add(name, pos);
    }
}
