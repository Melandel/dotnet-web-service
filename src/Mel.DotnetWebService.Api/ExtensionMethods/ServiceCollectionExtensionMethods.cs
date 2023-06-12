namespace Mel.DotnetWebService.Api.ExtensionMethods;

static class ServiceCollectionExtensionMethods
{
	public static IServiceCollection AddCustomControllers(this IServiceCollection services)
	{
		services.AddControllers();
		services.ConfigureOptions<Concerns.Routing.RouteNamingConvention.UseKebabCaseAsRouteNamingConvention>();

		return services;
	}

	public static IServiceCollection AddCustomApiVersioningAndCustomOpenApi(this IServiceCollection services)
	{
		var apiVersioningBuilder = services.AddApiVersioning();
		services
			.ConfigureOptions<Concerns.Versioning.Routing.UseApiVersionInUris>()
			.ConfigureOptions<Concerns.Versioning.Routing.ReadApiVersionFromUrlSegment>()
			.ConfigureOptions<Concerns.Versioning.HttpResponseHeaders.WriteApiSupportedAndDeprecatedVersions>();

#pragma warning disable AV0025 // Missing OpenAPI document description
		apiVersioningBuilder
			.AddMvc()
			.AddApiExplorer()
			.AddOpenApi();

		services
			.ConfigureOptions<Concerns.ApiDescription.WebServiceMetadataDocumentation.ProvideWebServiceWithTitleAndDescription>()
			.ConfigureOptions<Concerns.Versioning.ApiDescription.CreateOneDocumentForEachApiVersion>();
#pragma warning restore AV0025 // Missing OpenAPI document description

		return services;
	}
}
