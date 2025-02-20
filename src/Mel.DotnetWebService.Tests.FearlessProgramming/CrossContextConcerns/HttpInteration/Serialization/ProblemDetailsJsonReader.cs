using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.HttpInteration.Serialization;

public sealed class ProblemDetailsJsonReader : JsonConverter<ProblemDetails>
{
	public override ProblemDetails Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	=> ConvertExtensionValuesAwayFromJsonElementType(
		JsonSerializer.Deserialize<ProblemDetails>(ref reader, RemoveSelfFromConverters(options)));

	static ProblemDetails ConvertExtensionValuesAwayFromJsonElementType(ProblemDetails problemDetails)
	{
		var extensions = problemDetails.Extensions;

		foreach (var extensionKey in extensions.Keys)
		{
			if (extensions[extensionKey] is JsonElement jsonElement)
			{
				extensions[extensionKey] = ConvertValue(jsonElement);
			}
		}

		return problemDetails;
	}

	static object ConvertValue(JsonElement element)
	{
		return element.ValueKind switch
		{
			JsonValueKind.String => element.GetString(),
			JsonValueKind.Number => element.TryGetInt32(out var i)
				? i
				: element.TryGetInt64(out var l)
					? l
					: element.GetDouble(),
			JsonValueKind.True => true,
			JsonValueKind.False => false,
			JsonValueKind.Null => null,
			JsonValueKind.Array => element.EnumerateArray().Select(ConvertValue).ToArray(),
			JsonValueKind.Object => element.EnumerateObject().ToDictionary(property => property.Name, property => ConvertValue(property.Value)),
			_ => null
		};
	}

	static JsonSerializerOptions RemoveSelfFromConverters(JsonSerializerOptions options)
	{
		var withoutSelf = new JsonSerializerOptions(options);
		for (var i = withoutSelf.Converters.Count-1; i >= 0; i--)
		{
			if (withoutSelf.Converters[i].GetType() == typeof(ProblemDetailsJsonReader))
			{
				withoutSelf.Converters.RemoveAt(i);
			}
		}

		return withoutSelf;
	}

	public override void Write(Utf8JsonWriter writer, ProblemDetails value, JsonSerializerOptions options)
	=> throw new NotImplementedException();
}
