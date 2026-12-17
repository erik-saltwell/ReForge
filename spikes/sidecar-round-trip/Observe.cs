using ReScribe.Core.Config;
using ReScribe.Core.Workspace;
using ReScribe.Core.Roslyn;
using System.Text.Json;

record Seen(string Id,MemberHashes Hashes,ContextPacket Packet);
class Observe : IMemberSemanticAnalyzer
{
    public List<Seen> Calls=new();
    public Task<MemberSemanticResult> AnalyzeAsync(TargetMember m, ContextPacket packet, MemberHashes hashes, bool unsafeEdits, CancellationToken ct=default)
    {
        Calls.Add(new(m.DocId,hashes,packet));
        List<ApprovedSpanEdit> edits=[];
        List<FindingItem> findings=[];
        if(m.DocId=="M:Demo.PriceCalculator.SplitEvenly(System.Decimal)" && m.ManagedElements.Count==0)
            edits.Add(new(m.DocId,DocEditOperation.AddSection,DocSection.Summary, XmlContent:"Splits into two shares."));
        if(m.DocId=="M:Demo.PriceCalculator.SplitEvenly(System.Decimal,System.Int32)")
        {
            var e=m.ManagedElements.Single(x=>x.Section==DocSection.Returns);
            if(e.RawXml.Contains("All shares.")) edits.Add(new(m.DocId,DocEditOperation.UpdateSection,DocSection.Returns,
                TargetElementId:e.ElementId,XmlContent:"Shares in allocation order."));
        }
        if(m.Symbol.Name=="Validate")
            findings.Add(new("RS1001","probe",FindingKind.ContractConflict,m.FilePath,m.Location.Start.Line+1,
                m.Location.Start.Character+1,m.DocId,"summary","Contract promises to throw but implementation clamps."));
        return Task.FromResult(new MemberSemanticResult(edits,findings,false));
    }

    public static async Task<(Solution Output,Observe Trace,string Summary)> Run(string label,Solution sol,bool scoped=false,ReScribe.Core.Caching.SqliteCacheStore? cache=null,bool timing=false)
    {
        var project=sol.Projects.Single();
        var dir=Path.GetDirectoryName(project.Documents.First().FilePath!)!;
        var config=ConfigResolver.Create(dir,new(Isolated:true,RequireSelectors:["summary"],OptionalSelectors:["param","returns"]),
            credentialsStore:EmptyCredentialsStore.Instance);
        var comp=(await project.GetCompilationAsync())!;
        List<LoadedTargetDocument> docs=[];
        foreach(var doc in project.Documents.Where(d=>!scoped||d.Name=="Caller.cs"))
        {
            var tree=(await doc.GetSyntaxTreeAsync())!;
            docs.Add(new(doc.FilePath!,doc,project,comp,tree,comp.GetSemanticModel(tree)));
        }
        var workspace=new LoadedWorkspace((MSBuildWorkspace)sol.Workspace,sol,
            new(WorkspaceLoadMode.SingleProject,null,[],docs.Select(d=>d.FilePath).ToList(),scoped),docs,
            new Dictionary<ProjectId,Compilation>{{project.Id,comp}},[],[]);
        var symbols=new MemberCollector().CollectFromWorkspace(workspace,config).Select(m=>new {m.DocId,m.HasIncludeDirective,m.HasMalformedXml}).ToList();
        var check=await new CheckRunner().RunAsync(workspace,config);
        var analyzer=new Observe();
        var update=await new UpdateRunner().RunOnSolutionAsync(sol,docs.Select(d=>(d.FilePath,d.Document.Id,project.Id)).ToList(),
            f=>config.ResolveForFile(f),analyzer,cacheStore:cache,options:new(WriteToDisk:false,Concurrency:1));
        foreach(var (file,content) in update.UpdatedFileContents)
            sol=sol.WithDocumentText(docs.Single(d=>d.FilePath==file).Document.Id,SourceText.From(content));
        if(timing)return (sol,analyzer,"");
        string summary=JsonSerializer.Serialize(new {symbols,check,update.Report,calls=analyzer.Calls,update.UpdatedFileContents},
            new JsonSerializerOptions{WriteIndented=true}).Replace(dir,"$SRC");
        File.WriteAllText(Path.Combine(dir,"..",label+".json"),summary);
        Console.WriteLine($"{label}: members={symbols.Count} check={string.Join(",",check.Findings.Select(f=>f.DiagnosticId))} calls={analyzer.Calls.Count} applied={update.Report.Applied.Count} findings={string.Join(",",update.Report.Findings.Select(f=>f.DiagnosticId+"@"+f.Line))} errors={string.Join(",",check.Errors.Concat(update.Report.Errors).Select(e=>e.Message))}");
        return (sol,analyzer,summary);
    }
}
