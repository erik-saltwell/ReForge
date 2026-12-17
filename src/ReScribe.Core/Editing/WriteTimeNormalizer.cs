using System.Text;
using System.Text.RegularExpressions;
using ReScribe.Core.Models;

namespace ReScribe.Core.Editing;

/// <include file="WriteTimeNormalizer.rescribe.xml" path="doc/members/member[@id='01db174cdf29422a']/documentation/*" />
public static partial class WriteTimeNormalizer
{
    /// <include file="WriteTimeNormalizer.rescribe.xml" path="doc/members/member[@id='76dfcc89e48a4b58']/documentation/*" />
    public static string SanitizeInnerXml(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return string.Empty;
        }

        var normalized = raw.Replace("\r\n", "\n").Replace("\r", "\n").Trim();

        // Strip enclosing markdown code fences (e.g. ```xml ... ``` or ``` ... ```).
        normalized = StripEnclosingCodeFences(normalized);

        // Process line-by-line while preserving whitespace verbatim inside <code>...</code> blocks.
        var rawLines = normalized.Split('\n');
        var cleanedLines = new List<string>(rawLines.Length);
        var inCodeBlock = false;

        foreach (var rawLine in rawLines)
        {
            var line = rawLine;

            // Strip leaked leading `///` prefix (and at most one space after it).
            var trimmedStart = line.TrimStart(' ', '\t');
            if (trimmedStart.StartsWith("///", StringComparison.Ordinal))
            {
                var afterSlashes = trimmedStart[3..];
                if (afterSlashes.StartsWith(' '))
                {
                    afterSlashes = afterSlashes[1..];
                }

                line = afterSlashes;
            }

            if (inCodeBlock)
            {
                // Preserve leading/internal indentation verbatim inside <code>; trim only trailing \r.
                cleanedLines.Add(line.TrimEnd('\r'));
                if (ContainsClosingCodeTag(line))
                {
                    inCodeBlock = false;
                }
            }
            else
            {
                var opensCode = ContainsOpeningCodeTag(line);
                var closesCode = ContainsClosingCodeTag(line);
                if (opensCode && !closesCode)
                {
                    inCodeBlock = true;
                }

                var trimmedEnd = line.TrimEnd(' ', '\t');
                cleanedLines.Add(NormalizeEmptyInlineTags(trimmedEnd));
            }
        }

        // Trim leading/trailing empty lines.
        while (cleanedLines.Count > 0 && string.IsNullOrWhiteSpace(cleanedLines[0]))
        {
            cleanedLines.RemoveAt(0);
        }

        while (cleanedLines.Count > 0 && string.IsNullOrWhiteSpace(cleanedLines[^1]))
        {
            cleanedLines.RemoveAt(cleanedLines.Count - 1);
        }

