using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.Options;

namespace Mel.DotnetWebService.Api.CrossContextConcerns.Versioning.ApiDescription;

class CreateOneDocumentForEachApiVersion : IConfigureNamedOptions<OpenApiOptions>
{
	public void Configure(string? name, OpenApiOptions options)
	=> Configure(options);

	public void Configure(OpenApiOptions options)
	=> options.AddDocumentTransformer<VersionedApiDocumentTransformer>();
}
