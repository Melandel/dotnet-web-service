namespace Mel.DotnetWebService.Api.CrossContextConcerns.ApiReferenceAndDocumentationInterface;

static partial class Integration
{
	public static class AccessToUI
	{
		// 👇 The route ends with a slash.
		//   Justification: Scalar auto redirects from /scalar to /scalar/ to resolve relative paths correctly.
		//   Source: https://github.com/scalar/scalar/issues/4362
		public const string Route = "/reference/";
	}
}
