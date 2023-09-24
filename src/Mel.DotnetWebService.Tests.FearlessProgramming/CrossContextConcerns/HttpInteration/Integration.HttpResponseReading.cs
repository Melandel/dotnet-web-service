using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.HttpInteration;

static partial class Integration
{
	public static class HttpResponseReading
	{
		public static async Task<string> ExtractContentAsString(HttpResponseMessage httpResponseMessage)
		=> await httpResponseMessage.Content.ReadAsStringAsync();

		public static async Task<string> RenderStatusCodeAndContentInsideHumanReadableLayout(HttpResponseMessage httpResponseMessage)
		{
			var responseStatus = $"{(int)httpResponseMessage.StatusCode} {httpResponseMessage.ReasonPhrase}";

			var separator = new string('-', responseStatus.Length);

			var response = await httpResponseMessage.GetContentAsString();
			var formattedResponse = response switch
			{
				null => "[null]",
				"" => "[empty]",
				_ when string.IsNullOrWhiteSpace(response) => "[whitespace]",
				['{', .., '}'] or ['[', .., ']'] => TryJsonFormattingWithFallbackAsRawString(response),
				_ => response,
			};

			return string.Join(
				Environment.NewLine,
				new[]
				{
					responseStatus,
					separator,
					formattedResponse
				});
		}

		static string TryJsonFormattingWithFallbackAsRawString(string response)
		{
			try
			{
				return JValue.Parse(response).ToString(Formatting.Indented);
			}
			catch
			{
				return response;
			}
		}
	}
}
