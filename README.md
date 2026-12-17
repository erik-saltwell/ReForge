# ReForge

AI-powered tools for inside-out software development: automate the supporting work while humans lead the construction of enduring software.

Building software develops **traction**—the predictive understanding that lets developers anticipate the consequences of changes, assess risks, and discover new possibilities. ReForge removes unproductive friction while preserving the hands-on design and implementation decisions that build that understanding.

## Tools & Skills

ReForge is a suite of CLI tools and coding-agent skills. Each tool has its own documentation, configuration, and release cadence.

| Tool / Skill | Status | Description | Install | Documentation |
| --- | --- | --- | --- | --- |
| **ReScribe** | Available | Maintains C# XML sidecars with standard compiler includes and bundled `rescribe-contracts` and `rescribe-review` agent skills. | `dotnet tool install -g ReScribe` | [ReScribe docs](docs/rescribe/README.md) |
| **Unit test CLI** | Planned | Automated unit test generation for human-led code. | — | — |
| **Spike & prototype skills** | Planned | Agent skills for targeted spikes, experiments, and throwaway prototypes. | — | — |
| **Review & diagnosis skills** | Planned | Agent skills for functional code review and failure diagnosis. | — | — |

Active guidance for preserving traction may become a future direction; v1 focuses on practical automation around human-led construction.

## Getting Started

### Prerequisites

- The [.NET 11 SDK](https://dotnet.microsoft.com/download) (or newer).
- An API key for Anthropic, OpenAI, Google Gemini, or Azure OpenAI—or a local OpenAI-compatible server such as Ollama.

### Install

Install any available CLI tool globally with the .NET CLI (or into a local `.config/dotnet-tools.json` manifest):

```sh
dotnet tool install -g ReScribe
```

If you use a coding agent (Claude Code, Cursor, Codex, or another `.agents/skills`-compatible harness), install a tool's bundled skills as well—for example:

```sh
rescribe install-skill
```

From there, follow each tool's documentation for configuration, daily workflows, CI integration, and command reference:

- [ReScribe documentation](docs/rescribe/README.md)

## Development

All .NET tools share the [src/ReForge.slnx](src/ReForge.slnx) solution. Open it in Visual Studio 2022 17.14+ or open the repository in VS Code with C# Dev Kit installed.

### Repository Layout

- `src/` — Tool libraries, CLIs, and evaluation harnesses under [src/ReForge.slnx](src/ReForge.slnx).
- `tests/` — Unit and CLI integration test projects.
- `docs/<tool>/` — Per-tool user documentation (also packed as each tool's NuGet README), specifications, and notes.
- `evals/` — Evaluation corpora and reports.

### Build & Test

Install the .NET SDK specified in [global.json](global.json), then run from the repository root:

```sh
dotnet build src/ReForge.slnx -c Release
dotnet test src/ReForge.slnx --no-build -c Release
```

Tools release independently from this repository using `<tool>-v<version>` tags (for example, `rescribe-v1.0.0`) via per-tool workflows in `.github/workflows/`. For tool-specific local packaging, evaluation, and release details, see that tool's documentation (for ReScribe, see [docs/rescribe/README.md](docs/rescribe/README.md) and [docs/rescribe/MIGRATION.md](docs/rescribe/MIGRATION.md)).

## Philosophy

Read [Inside-Out AI-Assisted Development](background/inside-out-ai-assisted-development.md) for the principles behind ReForge, including when inside-out and outside-in approaches are appropriate.

## License

ReForge is available under the [MIT License](LICENSE).
