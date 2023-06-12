using Microsoft.AspNetCore.Rewrite;

namespace Mel.DotnetWebService.Api.CrossContextConcerns.ApiReferenceAndDocumentationInterface;

static partial class Integration
{
	public static class Routing
	{
		public static readonly string[] RoutePatternsThatAreCommonlyUsedAsDefaultApiRoute =
		[
			"^$",
			"^home$",
			"^home.html$",
			"^index.html$",
			"^swagger$",
			"^swagger/index.html$",
			"^docs$",
			"^api-docs$",
		];
		public static RewriteOptions RewriteCommonlyUsedDefaultApiRoutePatternsIntoApiDocumentationUiRoute
		{
			get
			{
				var rewriteOptions = new RewriteOptions();
				foreach (var routePattern in RoutePatternsThatAreCommonlyUsedAsDefaultApiRoute)
				{
					rewriteOptions.AddRedirect(routePattern, AccessToUI.Route);
				}

				return rewriteOptions;
			}
		}
	}
}
