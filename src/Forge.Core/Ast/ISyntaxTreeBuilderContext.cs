using System;
using Forge.Core;
using Forge.Core.Parser;

namespace Forge.Core.Ast;

public interface ISyntaxTreeBuilderContext
{
    SyntaxNode Build(DerivationNode node);
    IReadOnlyList<SyntaxNode> BuildChildren(IEnumerable<DerivationNode> nodes);
}
