using Scalar.AspNetCore;

namespace Mel.DotnetWebService.Api.ExtensionMethods;

static class WebApplicationExtensionMethods
{
	public static WebApplication MapCustomScalarApiReference(this WebApplication webApplication)
	{
		webApplication.MapScalarApiReference(options =>
		{
			Concerns.ApiReferenceAndDocumentationInterface.Integration.Title.Configure(options);
			Concerns.ApiReferenceAndDocumentationInterface.Integration.FeaturedClientLibraries.Configure(options);
			Concerns.ApiReferenceAndDocumentationInterface.Integration.DefaultHttpClient.Configure(options);
		});
		return webApplication;
	}
}
