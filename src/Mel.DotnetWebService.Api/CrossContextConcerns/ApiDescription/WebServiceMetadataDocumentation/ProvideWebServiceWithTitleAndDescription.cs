using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.Options;

namespace Mel.DotnetWebService.Api.CrossContextConcerns.ApiDescription.WebServiceMetadataDocumentation;

public class ProvideWebServiceWithTitleAndDescription : IConfigureNamedOptions<OpenApiOptions>
{
	public void Configure(string? name, OpenApiOptions options)
	=> Configure(options);

	public void Configure(OpenApiOptions options)
	=> options.AddDocumentTransformer<TitleAndDescriptionDocumentTransformer>();
}
