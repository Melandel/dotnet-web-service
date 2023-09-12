using Mel.DotnetWebService.CrossCuttingConcerns.DataValidity.EnumTypes;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextTestData.Archetypes;

public static class KeyValuePairArchetype
{
	public static readonly KeyValuePair<int, string> ZeroValuedEnumItem_Named_TechnicalDefaultEnumValue
	= KeyValuePair.Create(EnumTypesValueConvention.TechnicalDefaultEnumValue, EnumTypesNamingConvention.TechnicalDefaultEnumValue);
}
