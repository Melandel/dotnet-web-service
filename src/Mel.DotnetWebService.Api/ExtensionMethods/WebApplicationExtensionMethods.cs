using Scalar.AspNetCore;

namespace Mel.DotnetWebService.Api.ExtensionMethods;

static class WebApplicationExtensionMethods
{
	public static WebApplication MapCustomScalarApiReference(this WebApplication webApplication)
	{
		webApplication.MapScalarApiReference(options =>
		{
			CrossContextConcerns.ApiReferenceAndDocumentationInterface.Integration.Title.Configure(options);
			CrossContextConcerns.ApiReferenceAndDocumentationInterface.Integration.FeaturedClientLibraries.Configure(options);
			CrossContextConcerns.ApiReferenceAndDocumentationInterface.Integration.DefaultHttpClient.Configure(options);
		});
		return webApplication;
	}
}
