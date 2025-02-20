using Mel.DotnetWebService.Api.CrossContextConcerns.DataValidity.ConstrainedTypes.ApiDescription;
using Mel.DotnetWebService.CrossCuttingConcerns.DataValidity.ConstrainedTypes.Runtime;
using Microsoft.AspNetCore.OpenApi;

namespace Mel.DotnetWebService.Api.ExtensionMethods;

static class OpenApiOptionsExtensionMethods
{
	public static OpenApiOptions DescribeConstrainedTypesAsComponentsWithReferenceableSchema(this OpenApiOptions openApiOptions, ConstrainedTypeComponentNameProvider constrainedTypeComponentNameProvider)
	{
		openApiOptions.CreateSchemaReferenceId = jsonTypeInfo => ConstrainedTypeInfos.Include(jsonTypeInfo.Type)
			? constrainedTypeComponentNameProvider.GetUniqueComponentName(jsonTypeInfo.Type)
			: OpenApiOptions.CreateDefaultSchemaReferenceId(jsonTypeInfo);;
		return openApiOptions;
	}
}
