using System;

namespace Forge.Core.Analyzers.Symbols;

public interface ITypeChecker
{
    bool AreCompatible(ITypeSymbol left, ITypeSymbol right);
    ITypeSymbol InferBinaryOperation(ITypeSymbol left, string op, ITypeSymbol right);
}
