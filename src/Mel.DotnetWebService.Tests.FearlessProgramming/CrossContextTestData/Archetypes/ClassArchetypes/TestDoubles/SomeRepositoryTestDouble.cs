namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextTestData.Archetypes;

public static partial class ClassArchetype
{
	public record RepositoryTestDouble : TestDouble<InterfaceArchetype.ISomeRepositoryInterface, RepositoryTestDouble>, InterfaceArchetype.ISomeRepositoryInterface
	{
		public void DoSomething(int index) => throw new NotImplementedException();
		public PositionalRecordTypeContainingValuePropertyType Read(int index) => throw new NotImplementedException();
		public StrictlyPositiveInt ReturnStrictlyPositiveInt() => throw new NotImplementedException();
		public int Write(PositionalRecordTypeContainingValuePropertyType record) => throw new NotImplementedException();
	}
}
