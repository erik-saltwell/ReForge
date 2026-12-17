# Sidecar round-trip results

**Use an in-memory inline view for analysis and editing. Give the physical writer control over when edits count as saved.** Both adjacent and parallel sidecars reproduced the inline pipeline's behavior on this fixture. A wrapper around the current dry-run API alone would corrupt manual-edit statistics if writing failed.

## What worked unchanged

The [probe](Program.cs) ran the real structural check and update paths against a four-file, ten-member library. A [deterministic analyzer](Observe.cs) proposed one insertion, one replacement and one review-only conflict. No model was called. The comparison covers what ReScribe supplied to that analyzer and did with its answers. It does not measure whether a model would detect the dispute.

- The inline and expanded runs produced identical [traces](evidence/baseline.json) after replacing the scratch directory with `$SRC`. These include member IDs, structural findings, prompts, dependency entries, hashes, edit targets, update findings and final virtual text. Document IDs and paths survived expansion. Raw includes without expansion yielded only two analyzer calls against ten with expansion, and missed the conflict.
- The initial check found one missing summary (`RS2001`). Update added it to the one-argument overload and changed the two-argument method's return description. The caller's prompt already contained “Shares in allocation order.” in the same update. The disputed claim that `Validate` throws survived as `RS1001`. Checking only the caller after expanding the entire project reproduced the equivalent inline run.
- The [physical diff](evidence/adjacent.diff) shows the prose change touched only `PriceCalculator.xml`. The new summary added one include to `Other.cs` and one entry to `Other.xml`. Repeating the update changed zero bytes in either layout. Removing documentation lines and comparing the remaining bytes preserved all four sources, including the UTF-8 BOM and CRLF in `PriceCalculator.cs`, LF elsewhere, ordinary comments and directives.
- Roslyn emitted the library and XML from physical source before and after the edit. All layouts had only CS1591 for the undocumented overload before and no diagnostics after. Parsed member XML matched after ignoring formatting between elements and trimming the outside of plain summary text. Emitted bytes differed in indentation, quotes, empty tags and entity spelling. Both outputs resolved the exception and interface references to the same IDs. The authored sidecar kept `cref="IDiscount"`, `marker='keep'` and `&#38;`. Keep the authored text for editing. Compiler output loses lexical detail.
- Virtual line 31 for the conflict mapped by document and symbol to physical `PriceCalculator.cs` line 22 and `PriceCalculator.xml` line 14 in both placements. A global line offset would break as blocks change length. Record the declaration and entry spans for each expansion, and refresh them after edits. This example mapped a declaration and entry, not arbitrary nested diagnostic columns.

## Cache behavior and the one required pipeline change

Editing only the callee's XML from “allocation order” to “distribution order” produced the same trace as editing the inline text. On the callee the prompt and LLM key changed while the affirmation hash stayed stable. On the caller all three changed. On the unrelated method none changed. Keep the existing hash calculation and dependency graph.

**Failure reproduced with SQLite.** Invoke [UpdateRunner](../../src/ReScribe.Core/Pipeline/UpdateRunner.cs) with `WriteToDisk: false` and a real cache, discard the returned text, then repeat with the same inputs. The first call tracked two generated documents. The second counted both as manual changes, although no file changed. The post-edit tracking and clean-cache block runs independently of the disk-write flag.

**One workaround tried.** The second build in [run.sh](run.sh) added a callback to a disposable copy just before that block. It allowed bookkeeping only after writing and re-expanding the files to the expected virtual text. SQLite observations from the [run log](evidence/run.txt) were as follows.

| Event | Generated documents tracked | Manual changes |
|---|---:|---:|
| Aborted before persistence | 0 | 0 |
| Saved and verified | 2 | 0 |
| Repeated unchanged | 2 | 0 |
| Manually edited one XML entry | 2 | 1 |

The callback only gated bookkeeping. Even the aborted probe still reported two applied edits. In production, finalize the list of applied edits, post-write tracking and clean-cache seeding from **successfully persisted files**. The scratch callback was all-or-nothing and used a static hook for convenience. A writer that returns the successful file pairs to the runner is sufficient. Do not copy the hook into production.

## Recovery rule

