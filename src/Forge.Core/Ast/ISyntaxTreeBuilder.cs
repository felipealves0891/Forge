using System;
using Forge.Core.Parser;

namespace Forge.Core.Ast;

public interface ISyntaxTreeBuilder
{
    ISyntaxTreeBuilder AddRule(ISyntaxRule rule);
    ISyntaxTreeBuilder AddRule(Func<DerivationNode, bool> matches, Func<DerivationNode, ISyntaxTreeBuilderContext, SyntaxNode> apply);
    SyntaxNode Build(DerivationNode node);
}
