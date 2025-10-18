using System;

namespace Forge.Core.Analyzers;

public interface ISemanticPass
{
    void Run(SemanticContext context);
}
