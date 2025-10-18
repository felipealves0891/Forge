using System;
using System.Collections.Concurrent;
using Forge.Core.Analyzers.Symbols;
using Forge.Core.Ast;

namespace Forge.Engines.Semantics;

public class DefaultSymbolTable : ISymbolTable
{
    private readonly ConcurrentDictionary<Guid, Guid> _relationshipBetweenScopes;
    private readonly ConcurrentDictionary<Guid, ConcurrentDictionary<string, Symbol>> _scopes;
    private readonly Guid _globalScopeId;
    private Guid _currentScopeId;

    public DefaultSymbolTable()
    {
        _globalScopeId = Guid.NewGuid();
        _currentScopeId = _globalScopeId;
        _relationshipBetweenScopes = new ConcurrentDictionary<Guid, Guid>();
        _scopes = new ConcurrentDictionary<Guid, ConcurrentDictionary<string, Symbol>>();
        _scopes[_currentScopeId] = new();
    }

    private ConcurrentDictionary<string, Symbol> CurrentScope
        => _scopes.TryGetValue(_currentScopeId, out var temp) ? temp : new();

    public Guid CurrentScopedId
        => _currentScopeId;

    public IDisposable EnterScope()
    {
        var newScopeId = Guid.NewGuid();
        _relationshipBetweenScopes[newScopeId] = _currentScopeId;
        _currentScopeId = newScopeId;
        _scopes[_currentScopeId] = new();
        return new ExiterScope(ExitScope);
    }

    public void ExitScope()
    {
        var parent = _relationshipBetweenScopes[_currentScopeId];
        _currentScopeId = parent;
    }

    public bool Declare(Symbol symbol)
    { 
        var current = CurrentScope;
        if (current.ContainsKey(symbol.Identifier)) return false;
        current[symbol.Identifier] = symbol;
        return true;
    }
    
    public bool DeclareImmutable(
        string identifier,
        ITypeSymbol type,
        ICategorySymbol category,
        SourceLocation location)
    {
        var symbol = new Symbol(identifier, type, category, true, _currentScopeId, location);
        return Declare(symbol);
    }
    
    public bool Declare(
        string identifier,
        ITypeSymbol type,
        ICategorySymbol category,
        SourceLocation location)
    {
        var symbol = new Symbol(identifier, type, category, false, _currentScopeId, location);
        return Declare(symbol);
    }

    public Symbol? Resolve(string name)
    {
        Guid scopeId = _currentScopeId;

        while (scopeId != _globalScopeId)
        {
            var symbol = ResolveScope(name, scopeId);
            if (symbol is not null)
                return symbol;
            scopeId = _relationshipBetweenScopes[scopeId];
        }

        return ResolveScope(name, scopeId);
    }

    private Symbol? ResolveScope(string name, Guid scopeId)
    {
        var scope = _scopes[scopeId];
        if (scope.TryGetValue(name, out var symbol))
            return symbol;

        return null;
    }

    private class ExiterScope : IDisposable
    {
        private readonly Action _action;
        private bool _disposed;

        public ExiterScope(Action action)
        {
            _action = action;
            _disposed = false;
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _action();
        }
    }
}
