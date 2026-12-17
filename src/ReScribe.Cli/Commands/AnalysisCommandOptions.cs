using System.CommandLine;
using ReScribe.Core.Config;
using ReScribe.Core.Models;

namespace ReScribe.Cli.Commands;

/// <include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='74cf9077656047c9']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="CommandName"><include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='74cf9077656047c9']/documentation/param[@name='CommandName']/*" /></param>
/// <param name="Paths"><include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='74cf9077656047c9']/documentation/param[@name='Paths']/*" /></param>
/// <param name="Staged"><include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='74cf9077656047c9']/documentation/param[@name='Staged']/*" /></param>
/// <param name="ProjectPath"><include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='74cf9077656047c9']/documentation/param[@name='ProjectPath']/*" /></param>
/// <param name="ShowFiles"><include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='74cf9077656047c9']/documentation/param[@name='ShowFiles']/*" /></param>
/// <param name="ShowSettings"><include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='74cf9077656047c9']/documentation/param[@name='ShowSettings']/*" /></param>
/// <param name="NoCache"><include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='74cf9077656047c9']/documentation/param[@name='NoCache']/*" /></param>
/// <param name="Force"><include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='74cf9077656047c9']/documentation/param[@name='Force']/*" /></param>
/// <param name="Quiet"><include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='74cf9077656047c9']/documentation/param[@name='Quiet']/*" /></param>
/// <param name="Verbosity"><include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='74cf9077656047c9']/documentation/param[@name='Verbosity']/*" /></param>
/// <param name="NoProgress"><include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='74cf9077656047c9']/documentation/param[@name='NoProgress']/*" /></param>
/// <param name="Color"><include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='74cf9077656047c9']/documentation/param[@name='Color']/*" /></param>
/// <param name="ExitZero"><include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='74cf9077656047c9']/documentation/param[@name='ExitZero']/*" /></param>
/// <param name="AllowUnsafe"><include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='74cf9077656047c9']/documentation/param[@name='AllowUnsafe']/*" /></param>
/// <param name="ConfigOverrides"><include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='74cf9077656047c9']/documentation/param[@name='ConfigOverrides']/*" /></param>
public sealed record BoundAnalysisOptions(
    string CommandName,
    IReadOnlyList<string> Paths,
    bool Staged,
    string? ProjectPath,
    bool ShowFiles,
    bool ShowSettings,
    bool NoCache,
    bool Force,
    bool Quiet,
    int Verbosity,
    bool NoProgress,
    ColorMode Color,
    bool ExitZero,
    bool AllowUnsafe,
    CliConfigOverrides ConfigOverrides);

/// <include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='213d13e3a0c24641']/documentation/*" />
public sealed class AnalysisCommandOptions
{
    /// <include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='3b6a416a564f4ead']/documentation/*" />
    public Argument<string[]> Paths { get; } = new("paths")
    {
        Description = "Files, directories, projects, or solutions to process.",
        Arity = ArgumentArity.ZeroOrMore
    };

    /// <include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='10eac6101bd44c98']/documentation/*" />
    public Option<bool> Staged { get; } = new("--staged")
    {
        Description = "Process staged C# files and the owners of staged ReScribe XML sidecars."
    };

    /// <include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='ad193258d0534130']/documentation/*" />
    public Option<string?> Project { get; } = new("--project")
    {
        Description = "Explicitly specify the project providing semantic analysis context.",
        HelpName = "PATH"
    };

    /// <include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='ef23663b93384138']/documentation/*" />
    public Option<string[]> Exclude { get; } = new("--exclude")
    {
        Description = "Exclude matching files (.gitignore-style glob; repeatable).",
        HelpName = "GLOB",
        AllowMultipleArgumentsPerToken = false
    };

    /// <include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='de4d298a68a2493f']/documentation/*" />
    public Option<bool> ForceExclude { get; } = new("--force-exclude")
    {
        Description = "Apply exclusions even to explicitly supplied file paths."
    };

    /// <include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='aa4435b78adb4a6e']/documentation/*" />
    public Option<bool> ShowFiles { get; } = new("--show-files")
    {
        Description = "Display selected files without performing documentation analysis."
    };

    /// <include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='70fb31fe327f400b']/documentation/*" />
    public Option<string?> MinVisibility { get; } = new("--min-visibility")
    {
        Description = "Minimum effective member visibility (public, internal, private).",
        HelpName = "LEVEL"
    };

    /// <include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='51ea5139ebfa4728']/documentation/*" />
    public Option<string[]> Require { get; } = new("--require")
    {
        Description = "Require and maintain documentation for the given section(s).",
        HelpName = "SECTION",
        AllowMultipleArgumentsPerToken = false
    };

