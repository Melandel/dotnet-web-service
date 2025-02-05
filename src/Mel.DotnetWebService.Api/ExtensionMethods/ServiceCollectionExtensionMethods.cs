using Mel.DotnetWebService.Api.Concerns.ErrorHandling.Rfc9457.HttpProblemTypes;

namespace Mel.DotnetWebService.Api.ExtensionMethods;

static class ServiceCollectionExtensionMethods
{
	public static IServiceCollection AddCustomControllers(this IServiceCollection services)
	{
		services.AddControllers();
		services
			.ConfigureOptions<Concerns.Routing.RouteNamingConvention.UseKebabCaseAsRouteNamingConvention>()
			.ConfigureOptions<Concerns.DataValidity.ConstrainedTypes.ModelBinding.ProcessConstrainedTypesExactlyLikeTheirRootType>()
			.ConfigureOptions<Concerns.DataValidity.ConstrainedTypes.Serialization.ProcessConstrainedTypesExactlyLikeTheirRootType>();

		return services;
	}

	public static IServiceCollection AddCustomSerializationSettings(this IServiceCollection services)
	{
		services.ConfigureOptions<Concerns.EnumsHandling.IntegerToEnumTypeProhibition.Serialization.ProhibitIntegerToEnumTypeSerializationAttribute>();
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
			.ConfigureOptions<Concerns.ApiDescription.DataExamples.AddExamplesToNativeValueTypeSchemas>()
			.ConfigureOptions<Concerns.Versioning.ApiDescription.CreateOneDocumentForEachApiVersion>()
			.ConfigureOpenApiForConstrainedTypes()
			.ConfigureOptions<Concerns.EnumsHandling.ApiDescription.DescribeEnumTypesUsingStringsInsteadOfInts>()
			.ConfigureOptions<Concerns.EnumsHandling.ApiDescription.RemoveTechnicalDefaultEnumValueFromDocumentedEnumValues>();

#pragma warning restore AV0025 // Missing OpenAPI document description

		return services;
	}

	public static IServiceCollection ConfigureOpenApiForConstrainedTypes(this IServiceCollection services)
	{
		services.AddSingleton<Concerns.DataValidity.ConstrainedTypes.ApiDescription.ConstrainedTypeComponentNameProvider>();
		services.ConfigureOptions<Concerns.DataValidity.ConstrainedTypes.ApiDescription.ProcessConstrainedTypesExactlyLikeTheirRootType>();
		return services;
	}

	public static IServiceCollection AddCustomExceptionHandlingCompliantWithRfc9457(this IServiceCollection services)
	{
		services.AddProblemDetails();
		services.AddAccessToHttpProblemTypeProviderFromReceivingControllerAndErrorHandlingMiddleware();
		return services;
	}

	public static IServiceCollection AddAccessToHttpProblemTypeProviderFromReceivingControllerAndErrorHandlingMiddleware(this IServiceCollection services)
	{
		services.AddScoped<HttpProblemTypeProvider>();
		services.AddHttpContextAccessor();
		return services;
	}
}
