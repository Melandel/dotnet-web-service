using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Mel.DotnetWebService.Api.Concerns.ApiDescription.DataExamples;

class NativeValueTypeSchemaExamplesTransformer : IOpenApiSchemaTransformer
{
	public async Task TransformAsync(OpenApiSchema schema, OpenApiSchemaTransformerContext context, CancellationToken cancellationToken)
	{
		// TODO : ValidValueExamples.ForStringType, etc
	}
}
