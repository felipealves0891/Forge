using System;
using Forge.Core.Lexer;

namespace Forge.Core.Parser;

public struct DerivationNode
{
    public DerivationNode(Symbol symbol)
    {
        Symbol = symbol;
        Value = string.Empty;
    }

    public DerivationNode(Symbol symbol, string value)
    {
        Symbol = symbol;
        Value = value;
    }

    public Symbol Symbol { get; private set; }
    public string Value { get; private set; }
    public SourceSpan Span { get; private set; }
    public List<DerivationNode> Children { get; private set; } = new();

    public void AddValue(string value, SourceSpan span)
    {
        Value = value;
        Span = span;
    }

    public override string ToString()
    {
        if (Symbol.IsTerminal)
            return $"T:{Symbol.Name}:{Value}";
        else
            return $"N:{Symbol.Name}:{Value}";
    }
}
