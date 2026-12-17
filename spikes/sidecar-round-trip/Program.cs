using System.Security.Cryptography;
using System.Text.Json;

using var w=MSBuildWorkspace.Create();
var run=Directory.CreateDirectory(Path.GetFullPath($"obj/run-{DateTime.UtcNow:yyyyMMdd-HHmmss-fff}")).FullName;
Console.WriteLine($"run={run} Roslyn={typeof(Solution).Assembly.GetName().Version}");
File.WriteAllText("obj/latest",run);
var references=new[]{MetadataReference.CreateFromFile(typeof(object).Assembly.Location)};
var parse=new CSharpParseOptions(LanguageVersion.CSharp15,DocumentationMode.Diagnose);
Solution Load(string dir)
{
    var id=ProjectId.CreateNewId();
    var sol=w.CurrentSolution.AddProject(id,"Demo","Demo",LanguageNames.CSharp)
        .WithProjectCompilationOptions(id,new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary,xmlReferenceResolver:new XmlFileResolver(dir)))
        .WithProjectParseOptions(id,parse).WithProjectMetadataReferences(id,references);
    foreach(var file in Directory.GetFiles(dir,"*.cs").Order())
        sol=sol.AddDocument(DocumentId.CreateNewId(id),Path.GetFileName(file),
            SourceText.From(File.ReadAllText(file), AtomicFileWriter.DetectEncoding(file)),filePath:file);
    return sol;
}
string Init(string name)
{
    var dir=Directory.CreateDirectory(Path.Combine(run,name,"src")).FullName;
    foreach(var f in Directory.GetFiles("fixtures","*.cs"))
    {
        var bom=f.EndsWith("PriceCalculator.cs");
        File.WriteAllText(Path.Combine(dir,Path.GetFileName(f)),File.ReadAllText(f).ReplaceLineEndings(bom?"\r\n":"\n"),new UTF8Encoding(bom));
    }
    return dir;
}
IEnumerable<Document> Docs(Solution s)=>s.Projects.Single().Documents;
async Task<bool> Same(Solution a,Solution b)
{
    foreach(var doc in Docs(a))
        if((await doc.GetTextAsync()).ToString()!=(await Docs(b).Single(d=>d.Name==doc.Name).GetTextAsync()).ToString())return false;
    return true;
}
async Task<string> Emit(Solution sol,string phase)
{
    var dir=Path.GetDirectoryName(Docs(sol).First().FilePath!)!;
    var comp=(await sol.Projects.Single().GetCompilationAsync())!;
    using var xml=new MemoryStream();
    using var dll=new MemoryStream();
    var result=comp.Emit(dll,xmlDocumentationStream:xml);
    Console.WriteLine($"emit {phase}: success={result.Success} diagnostics={string.Join(",",result.Diagnostics.Select(x=>x.Id))}");
    File.WriteAllBytes(Path.Combine(dir,"..",phase+".compiler.xml"),xml.ToArray());
    xml.Position=0;
    var tree=XDocument.Load(xml);
    // Limit normalization to the only multiline prose in the fixture.
    foreach(var t in tree.Descendants("summary").Where(x=>!x.HasElements))
        t.Value=t.Value.Trim();
    return tree.ToString(SaveOptions.DisableFormatting);
}
Dictionary<string,string> Snapshot(string dir,string name)
{
    var hashes=new Dictionary<string,string>();
    foreach(var where in new[]{"src","docs"})
    {
        var parent=Path.Combine(dir,"..",where);
        if(!Directory.Exists(parent)) continue;
        foreach(var file in Directory.GetFiles(parent))
        {
            string key=where+"/"+Path.GetFileName(file);
            var copy=Path.Combine(dir,"..","snapshots",name,key);
            Directory.CreateDirectory(Path.GetDirectoryName(copy)!);
            File.Copy(file,copy);
            hashes[key]=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(file)));
        }
    }
    return hashes;
}
void Diff(Dictionary<string,string> a,Dictionary<string,string> b,string phase) =>
    Console.WriteLine($"{phase} changed=[{string.Join(",",a.Keys.Union(b.Keys).Where(k=>a.GetValueOrDefault(k)!=b.GetValueOrDefault(k)))}]");
