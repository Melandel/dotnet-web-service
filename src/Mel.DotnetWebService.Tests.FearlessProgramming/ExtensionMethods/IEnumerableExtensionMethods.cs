namespace Mel.DotnetWebService.Tests.FearlessProgramming.ExtensionMethods;

static class IEnumerableExtensionMethods
{
	public static void ParallelForEach<T>(this IEnumerable<T> testInputs, Action<T> testExecution)
	=> CrossContextConcerns.TestCasesProliferation.Integration.ParallelTestCasesExecution.InvokeParallelTestExecution(testInputs, testExecution);
}
