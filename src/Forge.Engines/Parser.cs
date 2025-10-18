using Forge.Core.Lexer;
using Forge.Core.Parser;

namespace Forge.Engines;

public class Parser : IParserEngine
{
    public void Normalize(DerivationNode node, Func<DerivationNode, bool> fixLeftRecursion)
    {
        for (int i = 0; i < node.Children.Count; i++)
        {
            var child = node.Children[i];
            Normalize(child, fixLeftRecursion);

            // critério: se o nó é artificial (tipo "Expr'" ou "Term'")
            if (fixLeftRecursion(child))
            {
                // Remove o filho e puxa seus próprios filhos
                node.Children.RemoveAt(i);
                node.Children.InsertRange(i, child.Children);
                i--; // reprocessa a posição
            }
        }
    }

    public DerivationNode Parse(ILexerEngine scanner, Grammar grammar)
    {
        var stack = new Stack<(Symbol Symbol, DerivationNode Node)>();

        var rootTree = new DerivationNode(grammar.Root);
        stack.Push((new Symbol("EOF", true), new DerivationNode(new Symbol("EOF", true))));
        stack.Push((grammar.Root, rootTree));

        var consumed = scanner.NextToken();
        while (stack.Count > 0)
        {
            var (topSymbol, topNode) = stack.Pop();
            var current = consumed ?? new Token(new TokenRule("EOF", ""), new SourceSpan());

            if (topSymbol.IsTerminal)
            {
                if (topSymbol.Name != current.Type)
                    throw new InvalidDataException($"Erro: esperado {topSymbol}, encontrado {current.Type}");

                topNode.AddValue(current.Value, current.Span);
                consumed = scanner.NextToken();
            }
            else
            {
                if (grammar.TryGetProduction(topSymbol, current.Type, out var production))
                {
                    var children = new List<DerivationNode>();

                    foreach (var symbol in production)
                        children.Add(new DerivationNode(symbol));

                    topNode.Children.AddRange(children);

                    for (int i = production.Length - 1; i >= 0; i--)
                        stack.Push((production[i], children[i]));
                }
                else
                {
                    throw new InvalidOperationException($"Erro: não há regra para ({topSymbol}, {current})");
                }
            }
        }

        return rootTree;
    }
}
