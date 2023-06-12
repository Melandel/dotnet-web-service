using Asp.Versioning.ApiExplorer;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Mel.DotnetWebService.Api.CrossContextConcerns.Versioning.ApiDescription;

class VersionedApiDocumentTransformer : IOpenApiDocumentTransformer
{
	readonly IApiVersionDescriptionProvider _apiVersionDescriptionProvider;
	public VersionedApiDocumentTransformer(IApiVersionDescriptionProvider apiVersionDescriptionProvider)
	{
		_apiVersionDescriptionProvider = apiVersionDescriptionProvider;
	}

	public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
	{
		var apiVersion = _apiVersionDescriptionProvider.ApiVersionDescriptions.First(versionDescription => versionDescription.GroupName == context.DocumentName);

		document.Info.Title = CrossContextConcerns.Versioning.Integration.ApiReferenceAndDocumentationInterface.GetApiVersionedDocumentTitle(apiVersion);
		document.Info.Description = $"{(apiVersion.IsDeprecated ? CrossContextConcerns.Versioning.Integration.ApiDescription.WebServiceDescriptionAddendumWhenVersionIsDeprecated : "")}{Environment.NewLine}{document.Info.Description}";
		document.Info.Version = apiVersion.ApiVersion.ToString();

		return Task.CompletedTask;
	}
}
