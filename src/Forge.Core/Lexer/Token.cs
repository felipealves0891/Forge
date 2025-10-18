using System;

namespace Forge.Core.Lexer;

public struct Token
{
    public Token(TokenRule type, SourceSpan span)
    {
        Rule = type;
        Type = type.Name;
        Span = span;
        Value = string.Empty;
    }

    public Token(TokenRule type, SourceSpan span, string value)
    {
        Rule = type;
        Type = type.Name;
        Span = span;
        Value = value;
    }

    public TokenRule Rule { get; private set; }
    public string Type { get; private set; }
    public SourceSpan Span { get; private set; }
    public string Value { get; private set; }
}
