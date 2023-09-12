using Mel.DotnetWebService.Api.CrossContextConcerns.ErrorHandling.Rfc9457.ErrorResponseRedaction;

namespace Mel.DotnetWebService.Api.ExtensionMethods;

static class ExceptionExtensionMethods
{
	public static bool TryConversionToHttpProblem(this Exception exception, HttpContext httpContext, out HttpProblem httpProblem)
	=> CrossContextConcerns.ErrorHandling.Integration.ExceptionProcessing.TryConvertingExceptionToHttpProblem(exception, httpContext, out httpProblem);
}
