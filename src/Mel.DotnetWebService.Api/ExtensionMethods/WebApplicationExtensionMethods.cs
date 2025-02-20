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
			CrossContextConcerns.ApiReferenceAndDocumentationInterface.Integration.AccessToUI.Route,
			options =>
			{
				CrossContextConcerns.ApiReferenceAndDocumentationInterface.Integration.Title.Configure(options);
				CrossContextConcerns.ApiReferenceAndDocumentationInterface.Integration.FeaturedClientLibraries.Configure(options);
				CrossContextConcerns.ApiReferenceAndDocumentationInterface.Integration.DefaultHttpClient.Configure(options);
				CrossContextConcerns.Versioning.Integration.ApiReferenceAndDocumentationInterface.AddDocumentForEachApiVersion(options, apiVersionDescriptionProvider);
			});

		return webApplication;
	}

	public static WebApplication UseCustomRewriter(this WebApplication app)
	{
		app.UseRewriter(CrossContextConcerns.ApiReferenceAndDocumentationInterface.Integration.Routing.RewriteCommonlyUsedDefaultApiRoutePatternsIntoApiDocumentationUiRoute);
		return app;
	}

	public static WebApplication UseCustomControllers(this WebApplication app)
	{
		app.MapControllers();

		return app;
	}

	public static WebApplication UseCustomExceptionHandlingCompliantWithRfc9457(this WebApplication app)
	{
		app.UseMiddleware<CrossContextConcerns.ErrorHandling.Rfc9457.ErrorResponseRedaction.ReturnProblemDetailsWhenExceptionIsThrown>();
		return app;
	}
}
