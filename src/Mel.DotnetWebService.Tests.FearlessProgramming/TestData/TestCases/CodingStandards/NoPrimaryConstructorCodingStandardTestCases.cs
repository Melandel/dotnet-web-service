namespace Mel.DotnetWebService.Tests.FearlessProgramming.TestData.TestCases.CodingStandards;

class SomeClass
{
	public SomeClass(int arg, string arg2)
	{
	}
}
class NoPrimaryConstructorCodingStandardTestCases
{
	public static IEnumerable<CodingStandardTestCase> All
	{
		get
		{
			yield return Foo;
			yield return Bar;
		}
	}

	static readonly CodingStandardTestCase Foo = new(
		TestCode: """
		class SomeClass(int arg)
		{
		}
		""",
		ExpectedDiagnosticResult: DiagnosticResult.CompilerWarning("CRAFT002").WithSpan(1, 16, 1, 25),
		FixedCode: """
		class SomeClass
		{
			readonly int _arg;
			SomeClass(int arg)
			{
				_arg = arg;
			}
		}
		""");
	static readonly CodingStandardTestCase Bar = new(
		TestCode: """
		class SomeClass(int arg, string arg2)
		{
		}
		""",
		ExpectedDiagnosticResult: DiagnosticResult.CompilerWarning("CRAFT002").WithSpan(1, 16, 1, 38),
		FixedCode: """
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
		""");
}
