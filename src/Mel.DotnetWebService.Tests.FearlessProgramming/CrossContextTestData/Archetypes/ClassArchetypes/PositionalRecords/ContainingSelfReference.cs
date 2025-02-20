namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextTestData.Archetypes;

public static partial class ClassArchetype
{
	public record PositionalRecordTypeContainingSelfReference(int IntProperty, PositionalRecordTypeContainingSelfReference InnerInstance);
}
