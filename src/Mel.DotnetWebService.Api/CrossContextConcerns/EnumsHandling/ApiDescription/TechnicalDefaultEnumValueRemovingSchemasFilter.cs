using Mel.DotnetWebService.CrossCuttingConcerns.ExtensionMethods;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Mel.DotnetWebService.Api.CrossContextConcerns.EnumsHandling.ApiDescription;

class TechnicalDefaultEnumValueRemovingSchemasFilter : IOpenApiSchemaTransformer
{
	public Task TransformAsync(OpenApiSchema schema, OpenApiSchemaTransformerContext context, CancellationToken cancellationToken)
	{
		if (schema is OpenApiSchema openApiSchema && schema.Enum is [_, ..])
		{
			openApiSchema.Enum = schema.Enum
				.Where(jsonNode => !jsonNode.GetValue<string>().Matches(Integration.FailedOrSkippedDeserializationDetection.TechnicalDefaultEnumValue.Name))
				.ToList();
		}

		return Task.CompletedTask;
	}
}
