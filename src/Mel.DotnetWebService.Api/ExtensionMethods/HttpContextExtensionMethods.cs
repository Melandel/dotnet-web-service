using Mel.DotnetWebService.Api.CrossContextConcerns.ErrorHandling.ErrorResponseRedaction;
using Microsoft.AspNetCore.Mvc;

namespace Mel.DotnetWebService.Api.ExtensionMethods;

static class HttpContextExtensionMethods
{
	static public void StoreReceivingControllerContext(this HttpContext httpContext, ControllerContext controllerContext)
	=> CrossContextConcerns.ErrorHandling.Integration.AccessToReceivingControllerContext.StoreInside(controllerContext, httpContext);

	static public ControllerContext? RetrieveReceivingControllerContext(this HttpContext httpContext)
	=> CrossContextConcerns.ErrorHandling.Integration.AccessToReceivingControllerContext.RetrieveFrom(httpContext);

	static public async Task WriteErrorResponse(this HttpContext httpContext, HttpProblem problem)
	=> await CrossContextConcerns.ErrorHandling.Integration.ErrorResponseRedaction.Write(problem, httpContext);
}
