using System.Reflection;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.ConstrainedTypes;

static partial class Integration
{
	public static class Comparison
	{
		public static bool AreEqual<T>(T actual, object expected)
		=> (actual, expected) switch
		{
			(null, not null) => false,
			(not null, null) => false,
			_ => actual.HasUserDefinedConversions(out var converters) && FindEqualityUsingAnyConverter(actual, expected, converters)
		};

		static bool FindEqualityUsingAnyConverter(object actual, object expected, MethodInfo[] converters)
		{
			foreach (var converter in converters)
			{
				try
				{
					var converted = converter.Invoke(null, [actual]);
					if (expected.Equals(converted))
					{
						return true;
					}
				}
				catch
				{
				}
			}

			return false;
		}
	}
}
