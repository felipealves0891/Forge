using System;
using Forge.Core.Ast;

namespace Forge.Core.Analyzers.Visitors;

public abstract class SyntaxVisitorBase : ISyntaxVisitor
{
    public virtual void Visit(SyntaxNode node, SemanticContext context)
    {
        foreach (var child in node.Children)
            Visit(child, context);
    }
}
