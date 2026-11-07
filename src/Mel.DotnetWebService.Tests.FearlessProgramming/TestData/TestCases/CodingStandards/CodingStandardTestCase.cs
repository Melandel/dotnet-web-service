namespace Mel.DotnetWebService.Tests.FearlessProgramming.TestData.TestCases.CodingStandards;

public record CodingStandardTestCase(string TestCode, DiagnosticResult? ExpectedDiagnosticResult, string FixedCode)
{
	public static CodingStandardTestCase NoDiagnosticDetectedInside(string TestCode) => new(TestCode, null, TestCode);
};

