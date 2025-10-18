using System;
using Forge.Core.Lexer;

namespace Forge.Core.Parser;

public interface IParserEngine
{
    DerivationNode Parse(ILexerEngine scanner, Grammar grammar);
    void Normalize(DerivationNode tree, Func<DerivationNode, bool> isLeftRecursion);
}
