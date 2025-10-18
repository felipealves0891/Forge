using Forge.Core.Lexer;
using Forge.Core.Parser;
using Moq;
using Xunit;

namespace Forge.Engines.Tests
{
    public class ParserTest
    {
        [Fact]
        public void Parse_ValidGrammarAndTokens_ReturnsDerivationTree()
        {
            // Arrange
            var mockLexer = new Mock<ILexerEngine>();
            mockLexer.SetupSequence(l => l.NextToken())
                .Returns(new Token(new TokenRule("id", "identifier"), new SourceSpan()))
                .Returns(new Token(new TokenRule("+", "operator"), new SourceSpan()))
                .Returns(new Token(new TokenRule("id", "identifier"), new SourceSpan()))
                .Returns((Token?)null);

            var expr = new Symbol("Expr", false);
            var exprPrime = new Symbol("Expr'", false);
            var id = new Symbol("id", true);
            var plus = new Symbol("+", true);

            var grammar = new Grammar(expr)
                .Insert(expr, "id", id, plus, exprPrime)
                .Insert(exprPrime, "id", id);

            var parser = new Parser();

            // Act
            var result = parser.Parse(mockLexer.Object, grammar);

            // Assert
            Assert.Equal("Expr", result.Symbol.Name);
            Assert.Equal(3, result.Children.Count);
            Assert.Equal("id", result.Children[0].Symbol.Name);
            Assert.Equal("+", result.Children[1].Symbol.Name);
            Assert.Equal("Expr'", result.Children[2].Symbol.Name);
            Assert.Equal("id", result.Children[2].Children[0].Symbol.Name);
        }

        [Fact]
        public void Parse_InvalidToken_ThrowsException()
        {
            // Arrange
            var mockLexer = new Mock<ILexerEngine>();
            mockLexer.Setup(l => l.NextToken()).Returns(new Token(new TokenRule("invalid", ""), new SourceSpan()));

            var grammar = new Grammar(new Symbol("Expr", true))
                .Insert(new Symbol("Expr", true), "id", new Symbol("id", true));

            var parser = new Parser();

            // Act & Assert
            Assert.Throws<InvalidDataException>(() => parser.Parse(mockLexer.Object, grammar));
        }
    }
}
