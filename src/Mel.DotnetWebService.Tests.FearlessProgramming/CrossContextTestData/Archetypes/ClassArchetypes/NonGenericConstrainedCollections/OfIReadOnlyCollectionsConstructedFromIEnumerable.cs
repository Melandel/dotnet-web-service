using Mel.DotnetWebService.CrossCuttingConcerns.DataExamples;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextTestData.Archetypes;

public static partial class ClassArchetype
{
	public sealed class NonGenericConstrainedCollectionOfIReadOnlyCollectionsConstructedFromIEnumerableType : ConstrainedCollection<IReadOnlyCollection<IReadOnlyCollection<NonEmptyGuid>>>, IConstrainedCollection<IEnumerable<Guid>, NonGenericConstrainedCollectionOfIReadOnlyCollectionsConstructedFromIEnumerableType>
	{
		NonGenericConstrainedCollectionOfIReadOnlyCollectionsConstructedFromIEnumerableType(IReadOnlyCollection<IReadOnlyCollection<NonEmptyGuid>> value) : base(value)
		{ }

		public static ExampleValues<IEnumerable<IEnumerable<Guid>>> Examples
		=> ExampleValues.ValidAndInvalid(
			validValues: ValidExampleValues.ForDuplicatesFriendlyCollectionTypes<List<NonEmptyGuid>>()
				.Select(x => x.Select(y => y.Select(z => (Guid)z))),
			constraintViolationExamples: [ ConstraintViolationExample.Document<IEnumerable<IEnumerable<Guid>>>([ [ Guid.Empty ] ], "Value must not be empty") ]);

		public static NonGenericConstrainedCollectionOfIReadOnlyCollectionsConstructedFromIEnumerableType ApplyConstraintsTo(IEnumerable<IEnumerable<Guid>> collection)
		{
			try
			{
				return new(collection.Select(guids => guids.Select(guid => NonEmptyGuid.ApplyConstraintsTo(guid)).ToArray()).ToArray());
			}
			catch (ObjectConstructionException objectConstructionException)
			{
				objectConstructionException.EnrichConstructionFailureContextWith<NonGenericConstrainedCollectionOfIReadOnlyCollectionsConstructedFromIEnumerableType>(collection);
				throw;
			}
			catch (Exception developerMistake)
			{
				throw ObjectConstructionException.WhenConstructingAnInstanceOf<NonGenericConstrainedCollectionOfIReadOnlyCollectionsConstructedFromIEnumerableType>(developerMistake, collection);
			}
		}
	}
}
