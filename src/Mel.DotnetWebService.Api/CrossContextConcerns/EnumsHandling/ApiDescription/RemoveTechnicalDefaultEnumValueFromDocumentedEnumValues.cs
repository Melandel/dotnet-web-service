using Asp.Versioning.OpenApi;
using Microsoft.Extensions.Options;

namespace Mel.DotnetWebService.Api.CrossContextConcerns.EnumsHandling.ApiDescription;

class RemoveTechnicalDefaultEnumValueFromDocumentedEnumValues : IConfigureNamedOptions<VersionedOpenApiOptions>
{
	public void Configure(string? name, VersionedOpenApiOptions options)
	=> Configure(options);

	public void Configure(VersionedOpenApiOptions options)
	{
		options.Document.AddSchemaTransformer<TechnicalDefaultEnumValueRemovingSchemasFilter>();
	}
}
