using Mel.DotnetWebService.Api.Concerns.ErrorHandling.ErrorResponseRedaction;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.Concerns.InMemoryTestServerConfiguration.ErrorHandling.Serialization;

record HttpProblemTypeData(
	Uri Uri,
	HttpStatusCode? RecommendedHttpStatusCode,
	string Title,
	string Description,
	HttpProblemTypeExtensionMember[] ExpectedExtensionMembers);
