global using Microsoft.CodeAnalysis;
global using Microsoft.CodeAnalysis.CSharp;
global using Microsoft.CodeAnalysis.CSharp.Syntax;
global using Microsoft.CodeAnalysis.Text;
global using Microsoft.CodeAnalysis.MSBuild;
global using System.Text;
global using System.Xml;
global using System.Xml.Linq;
global using ReScribe.Core.Editing;
global using ReScribe.Core.Models;
global using ReScribe.Core.Pipeline;
global using System.Diagnostics;
using System.Security;

record Slot(string Id, string Signature, int Start, int Length, int Declaration, string Indent, string? Raw);
record Entry(string Raw, int Line);
record Projection(string Source, string? Xml, string Status);

static class Adapter
{
    public static string XmlPath(string path, bool parallel) => Path.ChangeExtension(
        parallel ? Path.Combine(Path.GetDirectoryName(path)!, "..", "docs", Path.GetFileName(path)) : path, ".xml");
    static string Link(string path, bool parallel, string id) =>
        $"<include file=\"{Path.GetRelativePath(Path.GetDirectoryName(path)!, XmlPath(path,parallel))}\" path=\"doc/members/member[@name='{id}']/documentation/*\" />";
    static string NL(string text) => text.Contains("\r\n") ? "\r\n" : "\n";
    static string Block(string raw,string indent,string nl) =>
        string.Concat(raw.Split('\n').Select(line => indent+"/// "+line+nl));

