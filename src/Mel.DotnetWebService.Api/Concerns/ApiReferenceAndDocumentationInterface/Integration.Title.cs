using Scalar.AspNetCore;

namespace Mel.DotnetWebService.Api.Concerns.ApiReferenceAndDocumentationInterface;

static partial class Integration
{
	public static class Title
	{
		public static ScalarOptions Configure(ScalarOptions options)
		=> options.WithTitle($"{Concerns.ApiDescription.Integration.WebServiceMetadataDocumentation.Title} API Reference");
	}
}
