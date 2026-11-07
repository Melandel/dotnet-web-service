using Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.CodeAnalyzerTesting;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.TestData.CrossContextTestCases.CodingStandards;

class NoPrivateModifierCodingStandardTestCases
{
	public static IEnumerable<CodingStandardTestCase> All
	{
		get
		{
			yield return PrivateFieldModifier;
			yield return PrivateStaticFieldModifier;
			yield return PrivatePropertyModifier;
			yield return PrivateSetterOnPublicProperty;
			yield return PrivateGeneratedRegexMethod;
		}
	}

	static readonly CodingStandardTestCase PrivateFieldModifier = new(
		TestCode: """
		class SomeClass
		{
			private readonly int _intField;
		}
		""",
		ExpectedDiagnosticResult: DiagnosticResult.CompilerError("CRAFT0001").WithSpan(3, 2, 3, 9),
		FixedCode: """
		class SomeClass
		{
			readonly int _intField;
		}
		""");

	static readonly CodingStandardTestCase PrivateStaticFieldModifier = new(
		TestCode: """
		class SomeClass
		{
			private static readonly int _intField;
		}
		""",
		ExpectedDiagnosticResult: DiagnosticResult.CompilerError("CRAFT0001").WithSpan(3, 2, 3, 9),
		FixedCode: """
		class SomeClass
		{
			static readonly int _intField;
		}
		""");

	static readonly CodingStandardTestCase PrivatePropertyModifier = new(
		TestCode: """
		class SomeClass
		{
			private int IntProperty { get; set; }
		}
		""",
		ExpectedDiagnosticResult: DiagnosticResult.CompilerError("CRAFT0001").WithSpan(3, 2, 3, 9),
		FixedCode: """
		class SomeClass
		{
			int IntProperty { get; set; }
		}
		""");

	static readonly CodingStandardTestCase PrivateSetterOnPublicProperty = CodingStandardTestCase.NoDiagnosticDetectedInside(
		"""
		class SomeClass
		{
			public string StringProperty { get; private set; }
		}
		""");

	static readonly CodingStandardTestCase PrivateGeneratedRegexMethod = CodingStandardTestCase.NoDiagnosticDetectedInside(
		"""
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
		""");
}