    /// <include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='27ecf917a7af447b']/documentation/*" />
    public Option<string[]> Optional { get; } = new("--optional")
    {
        Description = "Maintain existing documentation for the given section(s).",
        HelpName = "SECTION",
        AllowMultipleArgumentsPerToken = false
    };

    /// <include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='6632e2a519bb4004']/documentation/*" />
    public Option<string[]> Remove { get; } = new("--remove")
    {
        Description = "Prohibit and remove documentation for the given section(s).",
        HelpName = "SECTION",
        AllowMultipleArgumentsPerToken = false
    };

    /// <include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='2f9f4186c43b4ae0']/documentation/*" />
    public Option<string[]> Ignore { get; } = new("--ignore")
    {
        Description = "Leave documentation unmanaged for the given section(s).",
        HelpName = "SECTION",
        AllowMultipleArgumentsPerToken = false
    };

    /// <include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='99fac853eb004122']/documentation/*" />
    public Option<string?> Config { get; } = new("--config")
    {
        Description = "Use a specific TOML configuration file.",
        HelpName = "PATH"
    };

    /// <include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='2e152c475ba64903']/documentation/*" />
    public Option<bool> Isolated { get; } = new("--isolated")
    {
        Description = "Ignore automatically discovered configuration files."
    };

    /// <include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='401d678f72f04b5c']/documentation/*" />
    public Option<bool> ShowSettings { get; } = new("--show-settings")
    {
        Description = "Display effective configuration without performing documentation analysis."
    };

    /// <include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='c6ce051f037c48e5']/documentation/*" />
    public Option<string?> Provider { get; } = new("--provider")
    {
        Description = "Override configured LLM provider (openai, anthropic, gemini, azure-openai, openai-compatible).",
        HelpName = "NAME"
    };

    /// <include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='b832e671932a483a']/documentation/*" />
    public Option<string?> Model { get; } = new("--model")
    {
        Description = "Override configured LLM model identifier.",
        HelpName = "NAME"
    };

    /// <include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='327a2edb9a7b42a2']/documentation/*" />
    public Option<bool> NoCache { get; } = new("--no-cache")
    {
        Description = "Neither read nor write persistent cached analysis results."
    };

    /// <include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='9c055922b5624c7d']/documentation/*" />
    public Option<bool> Force { get; } = new("--force")
    {
        Description = "Force fresh analysis, updating cached results."
    };

    /// <include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='47779df01dae40ef']/documentation/*" />
    public Option<string?> CacheDir { get; } = new("--cache-dir")
    {
        Description = "Override the local cache directory.",
        HelpName = "PATH"
    };

    /// <include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='894a937c80fa4316']/documentation/*" />
    public Option<string?> OutputFormat { get; } = new("--output-format")
    {
        Description = "Output format (concise, full, json).",
        HelpName = "FORMAT"
    };

    /// <include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='b0fa323c2e954a66']/documentation/*" />
    public Option<bool> Quiet { get; } = new("-q", "--quiet")
    {
        Description = "Suppress informational output."
    };

    /// <include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='50fc7c49f7e54fd0']/documentation/*" />
    public Option<bool[]> Verbose { get; } = new("-v", "--verbose")
    {
        Description = "Increase verbosity (repeatable).",
        Arity = ArgumentArity.Zero
    };

    /// <include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='ff59f2ace70747ee']/documentation/*" />
    public Option<bool> NoProgress { get; } = new("--no-progress")
    {
        Description = "Disable progress indicators."
    };

    /// <include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='5d7e7558c9374e9a']/documentation/*" />
    public Option<string?> Color { get; } = new("--color")
    {
        Description = "Control colored output (auto, always, never).",
        HelpName = "MODE"
    };

    /// <include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='dccc7bc6d9814c19']/documentation/*" />
    public Option<bool> ExitZero { get; } = new("--exit-zero")
    {
        Description = "Do not fail on documentation findings (operational failures still exit 2)."
    };

    /// <include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='4b08db12bd5b4320']/documentation/*" />
    public Option<bool>? AllowUnsafe { get; }

    /// <include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='94e67fad6bbb4ef5']/documentation/*" />
    public AnalysisCommandOptions(bool includeUpdateOnlyOptions)
    {
        if (includeUpdateOnlyOptions)
        {
            AllowUnsafe = new Option<bool>("--allow-unsafe")
            {
                Description = "Also apply contract changes ReScribe judges appropriate."
            };
        }
    }

