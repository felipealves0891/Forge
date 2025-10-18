using System;

namespace Forge.Core.Analyzers.Diagnostics;

public class ErrorReporter : IReporter
{
    private readonly List<DiagnosticReport> _errors;

    public ErrorReporter()
    {
        _errors = new List<DiagnosticReport>();
    }

    public void Report(DiagnosticReport error)
        => _errors.Add(error);

    public IReadOnlyList<DiagnosticReport> GetErrors()
        => _errors.AsReadOnly();
}
