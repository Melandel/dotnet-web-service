using System.Linq.Expressions;
using Mel.DotnetWebService.CrossCuttingConcerns.Reflection.DynamicObjectConversion;
using Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.TestDataGeneration.Randomization.Generator;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.TestDataGeneration.Randomization.Regenerator;

class SystemGenericCollectionExampleInstantiationBuilder : ExampleRegenerationBuilder
{
	public static readonly SystemGenericCollectionExampleInstantiationBuilder Instance = new();
	static Type GetNonEmptyCollectionTypeMatching(Type collectionType)
	=> collectionType switch
	{
		var t when t.IsArray => typeof(NonEmptyArray<>).MakeGenericType(t.GetCollectionItemType()),
		var t when t.IsGenericType => t.GetGenericTypeDefinition() switch
		{
			var gt when gt == typeof(HashSet<>)     => typeof(NonEmptyHashSet<>).MakeGenericType(t.GetCollectionItemType()),
			var gt when gt == typeof(Dictionary<,>) => typeof(NonEmptyDictionary<,>).MakeGenericType(t.GetGenericArguments()),
			var gt when gt.IsInterface => gt switch
			{
				var gi when gi == typeof(IDictionary<,>)         => typeof(NonEmptyDictionary<,>).MakeGenericType(t.GetGenericArguments()),
				var gi when gi == typeof(IReadOnlyDictionary<,>) => typeof(NonEmptyDictionary<,>).MakeGenericType(t.GetGenericArguments()),
				var gi when gi == typeof(ICollection<>)          => typeof(NonEmptyArray<>).MakeGenericType(t.GetCollectionItemType()),
				var gi when gi == typeof(IEnumerable<>)          => typeof(NonEmptyArray<>).MakeGenericType(t.GetCollectionItemType()),
				var gi when gi == typeof(IList<>)                => typeof(NonEmptyArray<>).MakeGenericType(t.GetCollectionItemType()),
				var gi when gi == typeof(IReadOnlyCollection<>)  => typeof(NonEmptyArray<>).MakeGenericType(t.GetCollectionItemType()),
				var gi when gi == typeof(IReadOnlyList<>)        => typeof(NonEmptyArray<>).MakeGenericType(t.GetCollectionItemType()),
				var gi when gi == typeof(IReadOnlySet<>)         => typeof(NonEmptyHashSet<>).MakeGenericType(t.GetCollectionItemType()),
				var gi when gi == typeof(ISet<>)                 => typeof(NonEmptyHashSet<>).MakeGenericType(t.GetCollectionItemType()),
				_ => throw new NotImplementedException()
			},
			var gt when gt == typeof(LinkedList<>)        => typeof(NonEmptyLinkedList<>).MakeGenericType(t.GetCollectionItemType()),
			var gt when gt == typeof(List<>)              => typeof(NonEmptyList<>).MakeGenericType(t.GetCollectionItemType()),
			var gt when gt == typeof(Queue<>)             => typeof(NonEmptyQueue<>).MakeGenericType(t.GetCollectionItemType()),
			var gt when gt == typeof(SortedSet<>)         => typeof(NonEmptySortedSet<>).MakeGenericType(t.GetCollectionItemType()),
			var gt when gt == typeof(Stack<>)             => typeof(NonEmptyStack<>).MakeGenericType(t.GetCollectionItemType()),
			var gt when gt == typeof(SortedDictionary<,>) => typeof(NonEmptySortedDictionary<,>).MakeGenericType(t.GetGenericArguments()),
			var gt when gt == typeof(SortedList<,>)       => typeof(NonEmptySortedList<,>).MakeGenericType(t.GetGenericArguments()),
			_ => throw new NotImplementedException()
		},
		_ => throw new NotImplementedException()
	};

	public override Expression BuildInstantiationExpressionFor(Type type, ParameterExpression generativeSalts)
	{
		var currentSalt = Expression.Variable(RandomSalt.Type, "currentSaltForPossiblyEmptyCollection");
		var collection = Expression.Variable(type, "collection");
		return Expression.Block(
			[currentSalt, collection],
			Expression.Assign(currentSalt, GenerativeSalts.Peek(generativeSalts)),
			Expression.IfThenElse(
				Expression.Equal(currentSalt, GenerativeSalts.MarkerForEmptySystemGenericCollections),
				Expression.Assign(
					collection,
					BuildEmptyCollectionInstantiationExpressionFor(type, generativeSalts)),
				Expression.Assign(
					collection,
					CollectionConversionBuilder.Build(
						ExampleRegenerationBuilder.BuildFor(
							GetNonEmptyCollectionTypeMatching(type),
							generativeSalts),
					type))),
			collection);
	}

	static BlockExpression BuildEmptyCollectionInstantiationExpressionFor(Type type, ParameterExpression generativeSalts)
	=> Expression.Block(
		GenerativeSalts.Dequeue(generativeSalts),
		Expression.Call(EmptySystemGenericCollections.GetEmptyCollectionInstantiationMethod(type)));
}
