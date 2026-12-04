using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.CodeAnalyzerTesting;

public abstract record CodingStandardTestCase(string TestCode, DiagnosticResult? ExpectedDiagnosticResult, string FixedCode)
{
	public abstract Task RunCodeFixTestAsync(string failingTestMessage, CancellationToken cancellationToken);

	public static CodingStandardTestCase<TAnalyzer, TCodeFixProvider> SingleDiagnosticFoundInside<TAnalyzer, TCodeFixProvider>(string testCaseDescription, string testCode, DiagnosticResult? expectedDiagnosticResult, string fixedCode)
		where TAnalyzer: DiagnosticAnalyzer, new()
		where TCodeFixProvider: CodeFixProvider, new()
	=> new(
		AppendTestCaseDescriptionFooterToSourcecode(testCode, testCaseDescription),
		expectedDiagnosticResult,
		AppendTestCaseDescriptionFooterToSourcecode(fixedCode, testCaseDescription));

	public static CodingStandardTestCase<TAnalyzer, TCodeFixProvider> NoDiagnosticFoundInside<TAnalyzer, TCodeFixProvider>(string testCaseDescription, string testCode)
		where TAnalyzer: DiagnosticAnalyzer, new()
		where TCodeFixProvider: CodeFixProvider, new()
	{
		var code = AppendTestCaseDescriptionFooterToSourcecode(testCode, testCaseDescription);
		return new(code, null, code);
	}

	static string AppendTestCaseDescriptionFooterToSourcecode(string sourceCode, string testCaseDescription)
	=> $"{sourceCode}{Environment.NewLine}{Environment.NewLine}/** ☝️ [Test case description] {testCaseDescription} ☝️ **/{Environment.NewLine}{Environment.NewLine}";
}

