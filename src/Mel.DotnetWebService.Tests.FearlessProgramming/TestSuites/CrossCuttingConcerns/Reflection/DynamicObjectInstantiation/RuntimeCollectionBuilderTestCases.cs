using Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.TestCasesProliferation.TestCasesAggregation;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.TestSuites.CrossCuttingConcerns.Reflection.DynamicObjectInstantiation;

class RuntimeCollectionBuilderTestCases
{
	public record TestCase(Type CollectionItemType);

	public static IEnumerable<TestCasesAggregation<TestCase>> AllTestCasesAggregatedIntoOne
	=> ExampleValueGeneratorTestCases.AllTestCasesAggregatedIntoOne.Select(testCase => testCase.Select(tc => new TestCase(tc.Type)));
}
