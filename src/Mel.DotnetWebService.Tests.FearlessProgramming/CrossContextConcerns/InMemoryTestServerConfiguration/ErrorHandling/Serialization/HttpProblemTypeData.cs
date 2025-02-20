using Mel.DotnetWebService.Api.CrossContextConcerns.ErrorHandling.Rfc9457.ErrorResponseRedaction;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.InMemoryTestServerConfiguration.ErrorHandling.Serialization;

record HttpProblemTypeData(
	Uri Uri,
	HttpStatusCode? RecommendedHttpStatusCode,
	string Title,
	string Description,
	HttpProblemTypeExtensionMember[] ExpectedExtensionMembers);
