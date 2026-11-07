using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.CodeAnalyzerTesting;

static partial class Integration
{
	public static class TestInstantiation
	{
		public static CSharpCodeFixTest<TAnalyzer, TCodeFixProvider, TVerifier> CreateCodeFixTest<TAnalyzer, TCodeFixProvider, TVerifier>(CodingStandardTestCase testCase)
			where TAnalyzer: DiagnosticAnalyzer, new()
			where TCodeFixProvider: CodeFixProvider, new()
			where TVerifier: IVerifier, new()
		{
			var test = new CSharpCodeFixTest<TAnalyzer, TCodeFixProvider, TVerifier>
			{
				TestCode = testCase.TestCode,
				FixedCode = testCase.FixedCode
			};
			if (testCase.ExpectedDiagnosticResult.HasValue)
			{
				test.ExpectedDiagnostics.Add(testCase.ExpectedDiagnosticResult.Value);
			}
			return test;
		}
	}
}
