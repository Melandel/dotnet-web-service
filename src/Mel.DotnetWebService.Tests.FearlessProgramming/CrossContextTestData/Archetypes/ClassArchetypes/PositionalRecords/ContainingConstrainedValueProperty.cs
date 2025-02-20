namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextTestData.Archetypes;

public static partial class ClassArchetype
{
	public record PositionalRecordTypeContainingConstrainedValuePropertyTypes(int IntProperty, NonEmptyGuid NonEmptyGuidProperty);
}
