namespace Mel.DotnetWebService.Tests.FearlessProgramming.ExtensionMethods;

static class HttpResponseMessageExtensionMethods
{
	public static async Task<string> GetContentAsString(this HttpResponseMessage httpResponseMessage)
	=> await Concerns.HttpInteration.Integration.HttpResponseReading.ExtractContentAsString(httpResponseMessage);

	public static async Task<string> Render(this HttpResponseMessage httpResponseMessage)
	=> await Concerns.HttpInteration.Integration.HttpResponseReading.RenderStatusCodeAndContentInsideHumanReadableLayout(httpResponseMessage);

	public static async Task<T> ToResponseObject<T>(this HttpResponseMessage httpResponseMessage)
	=> await Concerns.HttpInteration.Integration.HttpResponseReading.DeserializeContentInto<T>(httpResponseMessage);
}
