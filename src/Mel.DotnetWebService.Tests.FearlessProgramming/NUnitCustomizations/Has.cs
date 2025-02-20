namespace Mel.DotnetWebService.Tests.FearlessProgramming.NUnitCustomizations;

class Has : NUnit.Framework.Has
{
	public static NUnit.Framework.Constraints.Constraint Flag(object expected)
	=> new Constraints.FlagConstraint(expected);
}
