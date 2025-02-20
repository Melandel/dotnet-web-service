namespace Mel.DotnetWebService.Tests.FearlessProgramming.TestSuites;

[SetUpFixture]
public class SetupFixture
{
	[OneTimeSetUp]
	public void RunBeforeFirstTest()
	{
		CrossContextConcerns.ConstrainedTypes.Integration.TypesLoading.LoadConstrainedTypesFromExecutingAssemblyIfNecessary();
	}
}
