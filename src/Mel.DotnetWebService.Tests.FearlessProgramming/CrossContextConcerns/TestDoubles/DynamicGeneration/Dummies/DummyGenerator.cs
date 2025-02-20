using System.Collections.Concurrent;
using System.Linq.Expressions;
using Mel.DotnetWebService.CrossCuttingConcerns.DataExamples.Generator;
using Mel.DotnetWebService.CrossCuttingConcerns.Reflection.DynamicCodeInvocation;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.TestDoubles.DynamicGeneration.Dummies;

static class DummyGenerator
{
	const int SaltThatCreatesDefaultValueForScalarValueTypes = 0;
	const int SaltThatCreatesNominalPathValueForNonScalarValueTypes = 0;
	static readonly ConcurrentDictionary<Type, CompiledInvokable> InstantiatorsByInterface = [];

	public static TInterface Generate<TInterface>()
	{
		var instanciator = typeof(TInterface) switch
		{
			var t when !t.IsInterface => throw new InvalidOperationException(),
			var t => InstantiatorsByInterface.GetOrAdd(t, _ => BuildDummyInstantiatorFor(t))
		};

		var dummy = (TInterface)instanciator.Invoke();
		return dummy;
	}

	static CompiledInvokable BuildDummyInstantiatorFor(Type interfaceType)
	{
		var type = DynamicDummyTypeGenerator.GenerateConcreteTypeImplementing(interfaceType);
		var constructor = type.GetConstructors().First();
		var constructorParameters = constructor.GetParameters()
			.Select(p => ExampleInstantiationBuilder.BuildFor(
				p.ParameterType,
				Expression.Constant(GetNominalPathValueSalt(p.ParameterType)),
				[]));

		var instantiation = Expression.New(constructor, constructorParameters);

		var instantiator = CompiledInvokable.FromExpression(instantiation);
		return instantiator;
	}

	static int GetNominalPathValueSalt(Type type)
	=> type switch
	{
		// 👇 The salt used for native scalar types is different from the salt that creates the type's default value
		// Justification : Default values (for instance, 0 for int) are considered edge cases,
		//   which are not considered part of the nominal path.
		var t when t.IsANativeScalarType() => SaltThatCreatesDefaultValueForScalarValueTypes + 1,
		_ => SaltThatCreatesNominalPathValueForNonScalarValueTypes
	};
}
