using System;

namespace Forge.Core.Analyzers.Diagnostics;

public interface IReporter
{
    void Report(DiagnosticReport error);
    IReadOnlyList<DiagnosticReport> GetErrors();
}
