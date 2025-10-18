using System;

namespace Forge.Core.Analyzers;

public class SemanticOptions
{
    public IList<ISemanticPass> Passes { get; } = new List<ISemanticPass>();
}