    /// <include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='786b91a7dda84c60']/documentation/*" />
    public void AddTo(Command command)
    {
        command.Arguments.Add(Paths);

        command.Options.Add(Project);
        command.Options.Add(Exclude);
        command.Options.Add(ForceExclude);
        command.Options.Add(ShowFiles);

        command.Options.Add(MinVisibility);
        command.Options.Add(Require);
        command.Options.Add(Optional);
        command.Options.Add(Remove);
        command.Options.Add(Ignore);

        command.Options.Add(Config);
        command.Options.Add(Isolated);
        command.Options.Add(ShowSettings);
        command.Options.Add(Provider);
        command.Options.Add(Model);

        command.Options.Add(NoCache);
        command.Options.Add(Force);
        command.Options.Add(CacheDir);
        command.Options.Add(Staged);

        command.Options.Add(OutputFormat);
        command.Options.Add(Quiet);
        command.Options.Add(Verbose);
        command.Options.Add(NoProgress);
        command.Options.Add(Color);
        command.Options.Add(ExitZero);

        if (AllowUnsafe is not null)
        {
            command.Options.Add(AllowUnsafe);
        }
    }

    /// <include file="AnalysisCommandOptions.rescribe.xml" path="doc/members/member[@id='749f408e6a764a5d']/documentation/*" />
    public BoundAnalysisOptions Bind(string commandName, ParseResult parseResult)
    {
        VisibilityLevel? minVisibility = null;
        var rawMinVis = parseResult.GetValue(MinVisibility);
        if (rawMinVis is not null)
        {
            if (!ConfigParsingHelpers.TryParseVisibility(rawMinVis, out var parsedVis))
            {
                throw new ConfigurationException(
                    $"Invalid value '{rawMinVis}' for '--min-visibility'. Expected one of: public, internal, private.");
            }

            minVisibility = parsedVis;
        }

        LlmProviderKind? provider = null;
        var rawProvider = parseResult.GetValue(Provider);
        if (rawProvider is not null)
        {
            if (!ConfigParsingHelpers.TryParseProvider(rawProvider, out var parsedProvider))
            {
                throw new ConfigurationException(
                    $"Invalid value '{rawProvider}' for '--provider'. Expected one of: openai, anthropic, gemini, azure-openai, openai-compatible.");
            }

            provider = parsedProvider;
        }

        var rawModel = parseResult.GetValue(Model);
        if (rawModel is not null && string.IsNullOrWhiteSpace(rawModel))
        {
            throw new ConfigurationException("Option '--model' must be a non-empty string.");
        }

        OutputFormat? outputFormat = null;
        var rawOutputFormat = parseResult.GetValue(OutputFormat);
        if (rawOutputFormat is not null)
        {
            if (!ConfigParsingHelpers.TryParseOutputFormat(rawOutputFormat, out var parsedFormat))
            {
                throw new ConfigurationException(
                    $"Invalid value '{rawOutputFormat}' for '--output-format'. Expected one of: concise, full, json.");
            }

            outputFormat = parsedFormat;
        }

        var color = ColorMode.Auto;
        var rawColor = parseResult.GetValue(Color);
        if (rawColor is not null)
        {
            if (!ConfigParsingHelpers.TryParseColorMode(rawColor, out var parsedColor))
            {
                throw new ConfigurationException(
                    $"Invalid value '{rawColor}' for '--color'. Expected one of: auto, always, never.");
            }

            color = parsedColor;
        }

        var overrides = new CliConfigOverrides(
            ConfigPath: parseResult.GetValue(Config),
            Isolated: parseResult.GetValue(Isolated),
            MinVisibility: minVisibility,
            RequireSelectors: parseResult.GetValue(Require),
            OptionalSelectors: parseResult.GetValue(Optional),
            RemoveSelectors: parseResult.GetValue(Remove),
            IgnoreSelectors: parseResult.GetValue(Ignore),
            ExcludePatterns: parseResult.GetValue(Exclude),
            ForceExclude: parseResult.GetValue(ForceExclude),
            Provider: provider,
            Model: rawModel,
            OutputFormat: outputFormat,
            CacheDir: parseResult.GetValue(CacheDir));

        var verbosity = parseResult.GetResult(Verbose)?.IdentifierTokenCount ?? 0;
        var paths = parseResult.GetValue(Paths) ?? [];
        var staged = parseResult.GetValue(Staged);
        if (staged && paths.Length > 0)
        {
            throw new ConfigurationException("Option '--staged' cannot be combined with explicit path arguments.");
        }

        return new BoundAnalysisOptions(
            CommandName: commandName,
            Paths: paths,
            Staged: staged,
            ProjectPath: parseResult.GetValue(Project),
            ShowFiles: parseResult.GetValue(ShowFiles),
            ShowSettings: parseResult.GetValue(ShowSettings),
            NoCache: parseResult.GetValue(NoCache),
            Force: parseResult.GetValue(Force),
            Quiet: parseResult.GetValue(Quiet),
            Verbosity: verbosity,
            NoProgress: parseResult.GetValue(NoProgress),
            Color: color,
            ExitZero: parseResult.GetValue(ExitZero),
            AllowUnsafe: AllowUnsafe is not null && parseResult.GetValue(AllowUnsafe),
            ConfigOverrides: overrides);
    }
}
