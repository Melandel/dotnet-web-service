using System.Text.Json;
using System.Text.Json.Serialization;
using Mel.DotnetWebService.Api.CrossContextConcerns.ErrorHandling.Rfc9457.ErrorResponseRedaction;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.InMemoryTestServerConfiguration.ErrorHandling.Serialization;

[JsonConverter(typeof(JsonReader))]
public record HttpProblemTypeThatCanBeDeserialized : HttpProblemType
{
	public HttpProblemTypeThatCanBeDeserialized(
		Uri uri,
		HttpStatusCode? recommendedHttpStatusCode,
		string title,
		string description,
		HttpProblemTypeExtensionMember[] expectedExtensionMembers)
	: base(
		uri,
		recommendedHttpStatusCode,
		title,
		description,
		expectedExtensionMembers ?? [])
	{
	}

	class JsonReader : JsonConverter<HttpProblemTypeThatCanBeDeserialized>
	{
		public override HttpProblemTypeThatCanBeDeserialized Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			var data = HttpProblemTypeDataParser.Parse(ref reader, options);
			return new(
				data.Uri,
				data.RecommendedHttpStatusCode,
				data.Title,
				data.Description,
				data.ExpectedExtensionMembers);
		}

		public override void Write(Utf8JsonWriter writer, HttpProblemTypeThatCanBeDeserialized value, JsonSerializerOptions options)
		=> throw new NotImplementedException();
	}
}
