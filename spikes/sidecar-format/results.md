# Sidecar format, identity and tooling results

**Recommendation.** Use one `*.rescribe.xml` per source file, a persistent short ID for each owned entry, and the current Roslyn documentation ID and a readable signature alongside its prose. Keep the compiler selector limited to `documentation/*`. Register the sidecars as MSBuild inputs. ReScribe needs to check ownership and uniqueness itself because valid builds can silently attach the wrong documentation.

## Format and handoff

For the [agent consumption experiment](../sidecar-consumption/spec.md), use the [source sample](evidence/example/PriceCalculator.cs) and its [complete sidecar](evidence/example/PriceCalculator.rescribe.xml). The four [fixture sources](fixtures/) extend the first spike with two documented overloads in one file and a generic method. The harness generates all sidecars under `obj/study/identity/short-baseline/src/`.

```xml
<doc owner="ReScribe">
  <members>
    <member id="4ba296f805" name="M:Demo.PriceCalculator.SplitEvenly(System.Decimal,System.Int32)">
      <signature>public static decimal[] Demo.PriceCalculator.SplitEvenly(decimal total, int parts)</signature>
      <documentation>
        <summary>Splits a total. The first share receives the remainder.</summary>
      </documentation>
    </member>
  </members>
</doc>
```

The excerpt omits additional tags and a version marker. The [Roslyn symbol output](evidence/symbols.json) preserved the overload, containing type, parameters, return type, modifiers, nullability and default argument in `public static T? Demo.PriceCalculator.Swap<T>(ref T? item, T? next = null) where T : class`. Escape the angle brackets in XML. The display string describes a symbol. It does not reproduce every declaration modifier, such as `partial`. The inherited member still contains `<inheritdoc/>` and requires its interface entry to recover the prose.

For `src/PriceCalculator.cs`, the first form is adjacent and the second uses a configurable parallel root with a space in its name.

```csharp
/// <include file="PriceCalculator.rescribe.xml" path="doc/members/member[@id='4ba296f805']/documentation/*" />
/// <include file="../api docs/PriceCalculator.rescribe.xml" path="doc/members/member[@id='4ba296f805']/documentation/*" />
```

Use only one include per declaration. Compared with the [round-trip adapter](../sidecar-round-trip/results.md), keep the ownership marker, wrapper, authored XML and current `name`. Change the filename suffix and select by persistent `id`. The short ID here is a repeatable fixture value seeded once from the initial documentation ID. Production should allocate a unique value, check collisions and retain it across renames. The experiment does not establish a production ID width or algorithm.

## Refactoring observations

The [compiler matrix](evidence/refactors.json) covers 15 independent builds per strategy plus an inline parameter-rename control. Each starts with the original files. The table distinguishes observations from proposed recovery rules. No automated repair engine was built.

| Source or XML edit | Full Roslyn ID | Short ID | Readable local key | Suggested response |
|---|---|---|---|---|
| Unchanged baseline | Correct | Correct | Correct | Include lengths were 166, 111 and 125 characters respectively for the two-argument overload, excluding indentation. |
| Rename method, retain include | Resolves | Resolves | Resolves | Refresh the sidecar name and signature. Name-derived selectors become stale if left unchanged. |
| Rename method and update only the selector | Summary missing, no warning | Resolves | Summary missing, no warning | A persistent key avoids editing two files for a rename. |
| Rename parameter | CS1572, CS1573 | Same | Same | Same as inline. Reconcile the parameter tag and review references in prose. |
| Change parameter type from int to long | Resolves | Resolves | Resolves | Refresh identity and signature. Review whether the old contract still applies. |
| Add overload without docs | CS1591 | Same | Same | Allocate a new entry. Existing overloads retained the right text. |
| Reorder overloads | Correct | Correct | Correct | Avoid ordinal keys. |
| Move member to sibling C# file | Resolves old XML | Same | Same | Relocate the uniquely owned entry and update the path. |
| Move member to a subdirectory | CS1589 | Same | Same | Recover from a unique owned match or flag ambiguity. |
| Rename only source file | Resolves old XML | Same | Same | Restore the filename convention and rewrite the path together. |
| Rename both files without updating include | CS1589 | Same | Same | Rewrite the stale path after checking ownership. |
| Delete member | Orphan, no warning | Same | Same | Retain and report unmatched entries until moves and deletion are disambiguated. |
| Copy declaration and include to a different method | Wrong contract, no warning | Same | Same | Require one owner per entry. Flag shared keys before editing either declaration. |
| Duplicate XML key with full second block | Both summaries, CS1571 | Same | Same | Reject multiple hits. The diagnostic concerns duplicate parameters. |
| Duplicate XML key with only an extra summary | Both summaries, no warning | Same | Same | Require exactly one XML match, even when compilation succeeds. |

