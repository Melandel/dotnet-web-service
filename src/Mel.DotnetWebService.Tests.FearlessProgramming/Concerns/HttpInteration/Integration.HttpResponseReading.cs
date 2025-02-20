using System.Text.Json;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.Concerns.HttpInteration;

static partial class Integration
{
	public static class HttpResponseReading
	{
		readonly static JsonSerializerOptions SerializerOptionsWithIndentation = new JsonSerializerOptions { WriteIndented = true };

		public static async Task<string> ExtractContentAsString(HttpResponseMessage httpResponseMessage)
		=> await httpResponseMessage.Content.ReadAsStringAsync();

		public static async Task<T> DeserializeContentInto<T>(HttpResponseMessage httpResponseMessage)
		=> JsonSerializer.Deserialize<T>(await ExtractContentAsString(httpResponseMessage));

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
				using var json = JsonDocument.Parse(response);
				return System.Text.Json.JsonSerializer.Serialize(json.RootElement, SerializerOptionsWithIndentation);
			}
			catch
			{
				return response;
			}
		}
	}
}
