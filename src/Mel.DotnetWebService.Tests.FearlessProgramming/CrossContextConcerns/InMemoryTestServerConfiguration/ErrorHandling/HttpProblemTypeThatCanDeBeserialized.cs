using Mel.DotnetWebService.Api.CrossContextConcerns.ErrorHandling.Rfc9457.ErrorResponseRedaction;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.InMemoryTestServerConfiguration.ErrorHandling;

public record HttpProblemTypeThatCanBeDeserialized : HttpProblemType
{
	public HttpProblemTypeThatCanBeDeserialized(
		Uri uri,
		HttpStatusCode? recommendedHttpStatusCode,
		string title,
		string description,
		params HttpProblemTypeExtensionMember[] expectedExtensionMembers)
	: base(
		uri,
		recommendedHttpStatusCode,
		title,
		description,
		expectedExtensionMembers ?? [])
	{
	}
}
