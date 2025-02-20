using Mel.DotnetWebService.Tests.FearlessProgramming.Concerns.InMemoryTestServerConfiguration.FailingTestFeedback;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.Concerns.InMemoryTestServerConfiguration;

static partial class Integration
{
	public static class FailingTestFeedback
	{
		public static TestFriendlyHttpClient CreateTestFriendlyHttpClient(HttpClient httpClient, Dictionary<string, List<HttpResponseMessage>> httpResponseMessagesByTestId)
		{
			var httpResponseMessagesInvolvedInCurrentTest = new List<HttpResponseMessage>();
			httpResponseMessagesByTestId[TestContext.CurrentContext.Test.ID] = httpResponseMessagesInvolvedInCurrentTest;

			return TestFriendlyHttpClient.ThatStoresHttpResponseMessages(
				httpClient,
				httpResponseMessagesInvolvedInCurrentTest);
		}
	}
}
