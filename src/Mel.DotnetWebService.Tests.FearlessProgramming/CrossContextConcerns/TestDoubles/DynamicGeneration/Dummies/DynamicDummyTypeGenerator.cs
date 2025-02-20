using Mel.DotnetWebService.CrossCuttingConcerns.Reflection.DynamicTypeGeneration;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.TestDoubles.DynamicGeneration.Dummies;

static class DynamicDummyTypeGenerator
{
	public static Type GenerateConcreteTypeImplementing(Type interfaceType)
		=> InterfaceImplementionGenerator.GenerateFieldBasedConcreteTypeImplementing(interfaceType);
}
