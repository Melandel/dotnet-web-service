using System.Collections;
using NUnit.Framework.Constraints;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.ExtensionMethods;

static class DictionaryContainsKeyConstraintExtensionMethods
{
	public static CollectionItemsEqualConstraint WithValueEquivalentTo(this DictionaryContainsKeyConstraint dictionaryConstainsKeyConstraint, object expected)
		=> dictionaryConstainsKeyConstraint
		.WithValue(expected)
		.Using<IEnumerable>((actual, expectedValue) => Is.EquivalentTo(expectedValue).ApplyTo(actual).IsSuccess);
}
