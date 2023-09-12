using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.Options;

namespace Mel.DotnetWebService.Api.CrossContextConcerns.EnumsHandling.ApiDescription;

class DescribeEnumTypesUsingStringsInsteadOfInts : IConfigureNamedOptions<JsonOptions>
{
	public void Configure(string? name, JsonOptions options)
	=> Configure(options);

	public void Configure(JsonOptions options)
	{
		options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
	}
}
