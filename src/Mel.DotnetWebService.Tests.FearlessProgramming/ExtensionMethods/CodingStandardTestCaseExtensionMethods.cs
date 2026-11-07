using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.ExtensionMethods;

static class CodingStandardTestCaseExtensionMethods
{
	public static CSharpCodeFixTest<TAnalyzer, TCodeFixProvider, TVerifier> ToCodeFixTest<TAnalyzer, TCodeFixProvider, TVerifier>(this CrossContextConcerns.CodeAnalyzerTesting.CodingStandardTestCase testCase)
		where TAnalyzer: DiagnosticAnalyzer, new()
		where TCodeFixProvider: CodeFixProvider, new()
		where TVerifier: IVerifier, new()
	=> CrossContextConcerns.CodeAnalyzerTesting.Integration.TestInstantiation.CreateCodeFixTest<TAnalyzer, TCodeFixProvider, TVerifier>(testCase);
}
