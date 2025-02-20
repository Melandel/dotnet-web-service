using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.Options;

namespace Mel.DotnetWebService.Api.CrossContextConcerns.ApiDescription.DataExamples;

public class AddExamplesToNativeValueTypeSchemas : IConfigureNamedOptions<OpenApiOptions>
{
	public void Configure(string? name, OpenApiOptions options)
	=> Configure(options);

	public void Configure(OpenApiOptions options)
	=> options.AddSchemaTransformer<NativeValueTypeSchemaExamplesTransformer>();
}
