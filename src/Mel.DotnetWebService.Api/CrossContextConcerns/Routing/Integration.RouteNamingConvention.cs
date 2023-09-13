using Mel.DotnetWebService.Api.CrossContextConcerns.Routing.RouteNamingConvention;
using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace Mel.DotnetWebService.Api.CrossContextConcerns.Routing;

partial class Integration
{
	public static class RouteNamingConvention
	{
		public static readonly RouteTokenTransformerConvention KebabCaseTransformerConvention = new RouteTokenTransformerConvention(new KebabCaseParameterTransformer());
	}
}
