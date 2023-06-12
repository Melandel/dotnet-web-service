using Scalar.AspNetCore;

namespace Mel.DotnetWebService.Api.ExtensionMethods;

static class WebApplicationExtensionMethods
{
	public static WebApplication MapCustomScalarApiReference(this WebApplication app)
	{
		app.MapScalarApiReference(
			CrossContextConcerns.ApiReferenceAndDocumentationInterface.Integration.AccessToUI.Route,
			options =>
			{
				CrossContextConcerns.ApiReferenceAndDocumentationInterface.Integration.Title.Configure(options);
				CrossContextConcerns.ApiReferenceAndDocumentationInterface.Integration.FeaturedClientLibraries.Configure(options);
				CrossContextConcerns.ApiReferenceAndDocumentationInterface.Integration.DefaultHttpClient.Configure(options);
			});
		return app;
	}

	public static WebApplication UseCustomRewriter(this WebApplication app)
	{
		app.UseRewriter(CrossContextConcerns.ApiReferenceAndDocumentationInterface.Integration.Routing.RewriteCommonlyUsedDefaultApiRoutePatternsIntoApiDocumentationUiRoute);
		return app;
	}
}
