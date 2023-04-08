using Scalar.AspNetCore;

namespace Mel.DotnetWebService.Api.CrossContextConcerns.ApiReferenceAndDocumentationInterface;

static partial class Integration
{
	public static class FeaturedClientLibraries
	{
		public static ScalarOptions Configure(ScalarOptions options)
		=> options
			.WithFeaturedClients(
				new(ScalarTarget.Shell, ScalarClient.Curl),
				new(ScalarTarget.JavaScript, ScalarClient.Fetch),
				new(ScalarTarget.CSharp, ScalarClient.HttpClient));
	}
}