        return string.Join("\n", cleanedLines);
    }

    /// <include file="WriteTimeNormalizer.rescribe.xml" path="doc/members/member[@id='d320993ae0004a13']/documentation/*" />
    public static string FormatSectionLines(
        DocSection section,
        string? targetName,
        string rawContent,
        string indent,
        string docPrefix,
        string eol)
    {
        var tag = DocSectionMatrix.ToSelectorName(section);
        var inner = SanitizeInnerXml(rawContent);
        inner = UnwrapOuterTagIfPresent(inner, tag);

        var openTag = BuildOpeningTag(tag, targetName);
        var closeTag = $"</{tag}>";

        if (!inner.Contains('\n') && !ContainsOpeningCodeTag(inner) &&
            openTag.Length + inner.Length + closeTag.Length <= 110)
        {
            return $"{indent}{docPrefix}{openTag}{inner}{closeTag}{eol}";
        }

        var sb = new StringBuilder();
        sb.Append(indent).Append(docPrefix).Append(openTag).Append(eol);

        var lines = inner.Split('\n');
        var inCodeBlock = false;

        foreach (var line in lines)
        {
            if (inCodeBlock)
            {
                if (line.Length == 0)
                {
                    // Intentional blank line inside doc comment -> bare `///` (no trailing space).
                    sb.Append(indent).Append("///").Append(eol);
                }
                else
                {
                    sb.Append(indent).Append(docPrefix).Append(line).Append(eol);
                }

                if (ContainsClosingCodeTag(line))
                {
                    inCodeBlock = false;
                }

                continue;
            }

            if (ContainsOpeningCodeTag(line) && !ContainsClosingCodeTag(line))
            {
                inCodeBlock = true;
            }

            var trimmed = line.Trim();
            if (trimmed.Length == 0)
            {
                sb.Append(indent).Append("///").Append(eol);
            }
            else
            {
                sb.Append(indent).Append(docPrefix).Append(trimmed).Append(eol);
            }
        }

        sb.Append(indent).Append(docPrefix).Append(closeTag).Append(eol);
        return sb.ToString();
    }

    /// <include file="WriteTimeNormalizer.rescribe.xml" path="doc/members/member[@id='ef540c6c4ea74b07']/documentation/*" />
    public static string FormatInheritDocLine(string? cref, string indent, string docPrefix, string eol)
    {
        var tag = string.IsNullOrWhiteSpace(cref)
            ? "<inheritdoc/>"
            : $"<inheritdoc cref=\"{EscapeXmlAttribute(cref)}\"/>";
        return $"{indent}{docPrefix}{tag}{eol}";
    }

    /// <include file="WriteTimeNormalizer.rescribe.xml" path="doc/members/member[@id='1bd462b3fd604fc9']/documentation/*" />
    public static string NormalizeEmptyInlineTags(string text)
    {
        if (!text.Contains("</", StringComparison.Ordinal))
        {
            return text;
        }

        return EmptySelfClosingTagRegex().Replace(text, match =>
        {
            var tagName = match.Groups[1].Value;
            var attrs = match.Groups[2].Value.TrimEnd();
            return attrs.Length == 0 ? $"<{tagName}/>" : $"<{tagName}{attrs}/>";
        });
    }

    private static string BuildOpeningTag(string tag, string? targetName)
    {
        if (string.IsNullOrWhiteSpace(targetName))
        {
            return $"<{tag}>";
        }

        if (tag.Equals("exception", StringComparison.OrdinalIgnoreCase) ||
            tag.Equals("seealso", StringComparison.OrdinalIgnoreCase))
        {
            return $"<{tag} cref=\"{EscapeXmlAttribute(targetName)}\">";
        }

        return $"<{tag} name=\"{EscapeXmlAttribute(targetName)}\">";
    }

    /// <include file="WriteTimeNormalizer.rescribe.xml" path="doc/members/member[@id='f88bb48bcd81480d']/documentation/*" />
    internal static string UnwrapOuterTagIfPresent(string text, string tag)
    {
        var trimmed = text.Trim();
        var closeTag = $"</{tag}>";
        if (!trimmed.EndsWith(closeTag, StringComparison.OrdinalIgnoreCase))
        {
            return text;
        }

        var openPattern = new Regex($@"^\s*<{Regex.Escape(tag)}(?:\s+[^>]*)?>", RegexOptions.IgnoreCase);
        var match = openPattern.Match(trimmed);
        if (match.Success)
        {
            // Enclosing `<tag ...>...</tag>`: verify there isn't a second occurrence of the same top-level tag.
            var innerStart = match.Length;
            var innerEnd = trimmed.Length - closeTag.Length;
            if (innerEnd < innerStart)
            {
                return text;
            }

            var inner = trimmed[innerStart..innerEnd];
            if (inner.Contains(closeTag, StringComparison.OrdinalIgnoreCase))
            {
                return text;
            }

            return SanitizeInnerXml(inner);
        }

        // Stray unmatched trailing `</tag>` leaked at the end of content when no opening `<tag>` exists.
        var withoutTrailing = trimmed[..^closeTag.Length];
        var anyOpenPattern = new Regex($@"<{Regex.Escape(tag)}(?:\s+[^>]*)?>", RegexOptions.IgnoreCase);
        if (!anyOpenPattern.IsMatch(withoutTrailing) &&
            !withoutTrailing.Contains(closeTag, StringComparison.OrdinalIgnoreCase))
        {
            return SanitizeInnerXml(withoutTrailing);
        }

        return text;
    }

    private static string StripEnclosingCodeFences(string text)
    {
        if (!text.StartsWith("```", StringComparison.Ordinal))
        {
            return text;
        }

        var lines = text.Split('\n');
        if (lines.Length >= 2 && lines[^1].Trim().StartsWith("```", StringComparison.Ordinal))
        {
            return string.Join("\n", lines[1..^1]);
        }

        return text;
    }

    private static bool ContainsOpeningCodeTag(string line) =>
        line.Contains("<code", StringComparison.OrdinalIgnoreCase) &&
        !line.Contains("<code/>", StringComparison.OrdinalIgnoreCase);

    private static bool ContainsClosingCodeTag(string line) =>
        line.Contains("</code>", StringComparison.OrdinalIgnoreCase);

    private static string EscapeXmlAttribute(string value) =>
        value.Replace("&", "&amp;")
             .Replace("\"", "&quot;")
             .Replace("<", "&lt;")
             .Replace(">", "&gt;");

    [GeneratedRegex(@"<(see|paramref|typeparamref|inheritdoc)(\s+[^<>]*?)?>\s*</\1>", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
    private static partial Regex EmptySelfClosingTagRegex();
}