For initial migration, generate the intended XML from the unmodified source, validate it, atomically replace the sidecar, verify its contents, then atomically replace the source. In the interrupted run, the original C# bytes remained intact and the sidecar held all three entries. Restarting with identical XML finished the conversion without rewriting XML and restored the original inline text on expansion. With divergent XML the probe preserved both inputs and reported a conflict.

- Resume only when the intended migration and the owned sidecar agree. An existing unrecognized file, invalid XML, duplicate ID, missing entry, or orphan after deletion requires a diagnostic. All five simulated cases preserved both files. A malformed inline comment produced RS2004. A hand-authored include and its external file stayed untouched.
- Keep migration separate from semantic edits. If the two operations are combined, new prose could be indistinguishable from a competing edit on restart. The experiment supports ordered, retryable writes for initial migration. It did not establish recovery for partially committed multi-file refactors, concurrent changes, or cancellation during a later insertion. An orphan alone does not justify deletion.

## Implementation boundary

1. **Workspace load.** Keep physical snapshots. Resolve only owned, unique include targets before collection, including dependencies outside the selected files. Rebuild the loaded target documents, syntax trees, semantic models and compilation map from the expanded solution for check. Updating only the solution would leave check reading its old trees.
2. **Analysis and editing.** Keep collection, inherited-document handling, deterministic planning, context construction, hashing, span splicing and virtual verification. Use the same expanded text for both check and update. Retain a mapping back to physical locations for reporting.
3. **Persistence.** Extract only changed entries plus new links and refreshed signatures. Run the C# verification gate on the actual source changes, validate XML ownership and uniqueness, and verify expansion against the intended text before recording success. Recheck disk snapshots before replacement. A complete XML rewrite, as used for the controlled fixture, could erase unknown metadata or concurrent edits.
4. **Simplest safe scope.** Start with expansion across the loaded project and extraction for affected files. Optimize expansion only if larger measurements warrant it. No separate XML-native analysis or general transaction framework was needed for the demonstrated cases.

## Cost and limits

Median elapsed milliseconds over five measured runs after one warm-up per size, Release, concurrency one. The larger fixture adds nine classes with nine constant methods each.

| Members | Expand | Check and update | Extract and verify |
|---:|---:|---:|---:|
| 10 | 0.82 | 10.37 | 2.06 |
| 100 | 3.70 | 22.09 | 7.77 |

Expansion includes reading XML, symbol lookup and virtual text changes. Analysis includes an extra member enumeration for trace capture. Extraction projects every document and runs the physical C# gate, excluding disk writes. Initial compilation, final emission, SQLite and model calls are outside these timings. This is a small local feasibility measurement.

[The adapter](Adapter.cs) handles this fixture's single-line `///` style, ordinary types and methods, one project, exact include spelling and a controlled wrapper. Its raw XML slicing assumes that wrapper's lexical form. It does not cover arbitrary XML, block comments, multiple frameworks, every partial ownership case, real MSBuild loading, stale signatures after refactoring, or editor behavior. The probe deliberately stops on unsupported cases. A production writer needs lossless edits and validation of unrecognized content.

## Reproduce and hand off

From the repository root with the .NET 11.0.100 SDK and the checkout's dependencies available, run the following.

```sh
bash spikes/sidecar-round-trip/run.sh
cd spikes/sidecar-round-trip
root=$(cat obj/baseline-path)
diff -u "$root/inline/baseline.json" "$root/adjacent/expanded.json"
diff -u "$root/inline/baseline.json" "$root/parallel/expanded.json"
diff -ru "$root/adjacent/snapshots/updated" "$root/adjacent/snapshots/repeat"
```

The last three comparisons were empty. The runner uses a fresh scratch directory for each invocation. `obj/commit-path` points to the instrumented comparison. The recorded run used Roslyn 5.12.0.0 and the local working tree at `2e718ea`, including pre-existing uncommitted Core changes. The original UpdateRunner.cs SHA-256 was `288f069f0deaa060548cf3b03a464d72f044259c35db6aa61d44a1ee18d55704`.

For the [format spike](../sidecar-format/spec.md), copy the [fixture sources](fixtures/) or generated `adjacent/snapshots/updated` and `parallel/snapshots/updated` into that spike's directory. The provisional shape uses `<doc owner="ReScribe">`, Roslyn member IDs and a sibling signature outside `documentation/*`. Preserve an explicit ownership signal and keep agent metadata out of compiler output. Identity across renames and independent readability of inherited contracts remain open.
