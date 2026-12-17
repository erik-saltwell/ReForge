# Can ReScribe keep editing inline documentation in memory?

## Decision

Can a small adapter expand ReScribe-owned includes before analysis and extract edits afterward, while keeping the existing Roslyn analysis, editing, verification and caching behavior? Identify the smallest alternative if this fails. Use a throwaway C# console experiment.

ReScribe will automatically move inline documentation into version-controlled XML sidecars. Source keeps standard C# `<include>` references. Each sidecar carries readable signatures and contracts. Adjacent placement is the default, with a configurable parallel tree. A successful migration leaves one authoritative copy of the prose. A failed migration must preserve the original contract.

## Why this might work

[UpdateRunner](../../src/ReScribe.Core/Pipeline/UpdateRunner.cs) already edits a working solution and returns updated file contents when disk writes are disabled. [XmlDocInspector](../../src/ReScribe.Core/Roslyn/XmlDocInspector.cs) reads source trivia, while [CheckRunner](../../src/ReScribe.Core/Pipeline/CheckRunner.cs) skips includes during semantic analysis. Expanding owned includes before member collection might preserve both paths. The [verification gate](../../src/ReScribe.Core/Editing/PostEditVerificationGate.cs) checks C# edits. It cannot by itself prove that a physical XML file was written correctly.

## Experiment

1. **Establish an inline baseline.** Build a tiny library with `Demo.PriceCalculator.SplitEvenly(decimal total, int parts)`, a caller in another file, an undocumented overload and a documented interface implemented with `<inheritdoc/>`. Document that the first share receives the remainder and nonpositive counts throw. Split the class across two files. Include a custom tag, `cref`, escaped text, ordinary comments and a preprocessor directive. Keep malformed XML and an unrelated, hand-authored include in separate examples.
2. **Capture the current behavior.** Run the real check and update paths on the scratch solution. Use `RunOnSolutionAsync` and `UpdateRunOptions(WriteToDisk: false)` for updates. Supply a deterministic [IMemberSemanticAnalyzer](../../src/ReScribe.Core/Pipeline/IMemberSemanticAnalyzer.cs) to request one insertion, one change and one review-only conflict. Record symbols, findings, edit targets, hashes, dependency context and final text. Keep model behavior out of this experiment.
3. **Migrate and expand.** Write a scratch copy with one sidecar per C# file. Use the [format spike](../sidecar-format/spec.md) recommendation if available. Otherwise use `<doc><members><member name="…"><signature>…</signature><documentation>…</documentation></member></members></doc>` and select only `documentation/*` by Roslyn member ID. Keep raw authored XML for editing. Compare compiler-expanded XML separately, since expansion can change references. Expand only recognized, uniquely matched entries in a Roslyn solution before collection, including dependencies outside the selected file. Preserve document IDs and real paths.
4. **Exercise the same pipeline.** Extract updates into sidecars, verify the physical source and XML, rebuild and compare with the baseline. Demonstrate that a prose edit changes only XML, a new member gains its include and a disputed claim survives. Map a finding after a multiline expansion to the actual declaration and XML entry. Check that a caller observes an earlier edit within the same run. Repeat with a parallel directory.
5. **Check repeatability.** Run again with unchanged inputs and compare file bytes, including encoding, line endings and unrelated trivia. Edit only the callee's XML. Compare cache inputs for the callee, caller and an unrelated member against the equivalent inline change. Record elapsed time for expansion and extraction separately from analysis on the small fixture and one replicated sample of roughly 100 members.
6. **Interrupt migration.** Try writing and verifying the sidecar before replacing source. Interrupt between those writes, then rerun. Also try conflicting existing XML, a missing entry and an orphan after deletion. Determine when the tool can resume safely and when it must preserve both inputs and report ambiguity. Verify that malformed or unrelated content is never silently discarded or adopted. Identify the smallest recovery mechanism the evidence supports.

## Stop condition

Stop when the comparisons establish which pipeline components can stay unchanged, how physical locations and writes are verified, and whether interrupted migration can recover without contract loss. If a failure invalidates the approach, reduce it to one reproducible example and identify the first component that would need to change. Limit investigation to one adapter, one targeted workaround and four hours. Report uncovered cases at the bound.

## Execution guardrails

Keep all files, copied inputs, build outputs, caches, notes and results under `spikes/sidecar-round-trip/`. Read or copy production sources without modifying them or repository configuration. Use only disposable code and direct execution. Do not add unit tests, call a model, or migrate the checkout. Stop at the stated condition.

## Expected output

Write `spikes/sidecar-round-trip/results.md`. Give a direct recommendation, reproduction commands, versions, before/after diffs, timing observations and a comparison of inline and expanded behavior. Distinguish observed failures from unexamined risks. List the required changes by component, the recovery rule and any simpler alternative. Point the [format spike](../sidecar-format/spec.md) to reusable **fixture data** and any constraints on the XML shape.
