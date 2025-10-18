namespace Forge.Core.Ast;

public class SyntaxNode
{
    public SyntaxNode(
        string kind,
        SourceLocation location)
    {
        Kind = kind;
        Value = null;
        Location = location;
        Children = new List<SyntaxNode>();
    }

    public SyntaxNode(
        string kind,
        string value,
        SourceLocation location)
    {
        Kind = kind;
        Value = value;
        Location = location;
        Children = new List<SyntaxNode>();
    }

    public string Kind { get; }
    public string? Value { get; }
    public SourceLocation Location { get; }
    public List<SyntaxNode> Children { get; }
}
