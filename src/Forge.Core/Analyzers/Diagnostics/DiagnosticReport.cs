using System;
using Forge.Core.Ast;

namespace Forge.Core.Analyzers.Diagnostics;

public class DiagnosticReport
{
    public DiagnosticReport(string message, string code, SourceLocation location)
    {
        Message = message;
        Code = code;
        Location = location;

    }

    public string Message { get; private set; }
    public string Code { get; private set; }
    public DiagnosticLevel Level { get; private set; }
    public SourceLocation Location { get; private set; }
}
