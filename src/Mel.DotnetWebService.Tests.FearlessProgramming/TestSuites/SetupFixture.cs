namespace Mel.DotnetWebService.Tests.FearlessProgramming.TestSuites;

[SetUpFixture]
public class SetupFixture
{
	[OneTimeSetUp]
	public void RunBeforeFirstTest()
	{
		Concerns.ConstrainedTypes.Integration.TypesLoading.LoadConstrainedTypesFromExecutingAssemblyIfNecessary();
	}
}
