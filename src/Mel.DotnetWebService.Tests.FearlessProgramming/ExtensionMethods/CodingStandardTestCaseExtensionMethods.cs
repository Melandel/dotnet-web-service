using Mel.DotnetWebService.Tests.FearlessProgramming.TestData.TestCases.CodingStandards;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.ExtensionMethods;

static class CodingStandardTestCaseExtensionMethods
{
	public static CSharpCodeFixTest<TAnalyzer, TCodeFixProvider, TVerifier> ToCodeFixTest<TAnalyzer, TCodeFixProvider, TVerifier>(this CodingStandardTestCase testCase)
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
		test.TestState.AnalyzerConfigFiles.Add(("/.editorconfig", """
            root = true

            [*.cs]
            indent_style = tab
            indent_size = 4
            tab_width = 4
            """));
		return test;
	}
}
