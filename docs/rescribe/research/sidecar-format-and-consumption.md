# How ReScribe sidecars reach .NET tools and coding agents

Research memo · 17 December 2026 · [Sidecar work item](../../../.work-items/rescribe-sidecars/item.md)

**The .NET tooling results support moving the prose out of C# files. Reliable agent use remains an open question.** Both storage layouts produced the same normalized compiler documentation as inline comments. In the agent study, just one of 24 sessions produced a complete answer grounded in the requested contract.

The agreed direction is automatic migration to sidecars, adjacent by default with a configurable parallel directory. Source retains standard C# includes. Agents should be able to read signatures and behavioral contracts together. The design choices below are recommendations from the experiments.

## Keep the link stable when the signature changes

Use a reserved filename such as `PriceCalculator.rescribe.xml`. Give each entry a persistent ID for the include, store the current Roslyn documentation ID in `name`, and place the readable C# signature alongside the documentation. The [source example](../../../spikes/sidecar-format/evidence/example/PriceCalculator.cs) selects only the documentation children of the [matching entry](../../../spikes/sidecar-format/evidence/example/PriceCalculator.rescribe.xml).

```csharp
/// <include file="PriceCalculator.rescribe.xml" path="doc/members/member[@id='4ba296f805']/documentation/*" />
public static decimal[] SplitEvenly(decimal total, int parts)
```

All three selector strategies survived a method rename when the original include stayed intact. The difference appeared when the experiment regenerated only the selector. Both name-derived strategies silently lost the summary. Retaining the persistent ID preserved it. The ID should be assigned once and carried forward when refreshing the signature and Roslyn ID. The example’s ID length and generation algorithm remain provisional.

**A successful build can attach the wrong contract.** Copying a declaration with its include allowed two methods to share the same prose without a warning. Check that each managed link has one owner and selects exactly one entry. Preserve ambiguous data for review. A move can also break a relative path, independently of the ID. See the [refactoring evidence](../../../spikes/sidecar-format/evidence/refactors.json).

## Separate build freshness from editor freshness

The [.NET tooling study](../../../spikes/sidecar-format/results.md) exercised .NET SDK 11.0.100 and Roslyn 5.12. All 11 emitted entries matched the normalized inline baseline in both layouts. Signature metadata stayed out of the output. [DocFX rendered](../../../spikes/sidecar-format/evidence/html.json) the updated summary, parameter, exception and inherited text from both project and assembly inputs. An agent reading raw XML still has to follow `<inheritdoc/>` to another entry. How to make inherited contracts self-contained remains open.

An XML-only change left the previous summary in both incremental build output and the package made from it. Registering sidecars as `AdditionalFiles` fixed both. The [build and package observations](../../../spikes/sidecar-format/evidence/tooling.json) used these project-relative roots. Adapt them to the configured directories.

```xml
<PropertyGroup>
  <GenerateDocumentationFile>true</GenerateDocumentationFile>
</PropertyGroup>
<ItemGroup>
  <AdditionalFiles Include="src/**/*.rescribe.xml;api docs/**/*.rescribe.xml" />
</ItemGroup>
```

Roslyn showed the initial summary and parameter help for source and assembly consumers. After an XML edit, an existing workspace still returned the old summary even when given updated additional-document text. A fresh workspace saw the change. The [Roslyn observations](../../../spikes/sidecar-format/evidence/editor.json) leave live refresh in individual IDEs unverified.

## Help agents discover a contract before asking them to name it

The [agent study](../../../spikes/sidecar-consumption/results.md) used one local model, Qwen2.5 14B Instruct, with constrained read-only tools. It compared inline comments, external XML, added signatures, repository guidance, and guidance plus an exact-name lookup command. Twenty adjacent-layout sessions and four parallel follow-ups used the same two [prespecified tasks](../../../spikes/sidecar-consumption/protocol.json). Four misrouted follow-ups were excluded and rerun with the intended layout.

Eight sessions never used a tool. Only three retrieved enough information to answer fully. Their outcomes illustrate why discovery, contract interpretation and calculation need separate scrutiny.

| Session | Evidence and outcome |
|---|---|
| [Discount with signatures](../../../spikes/sidecar-consumption/traces/06-C-discount.json) | Correctly cited both endpoints and the promised exception outside the range. |
| [Discount with guidance](../../../spikes/sidecar-consumption/traces/10-D-discount.json) | Cited the exception but used the implementation’s clamping behavior as the expected result. |
| [Split with guidance](../../../spikes/sidecar-consumption/traces/15-D-split.json) | Found the correct overload and remainder rule but omitted the first recipient’s exact 3.34 share. |

In the adjacent comparison, the agent retrieved a relevant clause in three of four sessions with signatures and guidance, but none of those answers met every requirement. Across six sessions offering lookup, the agent invoked it in only two. All three calls guessed nonexistent identifiers. A separate check with valid names returned both overloads and the discount exception. The missing step was discovering a valid name.

**Start with short discovery guidance and defer the exact-name command.** A candidate instruction is to list sidecars, search a domain term, read the entire matching entry, verify the overload and flag any implementation disagreement separately. This revised instruction has yet to be evaluated. The [session observations](../../../spikes/sidecar-consumption/observations.md) do not establish a winning format, a preferred placement for agents, or results for other models.

## Implications for the first spike

The [round-trip study](sidecar-round-trip.md) supports keeping ReScribe’s in-memory analysis pipeline. Its adapter matched by Roslyn ID and assumed a different filename and XML layout. The three studies did not run as one integrated system. The remaining risks include updating identity and paths together during refactors, refreshing open editors, and helping agents find and follow contracts without absorbing an implementation defect. The writer still needs to verify physical changes before reporting applied edits or recording them in SQLite.
