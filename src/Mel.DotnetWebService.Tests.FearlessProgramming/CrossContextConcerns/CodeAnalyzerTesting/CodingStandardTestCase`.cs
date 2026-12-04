using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.CodeAnalyzerTesting;

public record CodingStandardTestCase<TAnalyzer, TCodeFixProvider>(string TestCode, DiagnosticResult? ExpectedDiagnosticResult, string FixedCode)
	: CodingStandardTestCase(TestCode, ExpectedDiagnosticResult, FixedCode)
	where TAnalyzer: DiagnosticAnalyzer, new()
	where TCodeFixProvider: CodeFixProvider, new()
{
	public override async Task RunCodeFixTestAsync(string failingTestMessage, CancellationToken cancellationToken)
	{
		var test = new CSharpCodeFixTest<TAnalyzer, TCodeFixProvider, DefaultVerifier>
		{
			TestCode = TestCode,
			FixedCode = FixedCode
		};
		if (ExpectedDiagnosticResult.HasValue)
		{
			test.ExpectedDiagnostics.Add(ExpectedDiagnosticResult.Value);
		}
		test.TestState.AnalyzerConfigFiles.Add(("/.editorconfig", """
			root = true

			[*.cs]
			indent_style = tab
			indent_size = 4
			tab_width = 4
			"""));

		try
		{
			await test.RunAsync(cancellationToken);
		}
		catch (Exception ex)
		{
			ex.SuffixMessageWith(failingTestMessage);
			throw;
		}
	}
};
