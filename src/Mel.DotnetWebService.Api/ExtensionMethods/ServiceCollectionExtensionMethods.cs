namespace Mel.DotnetWebService.Api.ExtensionMethods;

static class ServiceCollectionExtensionMethods
{
	public static IServiceCollection AddCustomOpenApi(this IServiceCollection services)
	{
		services
			.AddOpenApi()
			.ConfigureOptions<Concerns.ApiDescription.WebServiceMetadataDocumentation.ProvideWebServiceWithTitleAndDescription>();

		return services;
	}

	public static IServiceCollection AddCustomControllers(this IServiceCollection services)
	{
		services.AddControllers();
		services.ConfigureOptions<Concerns.Routing.RouteNamingConvention.UseKebabCaseAsRouteNamingConvention>();

		return services;
	}
}