async Task Store(Solution s,bool parallel,bool migration)
{
    foreach(var doc in Docs(s))
    {
        var status=await Adapter.Write(doc,parallel,migration);
        if(status!="ok")throw new InvalidDataException(doc.Name+" "+status);
    }
}
if(args.Contains("commit-probe"))
{
    // This hook exists only in the second, instrumented copy under obj/core.
    var hook=typeof(UpdateRunner).GetField("BeforeTracking")!;
    var dir=Init("commit");
    await Store(Load(dir),false,true);
    await using var db=await ReScribe.Core.Caching.SqliteCacheStore.OpenAsync(Path.Combine(run,"commit","db"));
    async Task Measure(string label,bool commit)
    {
        Func<Solution,Task<bool>> persist=async s=>{
            if(!commit)return false;
            await Store(s,false,false);
            return await Same(s,await Adapter.Expand(Load(dir),false));
        };
        hook.SetValue(null,persist);
        await Observe.Run(label,await Adapter.Expand(Load(dir),false),cache:db);
        var stats=await db.GetStatsAsync();
        Console.WriteLine($"{label}: tracked={stats.GeneratedDocsTracked} manual={stats.ManuallyEditedWithoutCodeChange}");
    }
    await Measure("abort",false);
    await Measure("success",true);
    await Measure("unchanged",true);
    var file=Path.Combine(dir,"PriceCalculator.xml");
    File.WriteAllText(file,File.ReadAllText(file).Replace("allocation order","distribution order"));
    await Measure("user-edit",true);
    return;
}
var inline=Load(Init("inline"));
var baseline=await Observe.Run("baseline",inline);
var before=await Emit(inline,"before");
var after=await Emit(baseline.Output,"after");
var repeat=await Observe.Run("repeat",baseline.Output);
var scoped=await Observe.Run("scoped",baseline.Output,true);
var calc=Docs(baseline.Output).Single(d=>d.Name=="PriceCalculator.cs");
var changed=baseline.Output.WithDocumentText(calc.Id,SourceText.From((await calc.GetTextAsync()).ToString().Replace("allocation order","distribution order")));
var manual=await Observe.Run("manual",changed);
foreach(var parallel in new[]{false,true})
{
    var name=parallel?"parallel":"adjacent";
    Console.WriteLine($"-- {name}");
    string dir=Init(name);
    var original=Load(dir);
    Snapshot(dir,"original");
    await Store(original,parallel,true);
    var migrated=Snapshot(dir,"migrated");
    var physical=Load(dir);
    Console.WriteLine("before equivalent="+(await Emit(physical,"before")==before));
    await Observe.Run("unexpanded",physical);
    var expanded=await Adapter.Expand(physical,parallel);
    Console.WriteLine($"inline restored={await Same(inline,expanded)} same paths/IDs={Docs(physical).All(d=>expanded.GetDocument(d.Id)?.FilePath==d.FilePath)}");
    var update=await Observe.Run("expanded",expanded);
    Console.WriteLine($"baseline trace equal={update.Summary==baseline.Summary} final inline equal={await Same(baseline.Output,update.Output)}");
    Console.WriteLine("caller reads updated returns="+update.Trace.Calls.Single(c=>c.Id=="M:Demo.Caller.First").Packet.PromptPayload.Contains("Shares in allocation order."));
    await Store(update.Output,parallel,false);
    var final=Snapshot(dir,"updated");
    Diff(migrated,final,"update");
    var disk=Load(dir);
    Console.WriteLine("after equivalent="+(await Emit(disk,"after")==after));
    var src=Docs(disk).Single(d=>d.Name=="PriceCalculator.cs");
    var xml=Adapter.XmlPath(src.FilePath!,parallel);
    var claim=(await Adapter.Slots(src)).Single(s=>s.Id.Contains(".Validate("));
    var location=Adapter.Read(File.ReadAllText(xml))[claim.Id];
    Console.WriteLine($"Validate: {src.Name}:{claim.Declaration} {Path.GetFileName(xml)}:{location.Line} preserved={location.Raw.Contains("Throws if")}");
    var round=await Adapter.Expand(disk,parallel);
    var again=await Observe.Run("repeat",round);
    Console.WriteLine($"repeat trace equal={again.Summary==repeat.Summary} scoped trace equal={(await Observe.Run("scoped",round,true)).Summary==scoped.Summary}");
    await Store(again.Output,parallel,false);
    Diff(final,Snapshot(dir,"repeat"),"repeat");
    File.WriteAllText(xml,File.ReadAllText(xml).Replace("allocation order","distribution order"));
    var mut=await Observe.Run("manual",await Adapter.Expand(Load(dir),parallel));
    Console.WriteLine("manual trace equal="+(mut.Summary==manual.Summary));
    foreach(var c in mut.Trace.Calls.Where(c=>c.Id.Contains("Caller.")||c.Id.EndsWith("Decimal,System.Int32)")))
    {
        var old=again.Trace.Calls.Single(x=>x.Id==c.Id);
        Console.WriteLine($"{c.Id}: affirmation changed={old.Hashes.AffirmationCodeHash!=c.Hashes.AffirmationCodeHash} LLM key changed={old.Hashes.LlmCacheKey!=c.Hashes.LlmCacheKey} prompt changed={old.Packet.PromptPayload!=c.Packet.PromptPayload}");
    }
}

