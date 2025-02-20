using System.Text.Json;
using System.Text.Json.Serialization;
using Mel.DotnetWebService.Api.CrossContextConcerns.ErrorHandling.Rfc9457.ErrorResponseRedaction;
using Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.InMemoryTestServerConfiguration.ErrorHandling.Serialization;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextTestData.Archetypes;

public static class HttpProblemTypeArchetype
{
	[JsonConverter(typeof(JsonReader))]
	public record Deserializable
		: HttpProblemTypeThatCanBeDeserialized
	{
		public Deserializable(
			Uri uri,
			HttpStatusCode? recommendedHttpStatusCode,
			string title,
			string description,
			params HttpProblemTypeExtensionMember[] expectedExtensionMembers)
		: base(
			uri,
			recommendedHttpStatusCode,
			title,
			description,
			expectedExtensionMembers)
		{
		}

		class JsonReader : JsonConverter<Deserializable>
		{
			public override Deserializable Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
			{
				var data = CrossContextConcerns.InMemoryTestServerConfiguration.ErrorHandling.Serialization.HttpProblemTypeDataParser.Parse(ref reader, options);
				return new(
					data.Uri,
					data.RecommendedHttpStatusCode,
					data.Title,
					data.Description,
					data.ExpectedExtensionMembers);
			}

			public override void Write(Utf8JsonWriter writer, Deserializable value, JsonSerializerOptions options)
			=> throw new NotImplementedException();
		}
	}
}
