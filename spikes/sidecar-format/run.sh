#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
source env.sh
dotnet --version
if [[ ! -f obj/tools/docfx ]]; then
  dotnet tool install docfx --tool-path "$PWD/obj/tools" --version 2.82.0 --allow-roll-forward || echo "DocFX unavailable"
fi
if [[ -f obj/tools/docfx ]]; then obj/tools/docfx --version; fi
dotnet build Format.csproj -p:NuGetAudit=false --verbosity quiet
python3 -B experiment.py
python3 -B html.py
