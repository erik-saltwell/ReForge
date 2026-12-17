"""Disposable direct compiler and tooling observations. Run via run.sh."""
import json, os, shutil, subprocess, re, zipfile, hashlib
from pathlib import Path
from xml.etree import ElementTree as E
from xml.sax.saxutils import escape

work=Path("obj/study").resolve()
out=Path("evidence")
out.mkdir(exist_ok=True)
work.mkdir(exist_ok=True,parents=True)
tool=Path("bin/Debug/net11.0/Format.dll").resolve()
def command(*args,cwd=None):
    run=subprocess.run(list(map(str,args)),cwd=cwd,text=True,capture_output=True)
    if run.returncode:
        print(run.stdout[-2500:],run.stderr[-2000:],flush=True)
        run.check_returncode()
    return run.stdout
def emit(*paths):
    return [json.loads(l) for l in command("dotnet",tool,"emit",*paths).splitlines()]
def write(file,data):
    (out/file).write_text(json.dumps(data,indent=2,ensure_ascii=False)+"\n")
def source(group):
    p=work/group
    if p.exists():shutil.rmtree(p)
    p.mkdir(parents=True)
    return p

baseline=emit(Path("fixtures"))[0]
write("symbols.json",baseline)
def create(dest,strategy,parallel=False,collision=False):
    src=dest/"src"
    shutil.copytree("fixtures",src)
    if strategy=="inline":return
    docs=(dest/"api docs" if parallel else src)
    docs.mkdir(exist_ok=True)
    if collision:(docs/"PriceCalculator.rescribe.xml").write_text("<unrelated/>")
    for f in src.glob("*.cs"):
        side=docs/(f.stem+".rescribe.xml")
        if side.exists():raise FileExistsError(side)
        lines=f.read_text().splitlines(keepends=True)
        entries=[]
        for sym in [s for s in baseline["symbols"] if s["file"]==f.name and s["hasDoc"]][::-1]:
            end=sym["line"]
            start=end
            while start and lines[start-1].lstrip().startswith("///"): start-=1
            raw="\n".join(l.split("/// ",1)[1].rstrip() for l in lines[start:end])
            docid=sym["id"]
            # Frozen fixture keys generated once. A persistent key stays unchanged when the signature changes.
            key=hashlib.sha256(docid.encode()).hexdigest()[:10]
            readable=docid.split("(")[0].split(".")[-1].split("`")[0]
            if readable=="SplitEvenly": readable+="-"+("decimal-int" if "," in docid else "decimal")
            attr,val={"short":("id",key),"full":("name",docid),"local":("key",readable)}[strategy]
            extra=f' {attr}="{val}"' if attr!="name" else ""
            entries.insert(0,f'    <member{extra} name="{docid}">\n      <signature>{escape(sym["signature"])}</signature>\n      <documentation>\n'+
                           "\n".join("        "+l for l in raw.splitlines())+"\n      </documentation>\n    </member>")
            indent=lines[start].split("///")[0]
            lines[start:end]=[f"""{indent}/// <include file="{os.path.relpath(side,src)}" path="doc/members/member[@{attr}='{val}']/documentation/*" />\n"""]
        side.write_text('<doc owner="ReScribe">\n  <members>\n'+'\n'.join(entries)+'\n  </members>\n</doc>\n')
        f.write_text(''.join(lines))

