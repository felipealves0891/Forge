using System;

namespace Forge.Core.Parser;

public class Grammar
{
    private readonly Dictionary<Key, Symbol[]> _table;
    private readonly Symbol _root;

    public Grammar(Symbol root)
    {
        _table = new Dictionary<Key, Symbol[]>();
        _root = root;
    }

    public Symbol Root => _root;

    public Grammar Insert(Symbol nonTerminal, string terminal, params Symbol[] production)
    {
        _table[new Key(nonTerminal, terminal)] = production;
        return this;
    }

    public bool TryGetProduction(Symbol nonTerminal, string terminal, out Symbol[] production)
    {
        var result = _table.TryGetValue(new Key(nonTerminal, terminal), out var temp);
        production = temp ?? [];
        return result;
    }

    private struct Key
    {
        public Key(Symbol nonTerminal, string terminal)
        {
            NonTerminal = nonTerminal;
            Terminal = terminal;
        }

        public Symbol NonTerminal { get; private set; }
        public string Terminal { get; private set; }
    }
}
