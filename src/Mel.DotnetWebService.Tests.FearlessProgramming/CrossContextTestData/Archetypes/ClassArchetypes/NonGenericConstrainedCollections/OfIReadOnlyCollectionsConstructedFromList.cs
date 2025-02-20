using Mel.DotnetWebService.CrossCuttingConcerns.DataExamples;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextTestData.Archetypes;

public static partial class ClassArchetype
{
	public sealed class NonGenericConstrainedCollectionOfIReadOnlyCollectionsConstructedFromListType : ConstrainedCollection<IReadOnlyCollection<IReadOnlyCollection<NonEmptyGuid>>>, IConstrainedCollection<List<Guid>, NonGenericConstrainedCollectionOfIReadOnlyCollectionsConstructedFromListType>
	{
		NonGenericConstrainedCollectionOfIReadOnlyCollectionsConstructedFromListType(IReadOnlyCollection<IReadOnlyCollection<NonEmptyGuid>> value) : base(value)
		{ }

		public static ExampleValues<IEnumerable<List<Guid>>> Examples
		=> ExampleValues.ValidAndInvalid(
			validValues: ValidExampleValues.ForDuplicatesFriendlyCollectionTypes<List<NonEmptyGuid>>()
				.Select(x => x.Select(y => y.Select(z => (Guid)z).ToList())),
			constraintViolationExamples: [ ConstraintViolationExample.Document<IEnumerable<List<Guid>>>([ [ Guid.Empty ] ], "Value must not be empty") ]);

		public static NonGenericConstrainedCollectionOfIReadOnlyCollectionsConstructedFromListType ApplyConstraintsTo(IEnumerable<List<Guid>> collection)
		{
			try
			{
				return new(collection.Select(guids => guids.Select(guid => NonEmptyGuid.ApplyConstraintsTo(guid)).ToArray()).ToArray());
			}
			catch (ObjectConstructionException objectConstructionException)
			{
				objectConstructionException.EnrichConstructionFailureContextWith<NonGenericConstrainedCollectionOfIReadOnlyCollectionsConstructedFromListType>(collection);
				throw;
			}
			catch (Exception developerMistake)
			{
				throw ObjectConstructionException.WhenConstructingAnInstanceOf<NonGenericConstrainedCollectionOfIReadOnlyCollectionsConstructedFromListType>(developerMistake, collection);
			}
		}
	}
}
