using Mel.DotnetWebService.Tests.FearlessProgramming.TestData.TestCases;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.TestSuites.CodingStandards;

class CodingStandardsShould
{
	[Test]
	public async Task DetectViolationsAndProvideExpectedCodeFixes()
	=> await CodingStandardTestCases.AllTestCasesAggregatedIntoOne
		.ParallelForEachAsync(async (testCase, failingTestMessage, cancellationToken) =>
		{
			await testCase.RunCodeFixTestAsync(failingTestMessage, cancellationToken);
		});
}
