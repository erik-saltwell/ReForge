"""Render the generated DocFX API metadata and record visible prose excerpts."""
from experiment import command, work, write, Path, json
docfx=Path("obj/tools/docfx").resolve()
observations={}
for label in ["inline","adjacent-tracked","parallel-tracked"]:
    for mode in ["project","binary"]:
        d=work/"tooling"/label
        api="api-"+mode
        dest="html-"+mode
        key=label+"-"+mode
        if not docfx.is_file() or not (d/api/"Demo.PriceCalculator.yml").exists():
            observations[key]="DocFX metadata unavailable"
            continue
        cfg={"build":{"content":[{"files":[api+"/*.yml"]}],"dest":dest,"template":["default","modern"],"disableGitFeatures":True}}
        config=d/("docfx-"+dest+".json")
        config.write_text(json.dumps(cfg))
        (d/(dest+".log")).write_text(command(docfx,"build",config,cwd=d))
        content=(d/dest/api/"Demo.PriceCalculator.html").read_text()
        observations[key]=[l.strip() for l in content.splitlines() if any(text in l for text in
            ["VERSION_","The count is nonpositive.","The number of shares.","Gets the discount."])]
        print(key,len(observations[key]),"HTML excerpts")
write("html.json",observations)
