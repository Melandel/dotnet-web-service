using System.Runtime.CompilerServices;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.TestCasesProliferation.TestCasesAggregation;

public class TestCasesAggregation<TTestCase> where TTestCase : class
{
	public int Count => _aggregatedTestCases.Count();
	public static implicit operator TestCaseReturnedByAProperty<TTestCase>[](TestCasesAggregation<TTestCase> aggregation) => aggregation._aggregatedTestCases.ToArray();
	readonly IEnumerable<TestCaseReturnedByAProperty<TTestCase>> _aggregatedTestCases;
	TestCasesAggregation(IEnumerable<TestCaseReturnedByAProperty<TTestCase>> values)
	{
		_aggregatedTestCases = values;
	}
	public static TestCasesAggregation<TTestCase> CreateFromTestCases(IEnumerable<TTestCase> testCases, [CallerMemberName] string propertyName = "")
	{
		return new(IncorporatePropertyNameTo(testCases, propertyName));
	}

	public static TestCasesAggregation<TTestCase> CreateFromTestCasesAggregations(IEnumerable<TestCasesAggregation<TTestCase>> testCasesAggregations)
	{
		return new(testCasesAggregations.SelectMany(agg => (TestCaseReturnedByAProperty<TTestCase>[])agg));
	}

	public void ParallelForEach(Action<TTestCase, string> unitaryTest, [CallerFilePath] string testFilePath = "", [CallerMemberName] string testMethodName = "")
	{
		var parentDirectoryName = Path.GetDirectoryName(testFilePath);
		var grandParentDirectoryName = Path.GetDirectoryName(parentDirectoryName);
		var testPath = $"{Path.GetFileName(grandParentDirectoryName)}/{Path.GetFileName(parentDirectoryName)}/{Path.GetFileNameWithoutExtension(testFilePath)}.{testMethodName}";

		Parallel.ForEach(_aggregatedTestCases, testCaseReturnedByAProperty =>
		{
			var (testCase, failingTestMessage) = testCaseReturnedByAProperty;
			var failedTestFeedback = $"{testPath}():{Environment.NewLine}{failingTestMessage}";
			try
			{
				using (Assert.EnterMultipleScope())
				{
					unitaryTest.Invoke(testCase, failedTestFeedback);
				}
			}
			catch (Exception ex)
			{
				if (!ex.Message.Contains(failedTestFeedback))
				{
					ex.SuffixMessageWith(failedTestFeedback);
				}
				throw;
			}
		});
	}

	public async Task ParallelForEachAsync(Func<TTestCase, string, CancellationToken, ValueTask> unitaryTest, [CallerFilePath] string testFilePath = "", [CallerMemberName] string testMethodName = "")
	{
		var parentDirectoryName = Path.GetDirectoryName(testFilePath);
		var grandParentDirectoryName = Path.GetDirectoryName(parentDirectoryName);
		var testPath = $"{Path.GetFileName(grandParentDirectoryName)}/{Path.GetFileName(parentDirectoryName)}/{Path.GetFileNameWithoutExtension(testFilePath)}.{testMethodName}";

		await Parallel.ForEachAsync(_aggregatedTestCases, async (testCaseReturnedByAProperty, cancellationToken) =>
		{
			var (testCase, failingTestMessage) = testCaseReturnedByAProperty;
			var failedTestFeedback = $"{testPath}():{Environment.NewLine}{failingTestMessage}";
			try
			{
				using (Assert.EnterMultipleScope())
				{
					await unitaryTest.Invoke(testCase, failedTestFeedback, cancellationToken);
				}
			}
			catch (Exception ex)
			{
				if (!ex.Message.Contains(failedTestFeedback))
				{
					ex.SuffixMessageWith(failedTestFeedback);
				}
				throw;
			}
		});
	}

	public TestCasesAggregation<TResult> Select<TResult>(Func<TTestCase, TResult> selectClause) where TResult : class
	=> new(_aggregatedTestCases.Select(tc => TestCaseReturnedByAProperty<TResult>.CreateFrom(selectClause.Invoke(tc.TestCase), tc.PropertyName)));

	public TestCasesAggregation<TTestCase> Where<TNewTestCase>(Func<TTestCase, bool> whereClause) where TNewTestCase : class
	=> new(_aggregatedTestCases.Where(tc => whereClause.Invoke(tc.TestCase)));

	static IEnumerable<TestCaseReturnedByAProperty<TTestCase>> IncorporatePropertyNameTo(IEnumerable<TTestCase> testCases, string testCasesAggregationPropertyName)
	{
		foreach (var testCase in testCases)
		{
			yield return new TestCaseReturnedByAProperty<TTestCase>(testCase, testCasesAggregationPropertyName);
		}
	}
}
