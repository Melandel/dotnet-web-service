using Mel.DotnetWebService.Tests.FearlessProgramming.Concerns.TestCasesProliferation.TestCasesAggregation;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.TestData.TestCases;

class RuntimeCollectionBuilderTestCases
{
	public record TestCase(Type CollectionItemType);

	public static IEnumerable<TestCasesAggregation<TestCase>> AllTestCasesAggregatedIntoOne
	=> ExampleValueGeneratorTestCases.AllTestCasesAggregatedIntoOne.Select(testCase => testCase.Select(tc => new TestCase(tc.Type)));
}
