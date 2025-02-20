using Mel.DotnetWebService.Api.Concerns.ErrorHandling.Rfc9457.ErrorResponseRedaction;
using Mel.DotnetWebService.Tests.FearlessProgramming.Concerns.InMemoryTestServerConfiguration.ErrorHandling.Serialization;
using Mel.DotnetWebService.Tests.FearlessProgramming.Concerns.InMemoryTestServerConfiguration.FailingTestFeedback;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.Concerns.InMemoryTestServerConfiguration;

static partial class Integration
{
	public static class ErrorHandling
	{
		public static HttpProblemType[] QueryListOfHttpProblemTypes(TestFriendlyHttpClient httpClient)
		{
			var httpProblemTypesAsHttpResponse = httpClient.GetAsync("api/v1/http-problem-types")
				.GetAwaiter()
				.GetResult();
			var httpProblemTypesThatCanBeDeserialized = Concerns.HttpInteration.Integration.HttpResponseReading.DeserializeContentInto<HttpProblemTypeThatCanBeDeserialized[]>(httpProblemTypesAsHttpResponse)
				.GetAwaiter()
				.GetResult();

			return httpProblemTypesThatCanBeDeserialized
				.Select(problemType => problemType as HttpProblemType)
				.ToArray();
		}
	}
}
