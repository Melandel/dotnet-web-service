using System.Text.Json;
using System.Text.Json.Serialization;
using Mel.DotnetWebService.Api.CrossContextConcerns.ErrorHandling.Rfc9457.ErrorResponseRedaction;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.InMemoryTestServerConfiguration.ErrorHandling.Serialization;

static class HttpProblemTypeDataParser
{
	static readonly JsonStringEnumConverter JsonStringEnumConverter = new();
	public static HttpProblemTypeData Parse(ref Utf8JsonReader reader, JsonSerializerOptions options)
	{
		using var document = JsonDocument.ParseValue(ref reader);
		var root = document.RootElement;

		var uri = new Uri(root.GetProperty("uri").GetString() ?? throw new JsonException("Missing uri."));
		var recommendedHttpStatusCode = JsonSerializer.Deserialize<HttpStatusCode?>(root.GetProperty("recommendedHttpStatusCode"), options);
		var title = root.GetProperty("title").GetString() ?? throw new JsonException("Missing title.");

		var specification = root.GetProperty("definingSpecification");
		var description = specification.GetProperty("description").GetString() ?? throw new JsonException("Missing description.");

		var enumOptions = new JsonSerializerOptions(options);
		enumOptions.Converters.Add(JsonStringEnumConverter);
		var expectedExtensionMembers = JsonSerializer.Deserialize<HttpProblemTypeExtensionMember[]>(specification.GetProperty("expectedExtensionMembers"), enumOptions) ?? [];

		return new(
			uri,
			recommendedHttpStatusCode,
			title,
			description,
			expectedExtensionMembers);
	}
}
