using System;

namespace Forge.Core.Parser;

public struct Symbol
{
    public Symbol(string name, bool isTerminal)
    {
        Name = name;
        Kind = isTerminal ? SymbolKind.Terminal : SymbolKind.NonTerminal;
    }

    public Symbol(string name, SymbolKind kind)
    {
        Name = name;
        Kind = kind;
    }

    public string Name { get; }
    public SymbolKind Kind { get; }
    public bool IsTerminal => Kind != SymbolKind.NonTerminal;

    public override string ToString()
    {
        if (IsTerminal)
            return $"T:{Name}";
        else
            return $"N:{Name}";
    }
}
