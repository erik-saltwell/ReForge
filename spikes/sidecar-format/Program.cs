using System.Collections;
using System.Reflection;
using System.Text.Json;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.QuickInfo;
using Microsoft.CodeAnalysis.Text;

var options=new CSharpParseOptions(LanguageVersion.CSharp15, DocumentationMode.Diagnose);
var refs=new[]{ MetadataReference.CreateFromFile(typeof(object).Assembly.Location) };
var fmt=new SymbolDisplayFormat(
    typeQualificationStyle:SymbolDisplayTypeQualificationStyle.NameAndContainingTypesAndNamespaces,
    genericsOptions:SymbolDisplayGenericsOptions.IncludeTypeParameters | SymbolDisplayGenericsOptions.IncludeTypeConstraints,
    memberOptions:SymbolDisplayMemberOptions.IncludeType | SymbolDisplayMemberOptions.IncludeAccessibility |
        SymbolDisplayMemberOptions.IncludeModifiers | SymbolDisplayMemberOptions.IncludeParameters | SymbolDisplayMemberOptions.IncludeContainingType,
    parameterOptions:SymbolDisplayParameterOptions.IncludeParamsRefOut | SymbolDisplayParameterOptions.IncludeName |
        SymbolDisplayParameterOptions.IncludeType | SymbolDisplayParameterOptions.IncludeDefaultValue,
    miscellaneousOptions:SymbolDisplayMiscellaneousOptions.UseSpecialTypes | SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier |
        SymbolDisplayMiscellaneousOptions.EscapeKeywordIdentifiers,
    kindOptions:SymbolDisplayKindOptions.IncludeTypeKeyword);
CSharpCompilationOptions Opt(string dir)=>new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary,
    xmlReferenceResolver:new XmlFileResolver(dir),nullableContextOptions:NullableContextOptions.Enable);

object Emit(string dir)
{
    var trees=Directory.GetFiles(dir,"*.cs",SearchOption.AllDirectories).Where(f=>!f.Contains("/obj/Debug/")).Order()
        .Select(f=>CSharpSyntaxTree.ParseText(File.ReadAllText(f), options, f)).ToList();
    var comp=CSharpCompilation.Create("Demo",trees,refs,Opt(dir));
    var symbols=new List<object>();
    foreach(var tree in trees){
        var model=comp.GetSemanticModel(tree);
        foreach(var n in tree.GetRoot().DescendantNodes().Where(n=>n is TypeDeclarationSyntax or MethodDeclarationSyntax)){
            var sym=model.GetDeclaredSymbol(n)!;
            var doc=n.GetLeadingTrivia().SingleOrDefault(t=>t.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia));
            symbols.Add(new { file=Path.GetRelativePath(dir,tree.FilePath), line=tree.GetLineSpan(n.Span).StartLinePosition.Line,
                id=sym.GetDocumentationCommentId(),signature=sym.ToDisplayString(fmt),hasDoc=doc.RawKind!=0 });
        }
    }
    using var xml=new MemoryStream();
    using var dll=new MemoryStream();
    var emit=comp.Emit(dll,xmlDocumentationStream:xml);
    xml.Position=0;
    var diagnostics=emit.Diagnostics.Select(x=>new { code=x.Id, msg=x.GetMessage() }).ToArray();
    var content=emit.Success ? XDocument.Load(xml).Descendants("member").ToDictionary(m=>(string)m.Attribute("name")!,
        m=>new {summaries=m.Elements("summary").Select(x=>x.Value.Trim()),parameters=m.Elements("param").Select(x=>(string)x.Attribute("name")!)}) : null;
    return new { name=Path.GetFileName(dir),symbols,diagnostics,content };
}

static object Prop(object o,string property)=>o.GetType().GetProperty(property)!.GetValue(o)!;
static IEnumerable<object> Items(object o,string field)=>((IEnumerable)Prop(o,field)).Cast<object>();
static string Doc(object item)
{
    var factory=(Func<CancellationToken,IEnumerable<TaggedText>>)Prop(item,"DocumentationFactory");
    return string.Concat(factory(CancellationToken.None).Select(t=>t.Text));
}

