using System;
using Forge.Core.Ast;

namespace Forge.Core.Analyzers.Visitors;

public interface ISyntaxVisitor
{
    void Visit(SyntaxNode node, SemanticContext context);
}
