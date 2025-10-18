using System;

namespace Forge.Core.Lexer;

public interface ILexerEngine
{
    Token? NextToken();
    IEnumerable<Token> GetTokens();
}
