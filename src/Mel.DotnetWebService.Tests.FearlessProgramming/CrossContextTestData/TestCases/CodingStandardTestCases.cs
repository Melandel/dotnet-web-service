using Mel.DotnetWebService.CodingStandards.CRAFT0001.NoPrivateModifier;
using Mel.DotnetWebService.CodingStandards.CRAFT0002.NoPrimaryConstructor;
using Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.CodeAnalyzerTesting;
using Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.TestCasesProliferation.TestCasesAggregation;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextTestData.TestCases;

static class CodingStandardTestCases
{
	public static CodingStandardTestCase<TAnalyzer, TCodeFixProvider> SingleDiagnosticFoundInside<TAnalyzer, TCodeFixProvider>(string testCaseDescription, string testCode, DiagnosticResult? expectedDiagnosticResult, string fixedCode)
		where TAnalyzer: DiagnosticAnalyzer, new()
		where TCodeFixProvider: CodeFixProvider, new()
	=> CrossContextConcerns.CodeAnalyzerTesting.CodingStandardTestCase.SingleDiagnosticFoundInside<TAnalyzer, TCodeFixProvider>(testCaseDescription, testCode, expectedDiagnosticResult, fixedCode);

	public static CodingStandardTestCase<TAnalyzer, TCodeFixProvider> NoDiagnosticFoundInside<TAnalyzer, TCodeFixProvider>(string testCaseDescription, string testCode)
		where TAnalyzer: DiagnosticAnalyzer, new()
		where TCodeFixProvider: CodeFixProvider, new()
	=> CrossContextConcerns.CodeAnalyzerTesting.CodingStandardTestCase.NoDiagnosticFoundInside<TAnalyzer, TCodeFixProvider>(testCaseDescription, testCode);

	public static IEnumerable<TestCasesAggregation<CodingStandardTestCase>> AllTestCasesAggregatedIntoOne
	{
		get
		{
			yield return CRAFT0001_NoPrivateModifierTestCases;
			yield return CRAFT0002_NoPrimaryConstructorTestCases;
		}
	}

	static readonly TestCasesAggregation<CodingStandardTestCase> CRAFT0001_NoPrivateModifierTestCases = TestCasesAggregation<CodingStandardTestCase>.CreateFromTestCases(
	[
		SingleDiagnosticFoundInside<NoPrivateModifierAnalyzer, NoPrivateModifierCodeFixProvider>("Private field modifier", """
			class SomeClass
			{
				private readonly int _intField;
			}
			""",
			DiagnosticResult.CompilerError("CRAFT0001").WithSpan(3, 2, 3, 9), """
			class SomeClass
			{
				readonly int _intField;
			}
			"""),

		SingleDiagnosticFoundInside<NoPrivateModifierAnalyzer, NoPrivateModifierCodeFixProvider>("Private static field modifier", """
			class SomeClass
			{
				private static readonly int _intField;
			}
			""",
			DiagnosticResult.CompilerError("CRAFT0001").WithSpan(3, 2, 3, 9), """
			class SomeClass
			{
				static readonly int _intField;
			}
			"""),

		SingleDiagnosticFoundInside<NoPrivateModifierAnalyzer, NoPrivateModifierCodeFixProvider>("Private property modifier", """
			class SomeClass
			{
				private int IntProperty { get; set; }
			}
			""",
			DiagnosticResult.CompilerError("CRAFT0001").WithSpan(3, 2, 3, 9), """
			class SomeClass
			{
				int IntProperty { get; set; }
			}
			"""),

		NoDiagnosticFoundInside<NoPrivateModifierAnalyzer, NoPrivateModifierCodeFixProvider>("Private setter on public property", """
			class SomeClass
			{
				public string StringProperty { get; private set; }
			}
			"""),

		NoDiagnosticFoundInside<NoPrivateModifierAnalyzer, NoPrivateModifierCodeFixProvider>("Private [GeneratedRegex] method", """
			using System.Text.RegularExpressions;
			partial class SomeClass
			{
				[GeneratedRegex("a-z")]
				private static partial Regex SomeGeneratedRegex();

				SomeClass()
				{
					var v = SomeGeneratedRegex().IsMatch("abc");
				}

			#pragma warning disable SYSLIB1045 // Convert to 'GeneratedRegexAttribute'.
				private static partial System.Text.RegularExpressions.Regex SomeGeneratedRegex()
				=> new Regex("foo");
			#pragma warning restore SYSLIB1045 // Convert to 'GeneratedRegexAttribute'.
			}
			"""),
	]);

	static readonly TestCasesAggregation<CodingStandardTestCase> CRAFT0002_NoPrimaryConstructorTestCases = TestCasesAggregation<CodingStandardTestCase>.CreateFromTestCases(
	[
		SingleDiagnosticFoundInside<NoPrimaryConstructorAnalyzer, NoPrimaryConstructorCodeFixProvider>("Primary constructor having single parameter on single line", """
			class SomeClass(int arg)
			{
			}
			""",
			DiagnosticResult.CompilerError("CRAFT0002").WithSpan(1, 16, 1, 25), """
			class SomeClass
			{
				readonly int _arg;
				SomeClass(int arg)
				{
					_arg = arg;
				}
			}
			"""),

		SingleDiagnosticFoundInside<NoPrimaryConstructorAnalyzer, NoPrimaryConstructorCodeFixProvider>("Primary constructor having single parameter on multiple lines", """
			class SomeClass(
				int arg)
			{
			}
			""",
			DiagnosticResult.CompilerError("CRAFT0002").WithSpan(1, 16, 2, 10), """
			class SomeClass
			{
				readonly int _arg;
				SomeClass(
					int arg)
				{
					_arg = arg;
				}
			}
			"""),

		SingleDiagnosticFoundInside<NoPrimaryConstructorAnalyzer, NoPrimaryConstructorCodeFixProvider>("Primary constructor having multiple parameters on single line", """
			class SomeClass(int arg, string arg2)
			{
			}
			""",
			DiagnosticResult.CompilerError("CRAFT0002").WithSpan(1, 16, 1, 38), """
			class SomeClass
			{
				readonly int _arg;
				readonly string _arg2;
				SomeClass(int arg, string arg2)
				{
					_arg = arg;
					_arg2 = arg2;
				}
			}
			"""),

		SingleDiagnosticFoundInside<NoPrimaryConstructorAnalyzer, NoPrimaryConstructorCodeFixProvider>("Primary constructor having multiple parameters on multiple lines", """
			class SomeClass(
				int arg,
				string arg2)
			{
			}
			""",
			DiagnosticResult.CompilerError("CRAFT0002").WithSpan(1, 16, 3, 14), """
			class SomeClass
			{
				readonly int _arg;
				readonly string _arg2;
				SomeClass(
					int arg,
					string arg2)
				{
					_arg = arg;
					_arg2 = arg2;
				}
			}
			"""),
	]);
}
