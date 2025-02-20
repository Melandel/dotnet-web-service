namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextTestData.Archetypes;

public static partial class ClassArchetype
{
	public class PublicSingletonFieldExposingType
	{
		public static readonly PublicSingletonFieldExposingType Instance = new();
		PublicSingletonFieldExposingType() { }
	}
}

