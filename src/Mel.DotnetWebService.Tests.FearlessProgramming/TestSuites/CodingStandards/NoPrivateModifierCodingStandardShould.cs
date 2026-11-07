using Mel.DotnetWebService.CodingStandards.CRAFT0001.NoPrivateModifier;
using Mel.DotnetWebService.Tests.FearlessProgramming.TestData.CrossContextTestCases.CodingStandards;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.TestSuites.CodingStandards;

class NoPrivateModifierCodingStandardShould
{
	[Test]
	public async Task DetectAndRemovePrivateModifierFromMemberDeclaration()
	=> await Parallel.ForEachAsync(
		NoPrivateModifierCodingStandardTestCases.All,
		async (testCase, cancellationToken) => await testCase
			.ToCodeFixTest<NoPrivateModifierAnalyzer, NoPrivateModifierCodeFixProvider, DefaultVerifier>()
			.RunAsync(cancellationToken));
}
