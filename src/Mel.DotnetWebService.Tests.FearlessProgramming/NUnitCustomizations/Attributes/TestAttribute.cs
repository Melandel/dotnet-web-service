using NUnit.Framework.Interfaces;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.NUnitCustomizations.Attributes;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class TestAttribute : NUnit.Framework.TestAttribute, ITestAction
{
	public void BeforeTest(ITest test)
	{
	}

	public void AfterTest(ITest test)
	{
		CrossContextConcerns.TestDataGeneration.Integration.Randomization.LogHintOnFailingTest();
	}

	public ActionTargets Targets => ActionTargets.Test;
}

