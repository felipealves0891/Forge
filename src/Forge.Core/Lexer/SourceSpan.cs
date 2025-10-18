using System;

namespace Forge.Core.Lexer;

public struct SourceSpan
{
    public SourceSpan(int position, int length)
    {
        Position = position;
        Length = length;
    }

    public int Position { get; private set; }
    public int Length { get; private set; }
}
