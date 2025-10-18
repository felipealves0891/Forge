using Forge.Core;
using Forge.Core.Lexer;

namespace Forge.Engines;

public class Scanner : ILexerEngine
{
    private readonly IList<TokenRule> _rules;
    private readonly string _source;
    private int _pos;

    public Scanner(string source)
    {
        _source = source;
        _rules = new List<TokenRule>();
        _pos = 0;
    }

    public Scanner(string source, IEnumerable<TokenRule> rules)
    {
        _source = source;
        _rules = rules.ToList();
        _pos = 0;
    }

    public Scanner AddRule(TokenRule token)
    {
        _rules.Add(token);
        return this;
    }

    public Scanner AddRule(string name, string pattern)
    {
        _rules.Add(new TokenRule(name, pattern, false));
        return this;
    }

    public Scanner AddRuleIgnored(string name, string pattern)
    {
        _rules.Add(new TokenRule(name, pattern, true));
        return this;
    }

    public Token? NextToken()
    {
        if (_pos >= _source.Length)
            return null;

        foreach (var rule in _rules)
        {
            var match = rule.Pattern.Match(_source, _pos);
            if (match.Success && match.Index == _pos && match.Length > 0)
            {
                _pos += match.Length;
                if (rule.Ignore)
                    return NextToken();

                var span = new SourceSpan(match.Index, match.Length);
                return new Token(rule, span, match.Value);
            }
        }

        throw new InvalidOperationException($"Token invalido na posição {_pos}");
    }

    public IEnumerable<Token> GetTokens()
    {
        Token? token;
        while ((token = NextToken()) != null)
        {
            if (token is null)
                break;

            yield return token.Value;
        }
    }
}