async Task<object> ReadHelp(Document doc)
{
    var code=(await doc.GetTextAsync()).ToString();
    var pos=code.IndexOf("SplitEvenly(10m, 3)",StringComparison.Ordinal);
    var hover=await QuickInfoService.GetService(doc)!.GetQuickInfoAsync(doc,pos);
    var providerType=Assembly.Load("Microsoft.CodeAnalysis.CSharp.Features")
        .GetType("Microsoft.CodeAnalysis.CSharp.SignatureHelp.InvocationExpressionSignatureHelpProvider")!;
    var iface=providerType.GetInterfaces().Single(t=>t.Name=="ISignatureHelpProvider");
    var method=iface.GetMethod("GetItemsAsync")!;
    var pars=method.GetParameters();
    var trigger=pars[2].ParameterType;
    var constructor=trigger.GetConstructors(BindingFlags.Public|BindingFlags.Instance|BindingFlags.NonPublic).Single();
    var reason=Enum.Parse(constructor.GetParameters()[0].ParameterType,"InvokeSignatureHelpCommand");
    var info=constructor.Invoke([reason,null]);
    var task=(Task)method.Invoke(Activator.CreateInstance(providerType,true),
        [doc,pos+"SplitEvenly(10m, ".Length,info,Activator.CreateInstance(pars[3].ParameterType),CancellationToken.None])!;
    await task;
    var result=Prop(task,"Result");
    var help=Items(result,"Items").Select(o=>new {method=Doc(o),parameters=Items(o,"Parameters").Select(p=>new {name=Prop(p,"Name"),text=Doc(p)}).ToArray()}).ToArray();
    return new { hover=hover?.Sections.Select(s=>s.Text).ToArray(),help };
}

async Task<object> Editor(string dir,string phase,string? dll=null,bool track=false)
{
    using var ws=new AdhocWorkspace();
    var pr=ws.AddProject("DemoEditor",LanguageNames.CSharp).WithCompilationOptions(Opt(dir)).WithParseOptions(options).AddMetadataReferences(refs);
    if(dll is not null)
        pr=pr.AddMetadataReference(MetadataReference.CreateFromFile(dll,documentation:XmlDocumentationProvider.CreateFromFile(Path.ChangeExtension(dll,".xml"))));
    var files=dll is null? Directory.GetFiles(dir,"*.cs"):[Path.Combine(dir,"Caller.cs")];
    foreach(var f in files) pr=pr.AddDocument(Path.GetFileName(f),SourceText.From(File.ReadAllText(f)),filePath:f).Project;
    var xml=Directory.GetFiles(Path.GetDirectoryName(dir)!,"PriceCalculator.rescribe.xml",SearchOption.AllDirectories).SingleOrDefault();
    if(track && xml!=null)pr=pr.AddAdditionalDocument(Path.GetFileName(xml),SourceText.From(File.ReadAllText(xml)),filePath:xml).Project;
    Document Caller(Project p)=>p.Documents.Single(d=>d.Name=="Caller.cs");
    var initial=await ReadHelp(Caller(pr));
    if(phase!="change" || xml==null)return new {phase,initial};
    var original=File.ReadAllText(xml);
    var edited=original.Replace("VERSION_ONE","VERSION_TWO");
    try{
        File.WriteAllText(xml,edited);
        var same=await ReadHelp(Caller(pr));
        var changed=track? await ReadHelp(Caller(pr.Solution.WithAdditionalDocumentText(pr.AdditionalDocuments.Single().Id,SourceText.From(edited)).GetProject(pr.Id)!)):null;
        var fresh=await Editor(dir,"fresh",track:track);
        return new {phase,track,initial,same,changed,fresh};
    }finally{File.WriteAllText(xml,original);}
}

if(args[0]=="emit")
    foreach(var dir in args.Skip(1)) Console.WriteLine(JsonSerializer.Serialize(Emit(Path.GetFullPath(dir))));
else
    Console.WriteLine(JsonSerializer.Serialize(await Editor(Path.GetFullPath(args[1]),args[0],
        args[0]=="binary"?Path.GetFullPath(args[2]):null, args.Contains("track"))));
