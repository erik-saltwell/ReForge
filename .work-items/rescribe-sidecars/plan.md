# Sidecar documentation implementation

Use the [round-trip](../../docs/rescribe/research/sidecar-round-trip.md) and [format and consumption](../../docs/rescribe/research/sidecar-format-and-consumption.md) findings. Keep third-party includes intact and reject ambiguous ownership. Use a persistent key separate from the current symbol identity. Preserve authored inheritance and provide a reference to the inherited contract. Defer exact-name lookup.

- [x] Resolve adjacent and configurable parallel paths. Expand owned includes throughout the workspace and map findings to physical locations.
- [x] Migrate existing documentation, project generated edits back into sidecars, preserve unrelated text, guard writes and defer successful-edit bookkeeping until persistence.
- [x] Include build inputs, staged selection, agent guidance and user documentation.
- [x] Build the CLI and exercise disposable projects with migration, generation, manual XML changes, repeat runs, conflict handling, incremental compilation and both layouts. Record evidence and limitations.
- [x] Migrate existing Core and CLI documentation under the repository configuration and compare compiler output with the inline baseline.
- [x] Convert positional record references to property links and verify migration, generation and compiler diagnostics.

## Verification

Built `src/ReForge.slnx` with .NET SDK 11.0.100 with zero errors or warnings. Packed the Release CLI, installed it from a local package source and installed both versioned agent skills in a temporary directory. Initial implementation checks used disposable workspaces.

- Migrated a copy of ReScribe.Core with `rescribe update --ignore all`. The CLI processed 67 source files and 575 analysis targets. A repeat run reported no writes. Compiling the original and migrated copies with XML documentation enabled produced the same 978 member IDs. Each member's ordered top-level section names, attributes and whitespace-normalized text matched.
- Ran adjacent and parallel layouts, including a path with spaces, with a deterministic local provider. Exercised generation, safe edits, review findings, physical locations, inherited references, removal, stable IDs after rename, block comments, custom XML, external includes, and ordinary source comments. A second packaged CLI update wrote nothing. An XML-only change reached the next incremental build.
- Changed one callee's sidecar and checked only its caller file. The revised contract reached the caller's model request and the two unrelated members were cache hits. This verifies context delivery. Model comprehension and live IDE refresh were not measured.
- Confirmed that copied includes, missing entries, malformed sidecars and conflicting orphan data produce operational failures. Restoring the exact original inline comment let the writer reconnect a matching orphan without replacing the XML.
- Exercised staged XML selection and the Git hook in disposable repositories. It staged the generated companion files, blocked an unstaged XML retry and preserved partially staged work. The optional hook now requires Python 3.

## Compiler behavior and recovery

Roslyn 5.12 omits synthesized record property summaries when positional parameter tags appear only in an included file. Keeping the parameter tags in source and including their prose from XML restored the summaries. The initial documentation-enabled ReScribe.Core build reported 42 additional `CS1734` warnings for included parameter references (71 total warnings versus 29 before migration, with `CS1591` excluded in both builds). A standalone C# compiler run without ReScribe reproduced the warning for a record with an included summary. The same inline record summary and an ordinary method using the same include compiled without that warning. All three summaries appeared in the emitted XML. The CLI leaves compiler warning policies unchanged. See [compiler and editor behavior](../../docs/rescribe/README.md#compiler-and-editor-behavior).

Writes are atomic per file. An interruption between replacements can require manual reconciliation. Move the source, its links and the corresponding contracts together during refactors. Agent discovery guidance ships with the CLI. Exact-name lookup remains deferred.

## Repository migration

Ran the local CLI with `update --ignore all --no-cache --force-exclude` on ReScribe.Core and ReScribe.Cli. The [repository configuration](../../rescribe.toml) excludes ReScribe.Eval, tests, spikes and evaluation fixtures. The migration moved 538 Core and 83 CLI entries into 75 adjacent sidecars and registered the XML files as build inputs in both projects. No prose edits were requested.

Compared the working tree against a snapshot taken immediately before migration. All non-documentation C# lines matched byte for byte. All include IDs matched their adjacent entries. The compiler emitted the same 978 Core and 180 CLI members with matching section names, attributes and normalized prose. Nested tags and attributes matched after excluding paragraph wrappers. The repeat migration reported zero writes.

The normal solution build passed without warnings or errors. Enabling XML output for both projects with `CS1591` excluded produced 85 warnings versus 37 before migration. The 48 additional warnings were `CS1734`. Warning settings remain unchanged.

## Positional record property links

ReScribe now converts an included `paramref` to a `see` link when the matching property is declared by the positional record parameter. It uses the same conversion for migration, existing sidecars and generated documentation, and hashes the normalized documentation for subsequent runs.

The repository update changed 29 references across 14 records in 12 sidecars. The documentation build returned to the exact pre-migration set of 37 warnings with `CS1591` excluded. All 1,158 member IDs and their prose remained intact. All 77 emitted occurrences resolved to the intended property. The standard solution build passed with zero warnings or errors, and a second update across 79 files wrote nothing.

In disposable projects, direct CLI runs exercised generic records, record structs, escaped identifiers, parameter prose and a local generation stub. The generated contract was a cache hit on the next run. Ordinary methods, non-record primary constructors, explicit properties, unresolved names, comments and CDATA retained their original references.