The compiler follows the literal XPath. It never needed the selector to equal the current symbol name. A copied method assigned the remainder to the last share while receiving the original method's first-share contract. The short key reduces routine churn but cannot detect this error on its own. A [collision probe](evidence/collision.json) refused an unrelated file at the intended destination and preserved its bytes. That check came from the scratch writer.

## Tooling and build behavior

For the scratch SDK project, these were the relevant settings. Substitute the actual project-relative roots for both globs.

```xml
<PropertyGroup>
  <GenerateDocumentationFile>true</GenerateDocumentationFile>
</PropertyGroup>
<ItemGroup>
  <AdditionalFiles Include="src/**/*.rescribe.xml;api docs/**/*.rescribe.xml" />
</ItemGroup>
```

[Build and package observations](evidence/tooling.json) show exactly four tracked inputs per placement. The glob omitted `unrelated.xml`. A file deliberately using the reserved suffix would still match the glob. Check the XML owner separately before writes.

| Surface | Adjacent | Parallel |
|---|---|---|
| Compiler XML | All 11 entries matched inline | Same |
| Roslyn source Quick Info and signature help | Both overloads had distinct help and parameter descriptions | Same |
| Roslyn consumer referencing DLL with its XML | Correct summary, returns, exceptions and parameter prose | Same |
| XML-only edit, ordinary incremental build without tracking | Old summary in build and package | Same |
| XML-only edit with AdditionalFiles | Updated build and package | Same |
| Forced rebuild | Updated in both configurations | Same |
| Existing Roslyn project after XML edit | Old hover and signature help even after updating the additional document | Same |
| New Roslyn workspace after edit | Updated hover and signature help | Same |
| DocFX project and DLL inputs after rebuilding | Both rendered updated prose and inherited documentation | Same |

The [inline](evidence/inline.compiler.xml), [adjacent](evidence/adjacent.compiler.xml) and [parallel](evidence/parallel.compiler.xml) initial outputs match after parsing XML, comparing by member and trimming text boundaries. Both resolved the exception and interface references and excluded signature metadata. No alternative shape was needed.

The [editor trace](evidence/editor.json) comes from Roslyn's Quick Info service and C# invocation signature-help provider in an AdhocWorkspace. The DLL consumer supplied an XML documentation provider explicitly. Changing only the sidecar left VERSION_ONE in the existing project even when `WithAdditionalDocumentText` was applied. Fresh workspaces saw VERSION_TWO. This does not establish what Visual Studio or another editor's file watcher would do. Avoid promising live refresh.

Each local package used `dotnet pack --no-build` after the corresponding build. Its assembly XML matched the build artifact byte for byte. [DocFX HTML excerpts](evidence/html.json) cover the inline baseline and each tracked placement after rebuilding, from both project source and assembly XML. They show the current summary, parameter, exception and inherited prose. The investigation did not cover multiple target frameworks, linked files, arbitrary XML, third-party analyzers or repository-scale ID collisions.

## Reproduce

Run `bash spikes/sidecar-format/run.sh` from the repository root. Recorded environment was Linux, Python 3.14.4, .NET SDK 11.0.100, Roslyn 5.12.0.0 from the SDK's dotnet-format tools, and DocFX 2.82.0 (313077c44426d596596696a799f0d672bf347920). The script installs DocFX under the spike's ignored `obj/tools` if absent. It regenerates its own `obj/study` scratch projects and overwrites the evidence files.

[Program.cs](Program.cs) captures Roslyn symbols, compilation and editor results. [experiment.py](experiment.py) generates the mutations and runs `dotnet build`, `dotnet msbuild Demo.csproj -getItem:AdditionalFiles`, incremental `dotnet build --no-restore`, `dotnet build --no-restore -t:Rebuild`, `dotnet pack -c Debug --no-build` and `docfx metadata` for each applicable combination. [html.py](html.py) invokes `docfx build` on each metadata set. The probe uses an internal signature-help provider via reflection and may require adjustment with other SDK versions.
