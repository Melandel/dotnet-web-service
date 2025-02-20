namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextTestData.Archetypes;

public static partial class ClassArchetype
{
	public record PositionalRecordTypeContainingGenericValue<TValue>(TValue Value);
}
