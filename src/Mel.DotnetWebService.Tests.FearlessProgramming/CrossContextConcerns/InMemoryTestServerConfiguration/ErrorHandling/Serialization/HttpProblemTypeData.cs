using Mel.DotnetWebService.Api.CrossContextConcerns.ErrorHandling.ErrorResponseRedaction;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.InMemoryTestServerConfiguration.ErrorHandling.Serialization;

record HttpProblemTypeData(
	Uri Uri,
	HttpStatusCode? RecommendedHttpStatusCode,
	string Title,
	string Description,
	HttpProblemTypeExtensionMember[] ExpectedExtensionMembers);