    // Scope of this probe: conventional /// blocks, ordinary types and methods.
    public static async Task<List<Slot>> Slots(Document doc)
    {
        var text = await doc.GetTextAsync();
        var model = (await doc.GetSemanticModelAsync())!;
        var slots = new List<Slot>();
        foreach(var node in (await doc.GetSyntaxRootAsync())!.DescendantNodes().OfType<MemberDeclarationSyntax>()
            .Where(n=>n is TypeDeclarationSyntax or MethodDeclarationSyntax))
        {
            var sym = model.GetDeclaredSymbol(node)!;
            var line = text.Lines.GetLineFromPosition(node.SpanStart);
            var indent = text.ToString(TextSpan.FromBounds(line.Start,node.SpanStart));
            var trivia = node.GetLeadingTrivia().SingleOrDefault(t=>t.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia));
            int start = line.Start;
            string? raw = null;
            if (trivia.RawKind!=0)
            {
                start = text.Lines.GetLineFromPosition(trivia.FullSpan.Start).Start;
                var block = text.ToString(TextSpan.FromBounds(start,line.Start)).Replace("\r\n","\n").TrimEnd('\n');
                var lines = block.Split('\n');
                if (lines.Any(l=>!l.StartsWith(indent+"/// "))) throw new InvalidDataException("noncanonical trivia");
                raw = string.Join("\n",lines.Select(l=>l[(indent.Length+4)..]));
            }
            var signature = node switch {
                MethodDeclarationSyntax m => m.WithBody(null).WithExpressionBody(null).WithSemicolonToken(default).ToString().Trim(),
                TypeDeclarationSyntax t => t.ToString().Split('{')[0].Trim(),
                _ => ""
            };
            slots.Add(new(sym.GetDocumentationCommentId()!,signature,start,line.Start-start,line.LineNumber+1,indent,raw));
        }
        return slots;
    }

    // Use XML for validation and lookup, raw slices for editing. Re-serialization would
    // change quote style and numeric entities. This scanner is limited to our fixture shape.
    public static Dictionary<string,Entry> Read(string? xml)
    {
        var entries=new Dictionary<string,Entry>();
        if(xml==null) return entries;
        var root=XDocument.Parse(xml,LoadOptions.SetLineInfo).Root!;
        if(root.Name!="doc" || (string?)root.Attribute("owner")!="ReScribe" || root.Element("members")==null)
            throw new InvalidDataException("foreign XML");
        var lines=SourceText.From(xml).Lines;
        foreach(var m in root.Element("members")!.Elements("member"))
        {
            var tag=m.Elements("documentation").Single();
            var info=(IXmlLineInfo)tag;
            int start=lines[info.LineNumber-1].Start+info.LinePosition-2+"<documentation>".Length;
            int end=xml.IndexOf("</documentation>",start,StringComparison.Ordinal);
            if(!entries.TryAdd((string)m.Attribute("name")!,new(xml[start..end].Replace("\r\n","\n"),info.LineNumber)))
                throw new InvalidDataException("duplicate ID");
        }
        return entries;
    }

    public static async Task<Solution> Expand(Solution physical,bool parallel)
    {
        var result=physical;
        foreach(var doc in physical.Projects.Single().Documents)
        {
            var path=doc.FilePath!;
            var file=XmlPath(path,parallel);
            var entries=Read(File.Exists(file)?File.ReadAllText(file):null);
            var text=await doc.GetTextAsync();
            var changes=new List<TextChange>();
            foreach(var s in await Slots(doc))
            {
                if(s.Raw!=Link(path,parallel,s.Id)) continue;
                if(!entries.Remove(s.Id,out var e)) throw new InvalidDataException("missing entry "+s.Id);
                changes.Add(new(new(s.Start,s.Length),Block(e.Raw,s.Indent,NL(text.ToString()))));
            }
            if(entries.Count!=0) throw new InvalidDataException("orphan "+entries.Keys.First());
            if(changes.Count>0) result=result.WithDocumentText(doc.Id,text.WithChanges(changes));
        }
        return result;
    }

    public static async Task<Projection> Extract(Document doc,bool parallel)
    {
        var path=doc.FilePath!;
        var text=await doc.GetTextAsync();
        var nl=NL(text.ToString());
        var changes=new List<TextChange>();
        var entries=new List<string>();
        foreach(var s in await Slots(doc))
        {
            if(s.Raw==null) continue;
            XElement root;
            try { root=XElement.Parse("<root>"+s.Raw+"</root>"); }
            catch(XmlException) {return new(text.ToString(),null,"malformed");}
            if(root.Elements("include").Any()) return new(text.ToString(),null,"external");
            entries.Add($"<member name=\"{s.Id}\"><signature>{SecurityElement.Escape(s.Signature)}</signature>\n<documentation>{s.Raw}</documentation></member>");
            changes.Add(new(new(s.Start,s.Length),Block(Link(path,parallel,s.Id),s.Indent,nl)));
        }
        var xml=entries.Count==0 ? null : ("<doc owner=\"ReScribe\"><members>\n"+string.Join("\n",entries)+"\n</members></doc>\n").Replace("\n",nl);
        Read(xml);
        var linked=text.WithChanges(changes);
        new PostEditVerificationGate().VerifyOrThrow(path,text,linked,(CSharpParseOptions)doc.Project.ParseOptions!,changes);
        return new(linked.ToString(),xml,"ok");
    }

    public static async Task<string> Write(Document doc,bool parallel,bool migrate,bool interrupt=false)
    {
        var p=await Extract(doc,parallel);
        if(p.Status!="ok")return p.Status;
        var path=doc.FilePath!;
        var file=XmlPath(path,parallel);
        var old=File.Exists(file)?File.ReadAllText(file):null;
        if(migrate && old!=null && old!=p.Xml) return "conflict";
        if(p.Xml!=null && old!=p.Xml) {
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            await AtomicFileWriter.WriteAtomicAsync(file,p.Xml);
            if(File.ReadAllText(file)!=p.Xml)throw new IOException(file);
        }
        if(interrupt)return "interrupted";
        if(File.ReadAllText(path)!=p.Source) await AtomicFileWriter.WriteAtomicAsync(path,p.Source);
        return old!=null && migrate ? "resumed" : "ok";
    }
}
