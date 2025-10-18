using Forge.Core.Parser;

namespace Forge.Core.Ast;

public interface ISyntaxRule
{
    bool Matches(DerivationNode node);
    SyntaxNode Apply(DerivationNode node, ISyntaxTreeBuilderContext context);
}
