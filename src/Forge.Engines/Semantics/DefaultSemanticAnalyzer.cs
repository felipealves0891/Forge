using Forge.Core.Analyzers;
using Forge.Core.Analyzers.Diagnostics;
using Forge.Core.Analyzers.Symbols;
using Forge.Core.Ast;

namespace Forge.Engines.Semantics;

public class DefaultSemanticAnalyzer : ISemanticAnalyzer
{
    private readonly ITypeChecker _typeChecker;
    private readonly ISymbolTable _symbolTable;

    public DefaultSemanticAnalyzer(
        ITypeChecker typeChecker,
        ISymbolTable symbolTable)
    {
        _typeChecker = typeChecker;
        _symbolTable = symbolTable;
    }
    
    public SemanticModel Analyze(SyntaxNode ast, SemanticOptions options)
    {
        var errorReporter = new ErrorReporter();

        var context = new SemanticContext(
            ast, _symbolTable, _typeChecker, errorReporter);

        foreach (var pass in options.Passes)
            pass.Run(context);

        return new SemanticModel(
            _symbolTable,
            errorReporter
        );
    }
}
