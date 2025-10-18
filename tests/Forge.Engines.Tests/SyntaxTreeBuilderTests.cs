using System;
using Forge.Core.Ast;
using Forge.Core.Parser;

namespace Forge.Engines.Tests;

public class SyntaxTreeBuilderTests
{
    [Fact]
    public void Build_Assertive()
    {
        //Arrange
        var left = new DerivationNode(new Symbol("number", SymbolKind.Terminal), "5");
        var plus = new DerivationNode(new Symbol("plus", SymbolKind.Terminal), "+");
        var right = new DerivationNode(new Symbol("number", SymbolKind.Terminal), "10");
        var expr = new DerivationNode(new Symbol("Expr", SymbolKind.NonTerminal));
        expr.Children.AddRange([left, plus, right]);

        //Act
        var syntax = new SyntaxTreeBuilder()
            .AddRule(x => x.Symbol.Name == "number", (node, context) => new SyntaxNode("NUMBER", node.Value, new SourceLocation(node.Span.Position, node.Span.Position + node.Span.Length)))
            .AddRule(x => x.Symbol.Name == "plus", (node, context) => new SyntaxNode("OPERATOR", node.Value, new SourceLocation(node.Span.Position, node.Span.Position + node.Span.Length)))
            .AddRule(x => x.Symbol.Name == "number", (node, context) => new SyntaxNode("NUMBER", node.Value, new SourceLocation(node.Span.Position, node.Span.Position + node.Span.Length)))
            .AddRule(x => x.Symbol.Name == "Expr", (node, context) =>
            {
                var binary = new SyntaxNode("BinaryExpression", new SourceLocation(0, 0));
                binary.Children.AddRange(context.BuildChildren(node.Children));
                return binary;
            })
            .Build(expr);

        //Assert
        Assert.Equal("BinaryExpression", syntax.Kind);
        Assert.Equal(3, syntax.Children.Count);

        Assert.Equal("NUMBER", syntax.Children[0].Kind);
        Assert.Equal("5", syntax.Children[0].Value);
        Assert.Equal("OPERATOR", syntax.Children[1].Kind);
        Assert.Equal("+", syntax.Children[1].Value);
        Assert.Equal("NUMBER", syntax.Children[2].Kind);
        Assert.Equal("10", syntax.Children[2].Value);
    }
}
