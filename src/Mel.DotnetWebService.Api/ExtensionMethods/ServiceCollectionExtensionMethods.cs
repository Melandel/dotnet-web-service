namespace Mel.DotnetWebService.Api.ExtensionMethods;

static class ServiceCollectionExtensionMethods
{
	public static IServiceCollection AddCustomControllers(this IServiceCollection services)
	{
		services.AddControllers();
		services
			.ConfigureOptions<CrossContextConcerns.Routing.RouteNamingConvention.UseKebabCaseAsRouteNamingConvention>()
			.ConfigureOptions<CrossContextConcerns.DataValidity.ConstrainedTypes.ModelBinding.ProcessConstrainedTypesExactlyLikeTheirRootType>()
			.ConfigureOptions<CrossContextConcerns.DataValidity.ConstrainedTypes.Serialization.ProcessConstrainedTypesExactlyLikeTheirRootType>();

		return services;
	}

	public static IServiceCollection AddCustomSerializationSettings(this IServiceCollection services)
	{
		services.ConfigureOptions<CrossContextConcerns.EnumsHandling.IntegerToEnumTypeProhibition.Serialization.ProhibitIntegerToEnumTypeSerializationAttribute>();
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
			.ConfigureOptions<CrossContextConcerns.ApiDescription.DataExamples.AddExamplesToNativeValueTypeSchemas>()
			.ConfigureOptions<CrossContextConcerns.Versioning.ApiDescription.CreateOneDocumentForEachApiVersion>()
			.ConfigureOpenApiForConstrainedTypes()
			.ConfigureOptions<CrossContextConcerns.EnumsHandling.ApiDescription.DescribeEnumTypesUsingStringsInsteadOfInts>()
			.ConfigureOptions<CrossContextConcerns.EnumsHandling.ApiDescription.RemoveTechnicalDefaultEnumValueFromDocumentedEnumValues>();

#pragma warning restore AV0025 // Missing OpenAPI document description

		return services;
	}

	public static IServiceCollection ConfigureOpenApiForConstrainedTypes(this IServiceCollection services)
	{
		services.AddSingleton<CrossContextConcerns.DataValidity.ConstrainedTypes.ApiDescription.ConstrainedTypeComponentNameProvider>();
		services.ConfigureOptions<CrossContextConcerns.DataValidity.ConstrainedTypes.ApiDescription.ProcessConstrainedTypesExactlyLikeTheirRootType>();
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
		services.AddScoped<CrossContextConcerns.ErrorHandling.Rfc9457.HttpProblemTypes.HttpProblemTypeProvider>();
		services.AddHttpContextAccessor();
		return services;
	}
}
