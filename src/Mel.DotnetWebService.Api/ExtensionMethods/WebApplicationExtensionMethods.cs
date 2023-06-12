using Scalar.AspNetCore;

namespace Mel.DotnetWebService.Api.ExtensionMethods;

static class WebApplicationExtensionMethods
{
	public static WebApplication MapCustomScalarApiReference(this WebApplication webApplication)
	{
		webApplication.MapScalarApiReference(
			Concerns.ApiReferenceAndDocumentationInterface.Integration.AccessToUI.Route,
			options =>
			{
				Concerns.ApiReferenceAndDocumentationInterface.Integration.Title.Configure(options);
				Concerns.ApiReferenceAndDocumentationInterface.Integration.FeaturedClientLibraries.Configure(options);
				Concerns.ApiReferenceAndDocumentationInterface.Integration.DefaultHttpClient.Configure(options);
			});
		return webApplication;
	}

	public static WebApplication UseCustomRewriter(this WebApplication app)
	{
		app.UseRewriter(Concerns.ApiReferenceAndDocumentationInterface.Integration.Routing.RewriteCommonlyUsedDefaultApiRoutePatternsIntoApiDocumentationUiRoute);
		return app;
	}
}
