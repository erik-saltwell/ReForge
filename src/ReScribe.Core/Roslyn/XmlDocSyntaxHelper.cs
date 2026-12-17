using System.Text;
using System.Xml;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ReScribe.Core.Roslyn;

/// <include file="XmlDocSyntaxHelper.rescribe.xml" path="doc/members/member[@id='a7564a00b8ea4815']/documentation/*" />
internal static class XmlDocSyntaxHelper
{
    /// <include file="XmlDocSyntaxHelper.rescribe.xml" path="doc/members/member[@id='0b64fe98357e44fc']/documentation/*" />
    public static SyntaxNode GetTriviaHostNode(SyntaxNode declarationNode)
    {
        if (declarationNode is VariableDeclaratorSyntax { Parent: VariableDeclarationSyntax { Parent: BaseFieldDeclarationSyntax fieldDecl } })
        {
            return fieldDecl;
        }

        return declarationNode;
    }

    /// <include file="XmlDocSyntaxHelper.rescribe.xml" path="doc/members/member[@id='18c7d4c3c68c490b']/documentation/*" />
    public static DocumentationCommentTriviaSyntax? GetDocumentationCommentTrivia(SyntaxNode declarationNode)
    {
        var host = GetTriviaHostNode(declarationNode);
        DocumentationCommentTriviaSyntax? lastDoc = null;

        foreach (var trivia in host.GetLeadingTrivia())
        {
            if (trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) ||
                trivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia))
            {
                if (trivia.GetStructure() is DocumentationCommentTriviaSyntax doc)
                {
                    lastDoc = doc;
                }
            }
        }

        return lastDoc;
    }

    /// <include file="XmlDocSyntaxHelper.rescribe.xml" path="doc/members/member[@id='f3702a065ef9405c']/documentation/*" />
    public static bool HasDocumentationComment(SyntaxNode declarationNode) =>
        GetDocumentationCommentTrivia(declarationNode) is not null;

    /// <include file="XmlDocSyntaxHelper.rescribe.xml" path="doc/members/member[@id='de6856c557be486c']/documentation/*" />
    public static bool HasTopLevelTag(DocumentationCommentTriviaSyntax doc, string tagName)
    {
        foreach (var node in doc.Content)
        {
            var name = GetTopLevelElementName(node);
            if (name is not null && name.Equals(tagName, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    /// <include file="XmlDocSyntaxHelper.rescribe.xml" path="doc/members/member[@id='3611216a222d4636']/documentation/*" />
    public static string? GetTopLevelElementName(XmlNodeSyntax node) => node switch
    {
        XmlElementSyntax elem => elem.StartTag.Name.LocalName.ValueText,
        XmlEmptyElementSyntax empty => empty.Name.LocalName.ValueText,
        _ => null
    };

    /// <include file="XmlDocSyntaxHelper.rescribe.xml" path="doc/members/member[@id='213f187368ad4ae2']/documentation/*" />
    public static string? GetAttributeValue(XmlNodeSyntax node, string attributeName)
    {
        SyntaxList<XmlAttributeSyntax> attributes = node switch
        {
            XmlElementSyntax elem => elem.StartTag.Attributes,
            XmlEmptyElementSyntax empty => empty.Attributes,
            _ => default
        };

        foreach (var attr in attributes)
        {
            if (!attr.Name.LocalName.ValueText.Equals(attributeName, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            switch (attr)
            {
                case XmlNameAttributeSyntax nameAttr:
                    return nameAttr.Identifier.Identifier.ValueText;

                case XmlTextAttributeSyntax textAttr:
                    return string.Concat(textAttr.TextTokens.Select(t => t.ValueText));

                case XmlCrefAttributeSyntax crefAttr:
                    return crefAttr.Cref.ToString();
            }
        }

        return null;
    }

    /// <include file="XmlDocSyntaxHelper.rescribe.xml" path="doc/members/member[@id='f8db0755356b4709']/documentation/*" />
    public static XmlCrefAttributeSyntax? GetCrefAttribute(XmlNodeSyntax node)
    {
        SyntaxList<XmlAttributeSyntax> attributes = node switch
        {
            XmlElementSyntax elem => elem.StartTag.Attributes,
            XmlEmptyElementSyntax empty => empty.Attributes,
            _ => default
        };

        return attributes.OfType<XmlCrefAttributeSyntax>().FirstOrDefault();
    }

    /// <include file="XmlDocSyntaxHelper.rescribe.xml" path="doc/members/member[@id='16c88e5e7aff4dce']/documentation/*" />
    public static string ExtractRawInnerXml(DocumentationCommentTriviaSyntax doc)
    {
        var fullText = doc.ToFullString();
        var isMultiLine = doc.ParentTrivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia);
        return StripDocCommentPrefixes(fullText, isMultiLine);
    }

    /// <include file="XmlDocSyntaxHelper.rescribe.xml" path="doc/members/member[@id='86a5c1695e624c91']/documentation/*" />
    public static string StripDocCommentPrefixes(string triviaText, bool isMultiLine)
    {
        var normalized = triviaText.Replace("\r\n", "\n");
        var lines = normalized.Split('\n');
        var sb = new StringBuilder(normalized.Length);

        for (var i = 0; i < lines.Length; i++)
        {
            var line = lines[i];
            if (isMultiLine)
            {
                var trimmed = line.TrimStart();
                if (i == 0 && trimmed.StartsWith("/**", StringComparison.Ordinal))
                {
                    trimmed = trimmed[3..];
                }

                if (i == lines.Length - 1)
                {
                    var closeIdx = trimmed.LastIndexOf("*/", StringComparison.Ordinal);
                    if (closeIdx >= 0)
                    {
                        trimmed = trimmed[..closeIdx];
                    }
                }

                if (trimmed.StartsWith('*'))
                {
                    trimmed = trimmed[1..];
                    if (trimmed.StartsWith(' '))
                    {
                        trimmed = trimmed[1..];
                    }
                }
                else if (i == 0 && trimmed.StartsWith(' '))
                {
                    trimmed = trimmed[1..];
                }

                sb.Append(trimmed);
            }
            else
            {
                var trimmed = line.TrimStart();
                if (trimmed.StartsWith("///", StringComparison.Ordinal))
                {
                    trimmed = trimmed[3..];
                    if (trimmed.StartsWith(' '))
                    {
                        trimmed = trimmed[1..];
                    }
                }

                sb.Append(trimmed);
            }

            if (i < lines.Length - 1)
            {
                sb.Append('\n');
            }
        }

        return sb.ToString();
    }

    /// <include file="XmlDocSyntaxHelper.rescribe.xml" path="doc/members/member[@id='802725bb8c0c43eb']/documentation/*" />
    public static bool TryParseXmlFragment(string innerXml, out XElement? wrapper, out string? errorMessage)
    {
        try
        {
            var wrapped = $"<doc>{innerXml}</doc>";
            var settings = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                IgnoreComments = false,
                IgnoreWhitespace = false
            };

            using var stringReader = new StringReader(wrapped);
            using var xmlReader = XmlReader.Create(stringReader, settings);
            var doc = XDocument.Load(xmlReader, LoadOptions.PreserveWhitespace);
            wrapper = doc.Root;
            errorMessage = null;
            return wrapper is not null;
        }
        catch (XmlException ex)
        {
            wrapper = null;
            errorMessage = ex.Message;
            return false;
        }
    }

    /// <include file="XmlDocSyntaxHelper.rescribe.xml" path="doc/members/member[@id='e69529bc2c204e0b']/documentation/*" />
    public static bool TryParseMemberXml(string memberXml, out XElement? root)
    {
        if (string.IsNullOrWhiteSpace(memberXml))
        {
            root = null;
            return false;
        }

        try
        {
            var settings = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                IgnoreComments = false,
                IgnoreWhitespace = false
            };

            using var stringReader = new StringReader(memberXml);
            using var xmlReader = XmlReader.Create(stringReader, settings);
            var doc = XDocument.Load(xmlReader, LoadOptions.PreserveWhitespace);
            root = doc.Root;
            return root is not null;
        }
        catch (XmlException)
        {
            root = null;
            return false;
        }
    }
}
