using System;
using Forge.Core;
using Forge.Core.Ast;
using Forge.Core.Parser;

namespace Forge.Engines;

public class SyntaxTreeBuilder : ISyntaxTreeBuilder, ISyntaxTreeBuilderContext
{
    private readonly IList<ISyntaxRule> _rules;

    public SyntaxTreeBuilder()
    {
        _rules = new List<ISyntaxRule>();
    }

    public ISyntaxTreeBuilder AddRule(Func<DerivationNode, bool> matches, Func<DerivationNode, ISyntaxTreeBuilderContext, SyntaxNode> apply)
    {
        _rules.Add(new SyntaxRuleBase(matches, apply));
        return this;
    }

    public ISyntaxTreeBuilder AddRule(ISyntaxRule rule)
    {
        _rules.Add(rule);
        return this;
    }

    public SyntaxNode Build(DerivationNode node)
    {
        foreach (var rule in _rules)
        {
            if (rule.Matches(node))
            {
                return rule.Apply(node, this);
            }
        }

        throw new InvalidOperationException($"Not found rule to derivation node {node.Symbol.Name}");
    }

    public IReadOnlyList<SyntaxNode> BuildChildren(IEnumerable<DerivationNode> nodes)
    {
        return nodes.Select(Build).ToList();
    }
}
