using System;

namespace Forge.Engines.Tests;

public class ScannerTest
{
    [Fact]
    public void NextToken_Expression_Assertive()
    {
        //Arrange
        string[] expected = ["number:15", "plus:+", "number:2", "mul:*", "number:130"];
        var code = "15+2*130";

        //Act
        var scanner = new Scanner(code)
            .AddRule("number", "[\\d]*")
            .AddRule("plus", "[+]")
            .AddRule("mul", "[*]");

        var tokens = scanner.GetTokens().ToArray();

        //Assert
        Assert.NotEmpty(tokens);
        Assert.Equal(5, tokens.Length);

        var types = tokens.Select(x => $"{x.Type}:{x.Value}").ToArray();
        Assert.True(expected.SequenceEqual(types));
    }

    [Fact]
    public void NextToken_IgnoreSpaces_Assertive()
    {
        //Arrange
        string[] expected = ["number:15", "plus:+", "number:2", "mul:*", "number:130"];
        var code = " 15 + 2 * 130 ";

        //Act
        var scanner = new Scanner(code)
            .AddRule("number", "[\\d]*")
            .AddRule("plus", "[+]")
            .AddRule("mul", "[*]")
            .AddRuleIgnored("space", "[\\s]");

        var tokens = scanner.GetTokens().ToArray();

        //Assert
        Assert.NotEmpty(tokens);
        Assert.Equal(5, tokens.Length);

        var types = tokens.Select(x => $"{x.Type}:{x.Value}").ToArray();
        Assert.True(expected.SequenceEqual(types));
    }
}