Console.WriteLine("-- interrupted migration");
var recovery=Init("recovery");
var origin=Load(recovery);
var target=Docs(origin).Single(d=>d.Name=="PriceCalculator.cs");
var cs=target.FilePath!;
var side=Adapter.XmlPath(cs,false);
var startBytes=File.ReadAllBytes(cs);
Console.WriteLine(await Adapter.Write(target,false,true,true));
var saved=File.ReadAllBytes(side);
Console.WriteLine($"source preserved={startBytes.SequenceEqual(File.ReadAllBytes(cs))}, entries={Adapter.Read(File.ReadAllText(side)).Count}");
File.WriteAllText(side,File.ReadAllText(side).Replace("All shares.","Different contract."));
var divergent=File.ReadAllBytes(side);
Console.WriteLine($"{await Adapter.Write(target,false,true)} both preserved={divergent.SequenceEqual(File.ReadAllBytes(side)) && startBytes.SequenceEqual(File.ReadAllBytes(cs))}");
File.WriteAllBytes(side,saved);
Console.WriteLine($"{await Adapter.Write(target,false,true)} xml preserved={saved.SequenceEqual(File.ReadAllBytes(side))} expanded equal={await Same(origin,await Adapter.Expand(Load(recovery),false))}");
var linked=File.ReadAllBytes(cs);
var normalXml=File.ReadAllText(side);
foreach(var fault in new[]{"missing","orphan","duplicate","malformed","foreign"})
{
    File.WriteAllBytes(cs,linked);
    var tree=XDocument.Parse(normalXml,LoadOptions.PreserveWhitespace);
    var member=tree.Descendants("member").Last();
    if(fault=="missing") member.Remove();
    if(fault=="duplicate") member.AddAfterSelf(new XElement(member));
    if(fault=="orphan") {
        var src=File.ReadAllText(cs);
        File.WriteAllText(cs,src[..src.LastIndexOf("    ///",StringComparison.Ordinal)]+"}\r\n",new UTF8Encoding(true));
    }
    File.WriteAllText(side,fault switch {"malformed"=>"<doc>","foreign"=>"<manual/>",_=>tree.ToString(SaveOptions.DisableFormatting)});
    var orig=File.ReadAllBytes(cs);
    var other=File.ReadAllBytes(side);
    string outcome;
    try {await Adapter.Expand(Load(recovery),false);outcome="accepted";}
    catch(Exception e) when(e is InvalidDataException or XmlException){outcome=e.Message;}
    Console.WriteLine($"{fault}: {outcome} both preserved={orig.SequenceEqual(File.ReadAllBytes(cs))&&other.SequenceEqual(File.ReadAllBytes(side))}");
}
foreach(var raw in new[]{"<summary>Unclosed", """<include file="existing.xml" path="root/*" />"""})
{
    var sandbox=Directory.CreateDirectory(Path.Combine(run,raw.Contains("include")?"external":"malformed","src")).FullName;
    string f=Path.Combine(sandbox,"Tiny.cs");
    File.WriteAllText(f,$"/// {raw}\npublic class Tiny {{}}\n");
    File.WriteAllText(Path.Combine(sandbox,"existing.xml"),"<root><summary>External</summary></root>");
    var snap=Snapshot(sandbox,"before");
    var example=Load(sandbox);
    await Observe.Run("control",example);
    Console.WriteLine("migration result="+await Adapter.Write(Docs(example).Single(),false,true));
    Diff(snap,Snapshot(sandbox,"after"),"protected input");
}

Console.WriteLine("-- SQLite, simulated aborted physical write");
var cacheDir=Init("cache");
await Store(Load(cacheDir),false,true);
var cacheInput=await Adapter.Expand(Load(cacheDir),false);
await using(var cache=await ReScribe.Core.Caching.SqliteCacheStore.OpenAsync(Path.Combine(run,"cache","db")))
{
    await Observe.Run("dry",cacheInput,cache:cache);
    Console.WriteLine($"before next run: {JsonSerializer.Serialize(await cache.GetStatsAsync())}");
    await Observe.Run("aborted",cacheInput,cache:cache);
    Console.WriteLine($"after next run: {JsonSerializer.Serialize(await cache.GetStatsAsync())}");
}

foreach(var size in new[]{10,100})
{
    var dir=Init("timing"+size);
    if(size==100)
    {
        for(int i=0;i<9;i++)
        {
            var methods=string.Join("\n",Enumerable.Range(0,9).Select(j=>$"    /// <summary>Constant {j}.</summary>\n    public static int Value{j}() => {j};"));
            File.WriteAllText(Path.Combine(dir,$"Replica{i}.cs"),$"namespace Demo;\n/// <summary>Constants.</summary>\npublic static class Replica{i}\n{{\n{methods}\n}}\n");
        }
    }
    await Store(Load(dir),false,true);
    for(int i=0;i<6;i++)
    {
        var raw=Load(dir);
        await raw.Projects.Single().GetCompilationAsync();
        var timer=Stopwatch.StartNew();
        var expanded=await Adapter.Expand(raw,false);
        double expand=timer.Elapsed.TotalMilliseconds;
        timer.Restart();
        var output=await Observe.Run("timed",expanded,timing:true);
        double analyze=timer.Elapsed.TotalMilliseconds;
        timer.Restart();
        foreach(var doc in Docs(output.Output))await Adapter.Extract(doc,false);
        double extract=timer.Elapsed.TotalMilliseconds;
        if(i>0) Console.WriteLine($"timing members={size} run={i} expand={expand:F2} analysis={analyze:F2} extract={extract:F2} ms");
    }
}
