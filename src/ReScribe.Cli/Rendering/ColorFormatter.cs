using ReScribe.Core.Config;
using ReScribe.Core.Models;

namespace ReScribe.Cli.Rendering;

/// <include file="ColorFormatter.rescribe.xml" path="doc/members/member[@id='de122684d6c14a28']/documentation/*" />
public sealed class ColorFormatter
{
    /// <include file="ColorFormatter.rescribe.xml" path="doc/members/member[@id='21002ec05dee421c']/documentation/*" />
    public bool Enabled { get; }

    /// <include file="ColorFormatter.rescribe.xml" path="doc/members/member[@id='4b42038c60a24835']/documentation/*" />
    public ColorFormatter(bool enabled)
    {
        Enabled = enabled;
    }

    /// <include file="ColorFormatter.rescribe.xml" path="doc/members/member[@id='dc0b2da733334f9d']/documentation/*" />
    public static ColorFormatter Create(
        ColorMode mode,
        bool isInteractiveOutput,
        IEnvironmentReader? env = null)
    {
        if (mode == ColorMode.Never)
        {
            return new ColorFormatter(false);
        }

        if (mode == ColorMode.Always)
        {
            return new ColorFormatter(true);
        }

        var noColor = (env ?? SystemEnvironmentReader.Instance).GetEnvironmentVariable("NO_COLOR");
        if (!string.IsNullOrEmpty(noColor))
        {
            return new ColorFormatter(false);
        }

        return new ColorFormatter(isInteractiveOutput);
    }

    /// <include file="ColorFormatter.rescribe.xml" path="doc/members/member[@id='6b4ea0fa82924a10']/documentation/*" />
    public string Bold(string text) => Wrap(text, "\x1b[1m");
    /// <include file="ColorFormatter.rescribe.xml" path="doc/members/member[@id='c0becfd22f0e4efc']/documentation/*" />
    public string Dim(string text) => Wrap(text, "\x1b[2m");
    /// <include file="ColorFormatter.rescribe.xml" path="doc/members/member[@id='d116ae13b44642db']/documentation/*" />
    public string Red(string text) => Wrap(text, "\x1b[31m");
    /// <include file="ColorFormatter.rescribe.xml" path="doc/members/member[@id='d7a8bc6847944f49']/documentation/*" />
    public string Yellow(string text) => Wrap(text, "\x1b[33m");
    /// <include file="ColorFormatter.rescribe.xml" path="doc/members/member[@id='18c29c244c0a466b']/documentation/*" />
    public string Cyan(string text) => Wrap(text, "\x1b[36m");
    /// <include file="ColorFormatter.rescribe.xml" path="doc/members/member[@id='2c1b94d913e24b97']/documentation/*" />
    public string Green(string text) => Wrap(text, "\x1b[32m");

    private string Wrap(string text, string code) =>
        Enabled ? $"{code}{text}\x1b[0m" : text;
}
