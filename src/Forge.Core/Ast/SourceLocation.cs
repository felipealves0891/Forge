using System;
using Forge.Core.Lexer;

namespace Forge.Core.Ast;

public struct SourceLocation
{
    public SourceLocation(int start, int end)
    {
        Start = start;
        End = end;
    }

    public int Start { get; private set; }
    public int End { get; private set; }
}
