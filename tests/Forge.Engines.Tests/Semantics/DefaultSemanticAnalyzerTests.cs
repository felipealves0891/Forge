using System;
using Forge.Core.Analyzers;
using Forge.Core.Analyzers.Symbols;
using Forge.Core.Ast;
using Forge.Engines.Semantics;
using Moq;

namespace Forge.Engines.Tests.Semantics;

public class DefaultSemanticAnalyzerTests
{
    private readonly Mock<ITypeChecker> _mockedTypeChecker;
    private readonly Mock<ISymbolTable> _mockedSymbolTable;

    public DefaultSemanticAnalyzerTests()
    {
        _mockedTypeChecker = new();
        _mockedSymbolTable = new();
    }

    [Fact]
    public void Analyze_Pass()
    {
        // Arrange
        var pass1 = new Mock<ISemanticPass>();
        pass1.Setup(x => x.Run(It.IsAny<SemanticContext>()));

        var pass2 = new Mock<ISemanticPass>();
        pass2.Setup(x => x.Run(It.IsAny<SemanticContext>()));

        var node = new SyntaxNode("", new SourceLocation());
        var options = new SemanticOptions();

        options.Passes.Add(pass1.Object);
        options.Passes.Add(pass2.Object);

        // Act
        var analyzer = new DefaultSemanticAnalyzer(_mockedTypeChecker.Object, _mockedSymbolTable.Object);
        var model = analyzer.Analyze(node, options);

        // Assert
        Assert.Equal(_mockedSymbolTable.Object, model.Table);
        pass1.Verify();
        pass2.Verify();
    }
    
}
