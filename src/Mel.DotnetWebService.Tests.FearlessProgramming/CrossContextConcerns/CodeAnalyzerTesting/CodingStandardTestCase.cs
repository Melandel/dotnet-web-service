namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.CodeAnalyzerTesting;

public record CodingStandardTestCase(string TestCode, DiagnosticResult? ExpectedDiagnosticResult, string FixedCode)
{
	public static CodingStandardTestCase NoDiagnosticDetectedInside(string TestCode) => new(TestCode, null, TestCode);
};

