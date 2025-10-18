using System;
using System.Text.RegularExpressions;

namespace Forge.Core.Lexer;

public struct TokenRule
{
    public TokenRule(string name, string pattern)
    {
        Name = name;
        Pattern = new Regex(pattern);
        Ignore = false;
    }

    public TokenRule(string name, string pattern, bool ignore)
    {
        Name = name;
        Pattern = new Regex(pattern);
        Ignore = ignore;
    }


    public string Name { get; private set; }
    public Regex Pattern { get; private set; }
    public bool Ignore { get; private set; }
}
