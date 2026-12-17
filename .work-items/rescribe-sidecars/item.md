---
name: "ReScribe sidecar documentation"
status: complete
---

# ReScribe sidecar documentation

Keep C# source readable while giving agents enough information to use an API without reading its implementation. ReScribe should automatically migrate documentation prose to version-controlled XML sidecars, retain standard C# include references and maintain readable signatures alongside the contracts. Sidecars are the sole storage mode. Place them beside source files by default and allow a parallel directory through configuration. Help agents discover the documentation while preserving compatibility with .NET tools.

The [first spike’s findings](../../docs/rescribe/research/sidecar-round-trip.md) support expanding owned includes in memory. The main risk is recording proposed edits as saved before the files have been verified. The [experiment report](../../spikes/sidecar-round-trip/results.md) includes reproduction steps and limitations.

All three investigations have run. The [combined research memo](../../docs/rescribe/research/sidecar-format-and-consumption.md) connects the [format and tooling results](../../spikes/sidecar-format/results.md) with the [agent sessions](../../spikes/sidecar-consumption/results.md). The evidence favors persistent entry IDs, explicit ownership checks and tracking sidecars as MSBuild inputs. Agent discovery and interpretation were unreliable in the local study.

Implemented automatic migration, sidecar reads and writes, build inputs, staged selection and the bundled contract-discovery skill. See the [usage guide](../../docs/rescribe/README.md#working-with-sidecars) and [verification record](plan.md#verification). The packaged CLI and both layouts were exercised in disposable projects. All 978 emitted member contracts in the larger comparison retained their top-level sections and normalized prose.

Migrated the repository’s 621 Core and CLI entries to 75 adjacent XML files. The [repository migration](plan.md#repository-migration) initially added 48 compiler warnings. [Positional record property links](plan.md#positional-record-property-links) eliminated all 48 while preserving the original diagnostics.
