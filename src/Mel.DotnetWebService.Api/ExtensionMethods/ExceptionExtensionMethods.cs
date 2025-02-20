using Mel.DotnetWebService.Api.CrossContextConcerns.ErrorHandling.Rfc9457.ErrorResponseRedaction;

namespace Mel.DotnetWebService.Api.ExtensionMethods;

static class ExceptionExtensionMethods
{
	public static bool TryConversionToHttpProblem(this Exception exception, HttpContext httpContext, out HttpProblem httpProblem)
	=> CrossContextConcerns.ErrorHandling.Integration.ExceptionAnalysis.TryConvertingExceptionToHttpProblem(exception, httpContext, out httpProblem);

	public static string GetStackTraceFromAllInnerExceptions(this Exception exception)
	=> CrossContextConcerns.ErrorHandling.Integration.ExceptionAnalysis.GetStackTraceFromAllInnerExceptions(exception);

	public static string GetConcatenatedExceptionTypesFromAllInnerExceptions(this Exception exception)
	=> CrossContextConcerns.ErrorHandling.Integration.ExceptionAnalysis.GetConcatenatedExceptionTypesFromAllInnerExceptions(exception);

	public static string GetConcatenatedMessagesFromAllInnerExceptions(this Exception exception)
	=> CrossContextConcerns.ErrorHandling.Integration.ExceptionAnalysis.GetConcatenatedMessagesFromAllInnerExceptions(exception);

	public static Dictionary<object, object?> GetConcatenatedDataFromAllInnerExceptions(this Exception exception)
	=> CrossContextConcerns.ErrorHandling.Integration.ExceptionAnalysis.GetConcatenatedDataFromAllInnerExceptions(exception);
}
