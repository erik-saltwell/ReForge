# ReScribe can analyze sidecar documentation as inline comments

Research memo · 17 December 2026 · Recommendation for the [sidecar work item](../../../.work-items/rescribe-sidecars/item.md)

**Keep the existing analysis and editing pipeline.** Expand ReScribe-owned XML references in a temporary Roslyn solution before collecting members. After editing, translate the changes back to the original files. Only count edits as applied once the writer confirms what reached disk.

The [round-trip experiment](../../../spikes/sidecar-round-trip/results.md) supports this approach for both adjacent and parallel sidecars. It used .NET 11.0.100, Roslyn 5.12 and a four-file library with ten documented or documentable members. A deterministic analyzer supplied the edits and conflict. The experiment measured the inputs and outputs of ReScribe’s pipeline without calling an LLM.

## Why expand before analysis?

Under the [current V1 rules, section 5.2](../functional-specification.md), ReScribe treats an include as externally maintained documentation. With the includes left in place, the analyzer received two calls and missed a disputed contract. Expanding owned entries restored all ten calls and the conflict. An unrelated, hand-authored include stayed untouched.

The [baseline trace](../../../spikes/sidecar-round-trip/evidence/baseline.json) matched both expanded runs after normalizing scratch paths. That includes findings, prompts, dependency information, hashes, edits and final in-memory text. The most useful observations for implementation were these.

- A caller saw the callee’s revised return description during the same update. A caller-only run also matched inline behavior when the adapter expanded the whole project first. Build both check and update inputs from the expanded documents, including their syntax trees and semantic models.
- Editing only the callee’s XML changed the model cache keys for the callee and caller. An unrelated method’s key stayed stable. The existing dependency and hashing logic handled the change.
- The conflict appeared on virtual line 31, at the C# declaration on line 22 and in the XML entry on line 14. Retain a mapping for each member so a diagnostic can direct developers to both physical locations.

## What must change at save time?

The [file diff](../../../spikes/sidecar-round-trip/evidence/adjacent.diff) shows why the writer needs to distinguish two cases. Changing the return description touched only XML. Documenting an overload added an XML entry and an include in C#. Repeating either layout’s update changed zero bytes. The compiler emitted equivalent parsed documentation after whitespace normalization, but changed quoting, entity spelling and reference forms. Edit the original XML so those details survive.

The critical failure involved [UpdateRunner](../../../src/ReScribe.Core/Pipeline/UpdateRunner.cs). With SQLite enabled, `WriteToDisk: false` still recorded two generated documents. Discarding the proposed changes and running again caused both to count as manual edits.

In a disposable copy, postponing bookkeeping until the files were written and re-expanded eliminated both false positives. A later manual XML edit counted exactly once. **The workaround still reported two applied edits on abort.** The production writer should return which files actually succeeded. Use that result for applied-edit reporting, generated-document tracking and post-edit cache entries. The [execution log](../../../spikes/sidecar-round-trip/evidence/run.txt) records both runs.

## How far does safe recovery extend?

For initial migration, write and verify the owned sidecar first, then replace the inline comments with includes. The experiment interrupted migration between those operations. A retry finished safely when the XML matched the original prose. When the two versions differed, the probe preserved both and reported the conflict. Missing, duplicate, orphaned, malformed and unrelated data also survived.

Keep the initial move separate from changes to the prose. That makes an exact match meaningful on restart. The experiment leaves concurrent edits, interrupted refactors and partial success across multiple files unresolved.

## Limits and next decisions

At 100 members, median expansion took 3.70 ms and extraction with verification took 7.77 ms over five measured runs. These figures exclude disk writes, initial compilation, final emission, SQLite and model calls. They describe a small synthetic workload.

The adapter assumed conventional `///` blocks, a controlled XML structure and one project. The [format and tooling spike](../../../spikes/sidecar-format/spec.md) still needs to establish member identity across refactors, incremental build behavior and editor support. The [agent consumption spike](../../../spikes/sidecar-consumption/spec.md) must determine how reliably agents find and use the sidecars. Matching ReScribe’s own prompts cannot answer that question.
