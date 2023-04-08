using Scalar.AspNetCore;

namespace Mel.DotnetWebService.Api.CrossContextConcerns.ApiReferenceAndDocumentationInterface;

static partial class Integration
{
	public static class DefaultHttpClient
	{
		public static ScalarOptions Configure(ScalarOptions options)
		=> options.WithDefaultHttpClient(ScalarTarget.Shell, ScalarClient.Curl);
	}
}
