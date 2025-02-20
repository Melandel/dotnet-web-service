using Asp.Versioning.ApiExplorer;
using Scalar.AspNetCore;

namespace Mel.DotnetWebService.Api.ExtensionMethods;

static class WebApplicationExtensionMethods
{
	public static WebApplication MapCustomOpenApi(this WebApplication app)
	{
		app.MapOpenApi().WithDocumentPerVersion();
		return app;
	}

	public static WebApplication MapCustomScalarApiReference(this WebApplication webApplication)
	{
		var apiVersionDescriptionProvider = webApplication.Services.GetRequiredService<IApiVersionDescriptionProvider>();

		webApplication.MapScalarApiReference(
			Concerns.ApiReferenceAndDocumentationInterface.Integration.AccessToUI.Route,
			options =>
			{
				Concerns.ApiReferenceAndDocumentationInterface.Integration.Title.Configure(options);
				Concerns.ApiReferenceAndDocumentationInterface.Integration.FeaturedClientLibraries.Configure(options);
				Concerns.ApiReferenceAndDocumentationInterface.Integration.DefaultHttpClient.Configure(options);
				Concerns.Versioning.Integration.ApiReferenceAndDocumentationInterface.AddDocumentForEachApiVersion(options, apiVersionDescriptionProvider);
			});

		return webApplication;
	}

	public static WebApplication UseCustomRewriter(this WebApplication app)
	{
		app.UseRewriter(Concerns.ApiReferenceAndDocumentationInterface.Integration.Routing.RewriteCommonlyUsedDefaultApiRoutePatternsIntoApiDocumentationUiRoute);
		return app;
	}

	public static WebApplication UseCustomControllers(this WebApplication app)
	{
		app.MapControllers();

		return app;
	}

	public static WebApplication UseCustomExceptionHandlingCompliantWithRfc9457(this WebApplication app)
	{
		app.UseMiddleware<Concerns.ErrorHandling.Rfc9457.ErrorResponseRedaction.ReturnProblemDetailsWhenExceptionIsThrown>();
		return app;
	}
}
