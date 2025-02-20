using Mel.DotnetWebService.Api.Concerns.ErrorHandling.Rfc9457.ErrorResponseRedaction;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.Concerns.InMemoryTestServerConfiguration.ErrorHandling.Serialization;

record HttpProblemTypeData(
	Uri Uri,
	HttpStatusCode? RecommendedHttpStatusCode,
	string Title,
	string Description,
	HttpProblemTypeExtensionMember[] ExpectedExtensionMembers);
