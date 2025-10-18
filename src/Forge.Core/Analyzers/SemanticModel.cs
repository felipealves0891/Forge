using System;
using Forge.Core.Analyzers.Diagnostics;
using Forge.Core.Analyzers.Symbols;

namespace Forge.Core.Analyzers;

public class SemanticModel
{
    public SemanticModel(ISymbolTable table, IReporter errors)
    {
        Table = table;
        Errors = errors;
    }

    public ISymbolTable Table { get; }
    public IReporter Errors { get; }
}
