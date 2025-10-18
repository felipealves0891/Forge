using System;
using Forge.Core.Ast;

namespace Forge.Core.Analyzers;

public interface ISemanticAnalyzer
{
    SemanticModel Analyze(SyntaxNode ast, SemanticOptions options);
}
