using System.Net;
using System.Text.Json.Serialization;
using System.Text.Json;

namespace Mel.DotnetWebService.Api.CrossContextConcerns.ErrorHandling.Rfc9457.Serialization;

public class HttpStatusCodeConverter : JsonConverter<HttpStatusCode>
{
	public override HttpStatusCode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	=> throw new NotImplementedException("Unnecessary because Read is never supposed to be used.");

	public override void Write(Utf8JsonWriter writer, HttpStatusCode httpStatusCodeValue, JsonSerializerOptions options)
	=> writer.WriteNumberValue((int)httpStatusCodeValue);
}
