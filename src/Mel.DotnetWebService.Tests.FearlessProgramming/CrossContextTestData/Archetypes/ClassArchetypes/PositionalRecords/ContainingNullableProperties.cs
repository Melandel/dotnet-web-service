namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextTestData.Archetypes;

public static partial class ClassArchetype
{
#nullable enable annotations
	public record ContainingNullableProperties(string? String, PositiveInt? PositiveInt, int? NullableInt);
}

