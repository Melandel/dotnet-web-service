namespace Mel.DotnetWebService.Tests.FearlessProgramming.ExtensionMethods;

public static class StringExtensionMethods
{
	public static HttpContent ToJsonContent(this string jsonPayload)
	=> CrossContextConcerns.HttpInteration.Integration.HttpRequestWriting.CreateHttpContentFromJsonPayload(jsonPayload);
}

