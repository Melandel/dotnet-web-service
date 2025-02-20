using Mel.DotnetWebService.Api.CrossContextConcerns.ErrorHandling.Rfc9457.ErrorResponseRedaction;
using Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.InMemoryTestServerConfiguration.ErrorHandling.Serialization;
using Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.InMemoryTestServerConfiguration.FailingTestFeedback;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.InMemoryTestServerConfiguration;

static partial class Integration
{
	public static class ErrorHandling
	{
		public static HttpProblemType[] QueryListOfHttpProblemTypes(TestFriendlyHttpClient httpClient)
		{
			var httpProblemTypesAsHttpResponse = httpClient.GetAsync("api/v1/http-problem-types")
				.GetAwaiter()
				.GetResult();
			var httpProblemTypesThatCanBeDeserialized = CrossContextConcerns.HttpInteration.Integration.HttpResponseReading.DeserializeContentInto<HttpProblemTypeThatCanBeDeserialized[]>(httpProblemTypesAsHttpResponse)
				.GetAwaiter()
				.GetResult();

			return httpProblemTypesThatCanBeDeserialized
				.Select(problemType => problemType as HttpProblemType)
				.ToArray();
		}
	}
}
