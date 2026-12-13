# ReScribe in ReForge

ReScribe was imported from `https://github.com/erik-saltwell/ReScribe` at commit `42aae41719c24ae9148188668d96b07b4b14b3df`. This is a source snapshot; the original Git history remains in the ReScribe repository. Only tracked files were imported, excluding its repository-level agent instructions, work-item workflow, index, ignore file, license duplicate, and old solution. The original checkout was left intact.

## Layout

| Original location | ReForge location |
|---|---|
| `src/ReScribe.Core/` | `src/ReScribe.Core/` |
| `src/ReScribe.Cli/` | `src/ReScribe.Cli/` |
| `evals/ReScribe.Eval/` | `src/ReScribe.Eval/` |
| `tests/`, evaluation cases/results, `spikes/` | Same paths at repository root |
| Root README, specifications, architecture, product brief, and implementation plan | `docs/rescribe/` |
| `research/` | `docs/rescribe/research/` |
| `ReScribe.slnx` | Replaced by `src/ReForge.slnx` |
| CI and release workflows | `.github/workflows/rescribe-ci.yml` and `rescribe-release.yml` |

The original specifications, research, and reports are historical records. Their commands and paths may describe the pre-migration layout; use the current root README for build and installation commands. The standalone spike projects remain available outside the main solution.

The imported SDK and build defaults are at the repository root. Project references, package README location, repository metadata, CI solution path, and the workspace-loading spike's solution path were adjusted for ReForge. ReScribe's package ID, command, namespaces, and version remain unchanged. The existing core and CLI test projects are included in the main solution.

## Verification

From the repository root:

```sh
dotnet build src/ReForge.slnx -c Release
dotnet test src/ReForge.slnx --no-build -c Release
dotnet run --project src/ReScribe.Cli -c Release --no-build -- --help
dotnet run --project src/ReScribe.Eval -c Release --no-build -- --sanity-only
dotnet pack src/ReScribe.Cli -c Release --no-build -o artifacts/packages
dotnet tool install --global ReScribe --add-source ./artifacts/packages --version 1.0.0
```

If ReScribe is already installed globally, use `dotnet tool update` in place of `dotnet tool install`.

The evaluation sanity check verifies the corpus without LLM calls. Live documentation checks and model evaluations require separately configured credentials and may incur provider charges.

Migration verification on December 12, 2026:

- Release solution build succeeded with zero warnings and errors.
- All 160 core tests passed. All 20 CLI tests passed on rerun. The affirmation-lifecycle test initially failed at dead-member pruning, then passed in isolation and in the full CLI suite; no application logic was changed to address that intermittent failure. The original checkout's CLI suite also passed.
- All 28 evaluation cases passed the offline sanity check.
- `ReScribe.1.0.0.nupkg` was created with the ReScribe README, ReForge repository metadata, and bundled CLI/core assemblies. It installed into an isolated local tool directory, and its `--help` command ran successfully.
- All 330 imported tracked files were accounted for. The original checkout remained clean. Remote GitHub Actions execution, NuGet publishing, and live provider calls were not performed.

## Releases

ReScribe releases use `rescribe-v<version>` tags so other tools can have independent release versions. Before publishing from ReForge, configure the NuGet trusted publisher for the ReForge repository and `rescribe-release.yml`. Existing ReScribe repository publishing configuration does not automatically transfer. No package was published during the migration.

The root `rescribe.toml`, committed affirmations, and optional pre-commit hook were retained. The evaluation runner remains excluded from documentation checks at its new path. For a full documentation check of this repository from the root, pass the solution explicitly: `rescribe check src/ReForge.slnx`. The hook is available but is not automatically enabled. ReForge's existing work-item conventions and root MIT license continue to apply.
