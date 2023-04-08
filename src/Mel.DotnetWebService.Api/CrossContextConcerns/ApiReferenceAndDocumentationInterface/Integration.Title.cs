using Scalar.AspNetCore;

namespace Mel.DotnetWebService.Api.CrossContextConcerns.ApiReferenceAndDocumentationInterface;

static partial class Integration
{
	public static class Title
	{
		public static ScalarOptions Configure(ScalarOptions options)
		=> options.WithTitle($"{CrossContextConcerns.ApiDescription.Integration.WebServiceMetadataDocumentation.Title} API Reference");
	}
}
