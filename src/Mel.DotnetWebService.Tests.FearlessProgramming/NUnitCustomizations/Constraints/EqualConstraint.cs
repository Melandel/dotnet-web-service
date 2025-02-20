using NUnit.Framework.Constraints;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.NUnitCustomizations.Constraints;

public class EqualConstraint : NUnit.Framework.Constraints.EqualConstraint
{
	public EqualConstraint(object expected) : base(expected)
	{
	}

	public override ConstraintResult ApplyTo<TActual>(TActual actual)
	{
		var nativeConstraintResult = base.ApplyTo(actual);
		if (nativeConstraintResult.Status == ConstraintStatus.Failure && CrossContextConcerns.ConstrainedTypes.Integration.Comparison.AreEqual(actual, expected: Arguments[0]))
		{
			return new ConstraintResult(this, actual, true);
		}

		return nativeConstraintResult;
	}
}
