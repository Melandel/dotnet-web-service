namespace Mel.DotnetWebService.Api.ExtensionMethods;

static class ServiceCollectionExtensionMethods
{
	public static IServiceCollection AddCustomControllers(this IServiceCollection services)
	{
		services.AddControllers();
		services.ConfigureOptions<CrossContextConcerns.Routing.RouteNamingConvention.UseKebabCaseAsRouteNamingConvention>();

		return services;
	}

	public static IServiceCollection AddCustomApiVersioningAndCustomOpenApi(this IServiceCollection services)
	{
		var apiVersioningBuilder = services.AddApiVersioning();
		services
			.ConfigureOptions<CrossContextConcerns.Versioning.Routing.UseApiVersionInUris>()
			.ConfigureOptions<CrossContextConcerns.Versioning.Routing.ReadApiVersionFromUrlSegment>()
			.ConfigureOptions<CrossContextConcerns.Versioning.HttpResponseHeaders.WriteApiSupportedAndDeprecatedVersions>();

#pragma warning disable AV0025 // Missing OpenAPI document description
		apiVersioningBuilder
			.AddMvc()
			.AddApiExplorer()
			.AddOpenApi();

		services
			.ConfigureOptions<CrossContextConcerns.ApiDescription.WebServiceMetadataDocumentation.ProvideWebServiceWithTitleAndDescription>()
			.ConfigureOptions<CrossContextConcerns.Versioning.ApiDescription.CreateOneDocumentForEachApiVersion>();
#pragma warning restore AV0025 // Missing OpenAPI document description

		return services;
	}
}
