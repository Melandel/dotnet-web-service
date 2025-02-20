using System.Text;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.HttpInteration;

static partial class Integration
{
	public static class HttpRequestWriting
	{
		public static HttpContent CreateHttpContentFromJsonPayload(string payload)
		=> new StringContent(payload, Encoding.UTF8, "application/json");
	}
}
