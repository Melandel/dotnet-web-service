using System.Runtime.CompilerServices;
using Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.TestCasesProliferation.TestCasesAggregation;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.ExtensionMethods;

static class TestCasesAggregationExtensionMethods
{
	public static void ParallelForEach<TTestCase>(
		this IEnumerable<TestCasesAggregation<TTestCase>> collectionOfAggregatedTestCases,
		Action<TTestCase, string> unitaryTest,
		[CallerFilePath] string testFilePath = "",
		[CallerMemberName] string testMethodName = "")
		where TTestCase : class
	=> TestCasesAggregation
		.CreateFromTestCasesAggregations(collectionOfAggregatedTestCases)
		.ParallelForEach(unitaryTest, testFilePath, testMethodName);

	public static async Task ParallelForEachAsync<TTestCase>(
		this IEnumerable<TestCasesAggregation<TTestCase>> collectionOfAggregatedTestCases,
		Func<TTestCase, string, CancellationToken, ValueTask> unitaryTest,
		[CallerFilePath] string testFilePath = "",
		[CallerMemberName] string testMethodName = "")
		where TTestCase : class
	=> await TestCasesAggregation
		.CreateFromTestCasesAggregations(collectionOfAggregatedTestCases)
		.ParallelForEachAsync(unitaryTest, testFilePath, testMethodName);

	public static IEnumerable<TestCasesAggregation<TTestCase>> AddVariations<TTestCase>(
		this IEnumerable<TestCasesAggregation<TTestCase>> collectionOfAggregatedTestCases,
		params Func<TTestCase, TTestCase>[] variations)
		where TTestCase: class
	{
		var concatenated = collectionOfAggregatedTestCases;
		foreach (var variation in variations)
		{
			concatenated = concatenated.Concat(collectionOfAggregatedTestCases.CreateVariation(variation));
		}

		return concatenated;
	}

	public static IEnumerable<TestCasesAggregation<TOtherTestCase>> CreateVariation<TTestCase, TOtherTestCase>(
		this IEnumerable<TestCasesAggregation<TTestCase>> collectionOfAggregatedTestCases,
		Func<TTestCase, TOtherTestCase> testCaseToOtherTestCase)
		where TTestCase: class
		where TOtherTestCase: class
	=> collectionOfAggregatedTestCases.Select(aggregatedTestCases => aggregatedTestCases.Select(testCaseToOtherTestCase));
}
