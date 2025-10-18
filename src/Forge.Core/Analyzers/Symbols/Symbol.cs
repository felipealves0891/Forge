using System;
using Forge.Core.Ast;

namespace Forge.Core.Analyzers.Symbols;

public class Symbol
{
    public Symbol(
        string identifier,
        ITypeSymbol type,
        ICategorySymbol category,
        bool immutable,
        Guid contextId,
        SourceLocation location)
    {
        Identifier = identifier;
        Type = type;
        Category = category;
        Location = location;
        ContextId = contextId;
        Immutable = immutable;
    }

    public string Identifier { get; }
    public ITypeSymbol Type { get; }
    public ICategorySymbol Category { get; }
    public SourceLocation Location { get; }
    public bool Immutable { get; } = true;

    public Guid ContextId { get; }
    public List<Symbol> Dependences { get; } = new();
}
