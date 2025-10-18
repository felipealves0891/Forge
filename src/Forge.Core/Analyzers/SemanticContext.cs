using System;
using Forge.Core.Analyzers.Diagnostics;
using Forge.Core.Analyzers.Symbols;
using Forge.Core.Ast;

namespace Forge.Core.Analyzers;

public class SemanticContext
{
    public SemanticContext(
        SyntaxNode ast,
        ISymbolTable symbolTable,
        ITypeChecker typeChecker,
        IReporter errorReporter)
    {
        Ast = ast;
        SymbolTable = symbolTable;
        TypeChecker = typeChecker;
        ErrorReporter = errorReporter;
    }

    public SyntaxNode Ast { get; }
    public ISymbolTable SymbolTable { get; }
    public ITypeChecker TypeChecker { get; }
    public IReporter ErrorReporter { get; }
}
