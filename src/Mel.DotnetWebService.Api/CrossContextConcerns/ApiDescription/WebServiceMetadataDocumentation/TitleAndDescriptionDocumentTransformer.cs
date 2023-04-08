using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Mel.DotnetWebService.Api.CrossContextConcerns.ApiDescription.WebServiceMetadataDocumentation;

class TitleAndDescriptionDocumentTransformer : IOpenApiDocumentTransformer
{
	public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
	{
		document.Info.Title = Integration.WebServiceMetadataDocumentation.Title;
		document.Info.Description = Integration.WebServiceMetadataDocumentation.Description;
		document.Info.Version = Integration.WebServiceMetadataDocumentation.Version;

		return Task.CompletedTask;
	}
}
