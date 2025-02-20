using Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.InMemoryTestServerConfiguration.FailingTestFeedback;
using Microsoft.OpenApi;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.InMemoryTestServerConfiguration;

static partial class Integration
{
	public static class ApiDescription
	{
		public static OpenApiDocument QueryApiV1OpenApiDocument(TestFriendlyHttpClient httpClient)
		{
			var documentAsHttpResponse = httpClient.GetAsync("/openapi/v1.json")
				.GetAwaiter()
				.GetResult();
			using var documentAsStream = documentAsHttpResponse.Content.ReadAsStream();
			var document = OpenApiDocument.LoadAsync(documentAsStream)
				.GetAwaiter()
				.GetResult();

			return document.Document ?? throw new InvalidOperationException("Failed to parse OpenAPI document.");
		}
	}
}
