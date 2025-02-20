using System.Linq.Expressions;
using System.Reflection;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.TestDataGeneration.Randomization.Generator;

class EnumExampleInstantiationBuilder : RandomizedExampleInstantiationBuilder
{
	public static readonly EnumExampleInstantiationBuilder Instance = new();
	static readonly MethodInfo OpenGenericGetEnumValueCandidates = typeof(EnumExampleInstantiationBuilder)
		.GetMethod(nameof(EnumExampleInstantiationBuilder.GetEnumValueCandidates), BindingFlags.NonPublic | BindingFlags.Static);

	public override Expression BuildInstantiationExpressionFor(Type type, Expression currentSalt, Expression generativeSalts)
	{
		var nonZeroEnumValues = Expression.Variable(type,            "nonZeroEnumValues");
		var index             = Expression.Variable(RandomSalt.Type, "index");

		return Expression.Block(
			[nonZeroEnumValues, index],

			Expression.Assign(nonZeroEnumValues, Expression.Call(OpenGenericGetEnumValueCandidates.MakeGenericMethod(type))),
			Expression.Assign(index,             Expression.Modulo(currentSalt, Expression.ArrayLength(nonZeroEnumValues))),

			GenerativeSalts.Enqueue(generativeSalts, index),
			Expression.ArrayIndex(nonZeroEnumValues, index));
	}

	static TEnum[] GetEnumValueCandidates<TEnum>() where TEnum : Enum
	=> Enum.GetValues(typeof(TEnum))
		.Cast<object>()
		.Where(e => (int) e != 0)
		.OrderBy(e => (int) e)
		.ThenBy(e => e.ToString())
		.Cast<TEnum>()
		.ToArray();
}
