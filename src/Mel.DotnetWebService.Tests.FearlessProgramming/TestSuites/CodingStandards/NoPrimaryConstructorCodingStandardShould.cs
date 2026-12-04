using Mel.DotnetWebService.CodingStandards.CRAFT002.NoPrimaryConstructor;
using Mel.DotnetWebService.Tests.FearlessProgramming.TestData.TestCases.CodingStandards;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.TestSuites.CodingStandards;

class NoPrimaryConstructorCodingStandardShould
{
	[Test]
	public async Task DetectAndRemovePrivateModifierFromMemberDeclaration()
	=> await Parallel.ForEachAsync(
		NoPrimaryConstructorCodingStandardTestCases.All,
		async (testCase, cancellationToken) => await testCase
			.ToCodeFixTest<NoPrimaryConstructorAnalyzer, NoPrimaryConstructorCodeFixProvider, DefaultVerifier>()
			.RunAsync(cancellationToken));
}
