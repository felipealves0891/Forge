using System;
using Forge.Core.Ast;

namespace Forge.Core.Analyzers.Symbols;

public interface ISymbolTable
{
    Guid CurrentScopedId { get; }
    IDisposable EnterScope();
    void ExitScope();
    Symbol? Resolve(string name);
    bool Declare(Symbol symbol);

    bool DeclareImmutable(
        string identifier,
        ITypeSymbol type,
        ICategorySymbol category,
        SourceLocation location);

    bool Declare(
        string identifier,
        ITypeSymbol type,
        ICategorySymbol category,
        SourceLocation location);

}
