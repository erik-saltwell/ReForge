#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
mkdir -p obj
export TMPDIR="$PWD/obj/tmp" NUGET_HTTP_CACHE_PATH="$PWD/obj/http" DOTNET_CLI_TELEMETRY_OPTOUT=1
mkdir -p "$TMPDIR" obj/core
# Copy only compile inputs. Build neither the CLI nor the original project.
python3 - <<'PY'
from pathlib import Path
import shutil
src=Path('../../src/ReScribe.Core')
for old in Path('obj/core').glob('**/*.cs'):
    if not {'bin','obj'}.intersection(old.relative_to('obj/core').parts): old.unlink()
for f in [*src.rglob('*.cs'),src/'ReScribe.Core.csproj']:
    if {'bin','obj'}.intersection(f.relative_to(src).parts): continue
    dest=Path('obj/core')/f.relative_to(src)
    dest.parent.mkdir(exist_ok=True,parents=True)
    shutil.copyfile(f,dest)
PY
dotnet build Probe.csproj -c Release -p:NuGetAudit=false --verbosity quiet
dotnet bin/Release/net11.0/Probe.dll
cp obj/latest obj/baseline-path
# The second build instruments only our disposable copy, after the original comparison.
python3 - <<'PY'
from pathlib import Path
p=Path("obj/core/Pipeline/UpdateRunner.cs")
s=p.read_text()
key='if (cacheStore is not null && updatedFileContents.Count > 0)'
if s.count(key)!=1: raise ValueError("Tracking block changed")
s=s.replace("public sealed class UpdateRunner\n{","public sealed class UpdateRunner\n{\n    public static Func<Solution,Task<bool>>? BeforeTracking;")
s=s.replace(key,key[:-1]+" && (BeforeTracking == null || await BeforeTracking(workingSolution)))")
p.write_text(s)
PY
dotnet build Probe.csproj -c Release --no-restore --verbosity quiet
dotnet bin/Release/net11.0/Probe.dll commit-probe
cp obj/latest obj/commit-path
