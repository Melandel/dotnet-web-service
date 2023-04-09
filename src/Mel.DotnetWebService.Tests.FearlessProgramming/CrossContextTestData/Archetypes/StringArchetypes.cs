namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextTestData.Archetypes;

public static class StringArchetype
{
	public const string Foo = "foo";
	public const string Bar = "bar";
	public const string Foobar = "foobar";
	public const string Baz = "baz";
	public const string Qux = "qux";
	public const string Quux = "quux";

	public static string CurrentNamespacePrefix(int numberOfNamespaceComponents)
	=> string.Join('.', typeof(StringArchetype).Namespace.Split('.').Take(numberOfNamespaceComponents));
}