calcid="M:Demo.PriceCalculator."
split=calcid+"SplitEvenly(System.Decimal,System.Int32)"
def mutation(d,case):
    f=d/"PriceCalculator.cs"
    s=f.read_text()
    first=s.index("    ///",s.index("#if"))
    end=s.index("#endif")
    start2=s.index("    ///",end)
    end2=s.index("    ///",start2+8)
    block=s[first:end]
    caller=d/"Caller.cs"
    def calls(text):return text.replace("SplitEvenly(total, 2)","Distribute(total, 2)").replace("SplitEvenly(10m, 3)","Distribute(10m, 3)")
    if case=="method":
        s=calls(s[:first]+block.replace("SplitEvenly(decimal","Distribute(decimal")+s[end:])
        caller.write_text(calls(caller.read_text()))
    if case=="parameter":s=s[:first]+re.sub(r"\bparts\b","count",block)+s[end:]
    if case=="type":s=s.replace("int parts","long parts")
    if case=="add":s=s[:end2]+"    public static decimal[] SplitEvenly(decimal total, bool manual) => [total];\n\n"+s[end2:]
    if case=="reorder":s=s[:first]+s[start2:end2]+s[end:start2]+block+s[end2:]
    if case=="move" or case=="move-dir":
        dst=d/"Other.cs"
        if case=="move-dir":
            (d/"sub").mkdir()
            dst=d/"sub/New.cs"
            dst.write_text("using System;\nnamespace Demo;\npublic partial class PriceCalculator\n{\n}\n")
        else:dst.write_text("using System;\n"+dst.read_text())
        dst.write_text(dst.read_text().rsplit("}",1)[0]+block+"}\n")
        s=s[:first]+s[end:]
    if case=="delete":s=s[:start2]+s[end2:]
    if case=="copy":s=s[:end2]+block.replace("SplitEvenly(decimal","Separate(decimal").replace("shares[0]","shares[^1]")+s[end2:]
    if case=="rename-file":f=f.rename(d/"New.cs")
    if case=="rename-pair":
        f=f.rename(d/"New.cs")
        (d/"PriceCalculator.rescribe.xml").rename(d/"New.rescribe.xml")
    if case=="duplicate-summary":
        path=d/"PriceCalculator.rescribe.xml"
        text=path.read_text()
        section=next(i for i in re.findall(r'<member .*?</member>',text,flags=re.S) if split in i)
        path.write_text(text.replace(section,section+"\n    "+section.split("<documentation>")[0]+"<documentation><summary>EXTRA</summary></documentation></member>"))
    if case=="duplicate":
        path=d/"PriceCalculator.rescribe.xml"
        text=path.read_text()
        section=next(i for i in re.findall(r'<member .*?</member>',text,flags=re.S) if split in i)
        path.write_text(text.replace(section,section+"\n    "+section.replace("VERSION_ONE","WRONG_DUPLICATE")))
    if case=="regenerate":
        tag=block.splitlines()[0]
        newtag=tag.replace(".SplitEvenly(",".Distribute(").replace("SplitEvenly-decimal-int","Distribute-decimal-int")
        s=calls(s[:first]+block.replace(tag,newtag).replace("SplitEvenly(decimal","Distribute(decimal")+s[end:])
        caller.write_text(calls(caller.read_text()))
    f.write_text(s)

def compare():
    root=source("identity")
    inputs=[]
    for strategy in ("short","full","local"):
        for case in ("baseline","method","parameter","type","add","reorder","move","move-dir","rename-file","rename-pair","delete","copy","duplicate","duplicate-summary","regenerate"):
            d=root/(strategy+"-"+case)
            create(d,strategy)
            mutation(d/"src",case)
            inputs.append(d)
    control=root/"inline-parameter"
    create(control,"inline")
    f=control/"src/PriceCalculator.cs"
    f.write_text(f.read_text().replace("int parts","int count").replace("parts <= 0","count <= 0").replace("nameof(parts)","nameof(count)").replace("/ parts","/ count").replace("[parts]","[count]").replace("* parts","* count"))
    inputs.append(control)
    matrix=[]
    for row in emit(*inputs):
        contracts={k[len(calcid):]:v["summaries"] for k,v in (row["content"] or {}).items() if k.startswith(calcid) and any(x in k for x in ("SplitEvenly","Separate","Distribute"))}
        matrix.append(dict(case=row["name"],contracts=contracts,diagnostics=row["diagnostics"]))
        print(row["name"],",".join(d["code"] for d in row["diagnostics"]),list(contracts))
    write("refactors.json",matrix)
    collision=root/"collision"
    try:create(collision,"short",collision=True)
    except FileExistsError as error:
        foreign=collision/"src/PriceCalculator.rescribe.xml"
        write("collision.json",{"refused":Path(str(error)).name,"remainingContents":foreign.read_text()})
    print("first include",[(i.name,next(l.strip() for l in (i/"src/PriceCalculator.cs").read_text().splitlines() if "include" in l and l.startswith("    "))) for i in inputs if i.name.endswith("baseline")])


def sdk(d,cmd,*args):
    return command("dotnet",cmd,"Demo.csproj","-p:NuGetAudit=false",*args,cwd=d)
def sample(data):
    return "two" if b"VERSION_TWO" in data else "one" if b"VERSION_ONE" in data else "missing"
def pack(d,label):
    location=d/"pack"/label
    sdk(d,"pack","-c","Debug","--no-build","-o",location)
    with zipfile.ZipFile(next(location.glob("*.nupkg"))) as z:
        xml=z.read("lib/net11.0/Demo.xml")
        return {"xml":sample(xml),"matchesOutput":xml==(d/"bin/Debug/net11.0/Demo.xml").read_bytes(),
                "payload":[n for n in z.namelist() if n.startswith("lib/")]}
def normalize(data):
    tree=E.fromstring(data)
    def element(e):
        return (e.tag,sorted(e.attrib.items()),(e.text or "").strip(),(e.tail or "").strip(),tuple(map(element,e)))
    return {m.get('name'):element(m) for m in tree.findall('./members/member')}
