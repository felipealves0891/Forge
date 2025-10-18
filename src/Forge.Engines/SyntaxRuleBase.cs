using Forge.Core.Ast;
using Forge.Core.Parser;

namespace Forge.Engines;

public class SyntaxRuleBase : ISyntaxRule
{
    private readonly Func<DerivationNode, bool> _matches;
    private readonly Func<DerivationNode, ISyntaxTreeBuilderContext, SyntaxNode> _apply;

    public SyntaxRuleBase(Func<DerivationNode, bool> matches, Func<DerivationNode, ISyntaxTreeBuilderContext, SyntaxNode> apply)
    {
        _matches = matches;
        _apply = apply;
    }

    public bool Matches(DerivationNode node)
        =>_matches(node);
        
    public SyntaxNode Apply(DerivationNode node, ISyntaxTreeBuilderContext context)
        => _apply(node, context);
}
