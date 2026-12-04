using System.Runtime.CompilerServices;
using Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.TestCasesProliferation.TestCasesAggregation;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.ExtensionMethods;

static class TestCasesAggregationExtensionMethods
{
	public static async Task ParallelForEachAsync<TTestCase>(
		this IEnumerable<TestCasesAggregation<TTestCase>> collectionOfAggregatedTestCases,
		Func<TTestCase, string, CancellationToken, ValueTask> unitaryTest,
		[CallerFilePath] string testFilePath = "",
		[CallerMemberName] string testMethodName = "")
		where TTestCase : class
	=> await TestCasesAggregation
		.CreateFromTestCasesAggregations(collectionOfAggregatedTestCases)
		.ParallelForEachAsync(unitaryTest, testFilePath, testMethodName);
}