def documentation(d,mode,label):
    cfg={"metadata":[{"src":[{"files":["Demo.csproj" if mode=="project" else "bin/Debug/net11.0/Demo.dll"]}],
        "dest":"api-"+mode,"properties":{"Configuration":"Debug","TargetFramework":"net11.0","NuGetAudit":"false"}}]}
    config=d/("docfx-"+mode+".json")
    config.write_text(json.dumps(cfg))
    toolpath=Path('obj/tools/docfx').resolve()
    if not toolpath.is_file():return {"status":"tool unavailable"}
    p=subprocess.run([str(toolpath),"metadata",str(config),"--disableGitFeatures","--noRestore"],cwd=d,text=True,capture_output=True)
    (d/(mode+".log")).write_text(p.stdout+p.stderr)
    yml=d/("api-"+mode)/"Demo.PriceCalculator.yml"
    if not yml.exists():return {"status":"no yml","exit":p.returncode}
    s=yml.read_text()
    return {"exit":p.returncode,"status":sample(yml.read_bytes()),"parts":"The number of shares." in s,
            "exception":"The count is nonpositive." in s,"cref":"System.ArgumentOutOfRangeException" in s,
            "inheritdoc":"Gets the discount." in s,"agentTag":"<documentation>" in s or "<signature>" in s,
            "extract":[l.strip() for l in s.splitlines() if "VERSION_" in l or "The number of shares." in l or "The count is nonpositive." in l]}
def projects():
    root=source("tooling")
    summaries={}
    editor={}
    for kind in ["inline","adjacent","parallel"]:
        for track in ([False] if kind=="inline" else [False,True]):
            label=kind+("-tracked" if track else "")
            d=root/label
            print("Running",label,flush=True)
            create(d,"inline" if kind=="inline" else "short",parallel=kind=="parallel")
            docs=(d/"api docs" if kind=="parallel" else d/"src")
            (docs/"unrelated.xml").write_text("<unrelated/>")
            globs='<ItemGroup><AdditionalFiles Include="src/**/*.rescribe.xml;api docs/**/*.rescribe.xml" /></ItemGroup>' if track else ''
            (d/"Demo.csproj").write_text(f"""<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <GenerateDocumentationFile>true</GenerateDocumentationFile>
    <TargetFramework>net11.0</TargetFramework>
    <Nullable>enable</Nullable>
    <EnableDefaultCompileItems>false</EnableDefaultCompileItems>
    <NuGetAudit>false</NuGetAudit>
  </PropertyGroup>
  <ItemGroup><Compile Include="src/**/*.cs" /></ItemGroup>
  {globs}
</Project>""")
            trace={}
            def build(phase,*args):
                result=sdk(d,"build","-c","Debug",*args)
                (d/(phase+".log")).write_text(result)
                xml=(d/"bin/Debug/net11.0/Demo.xml").read_bytes()
                return {"build":sample(xml),"diagnostics":sorted(set(re.findall(r'warning (\w+):',result))),
                        "package":pack(d,phase)}
            trace["initial"]=build("initial")
            trace["additionalFiles"]=[item['Identity'] for item in json.loads(command("dotnet","msbuild","Demo.csproj","-getItem:AdditionalFiles",cwd=d))['Items']['AdditionalFiles']]
            xml=(d/"bin/Debug/net11.0/Demo.xml").read_bytes()
            if kind=="inline":base=normalize(xml)
            norm=normalize(xml)
            trace["members"]=len(norm)
            trace["differentMembers"]=[k for k in norm.keys()|base.keys() if norm.get(k)!=base.get(k)]
            trace["resolvedReferences"]=[x.attrib['cref'] for x in E.fromstring(xml).iter() if "cref" in x.attrib]
            trace["extraTags"]=bool(re.search(b"<(signature|documentation)>",xml))
            if not track:(out/(kind+".compiler.xml")).write_bytes(xml)
            helpArgs=["editor"] if kind=="inline" else ["change"]
            editor[label]=json.loads(command("dotnet",tool,*helpArgs,d/"src",*(["track"] if track else [])))
            editor[label+"-consumer"]=json.loads(command("dotnet",tool,"binary",d/"src",d/"bin/Debug/net11.0/Demo.dll"))
            if kind!="inline":
                f=docs/"PriceCalculator.rescribe.xml"
                f.write_text(f.read_text().replace("VERSION_ONE","VERSION_TWO"))
                trace["incremental"]=build("incremental","--no-restore")
                trace["rebuild"]=build("rebuild","--no-restore","-t:Rebuild")
            if track or kind=="inline":
                for mode in ("project","binary"):
                    trace["docfx-"+mode]=documentation(d,mode,label)
            summaries[label]=trace
            write('tooling.json',summaries)
            write('editor.json',editor)
            print(label,trace,flush=True)
    dest=out/"example"
    dest.mkdir(exist_ok=True)
    for ext in ('cs','rescribe.xml'):
        name="PriceCalculator."+ext
        shutil.copyfile(work/"identity"/"short-baseline"/"src"/name,dest/name)
if __name__=="__main__":
    compare()
    projects()
