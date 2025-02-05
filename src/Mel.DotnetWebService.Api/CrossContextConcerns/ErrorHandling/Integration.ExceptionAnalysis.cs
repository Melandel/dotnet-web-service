using Mel.DotnetWebService.Api.CrossContextConcerns.ErrorHandling.Rfc9457.ErrorResponseRedaction;

namespace Mel.DotnetWebService.Api.CrossContextConcerns.ErrorHandling;

static partial class Integration
{
	public static class ExceptionAnalysis
	{
		public static bool TryConvertingExceptionToHttpProblem(Exception exception, HttpContext httpContext, out HttpProblem httpProblem)
		{
			try
			{
				var baseApiUrl = new Uri($"{httpContext.Request.Scheme}://{httpContext.Request.Host.Value}/");
				var someFormOfRequestId = System.Diagnostics.Activity.Current?.Id ?? httpContext.TraceIdentifier;
				var someFormOfIdentifierForTheProblemOccurrence = new Uri(baseApiUrl, someFormOfRequestId);

				var httpProblemTypeProvider = httpContext.RequestServices.GetRequiredService<Rfc9457.HttpProblemTypes.HttpProblemTypeProvider>();
				var httpProblemType = httpProblemTypeProvider.GetDeveloperMistake();

				var httpProblemOccurrence = HttpProblemOccurrence.FromDeveloperMistakeInThisApi(
					id: someFormOfIdentifierForTheProblemOccurrence,
					apologeticStatement: "Oops! Something wrong happened on our side...",
					problemSpecificInformation: httpProblemType.DefiningSpecification.ExpectedExtensionMembers
						.ToDictionary<HttpProblemTypeExtensionMember, HttpProblemTypeExtensionMember, object>(
							keySelector: extensionMemberName => extensionMemberName,
							elementSelector: extensionMemberName => extensionMemberName switch
							{
								HttpProblemTypeExtensionMember.StackTrace => exception.GetStackTraceFromAllInnerExceptions(),
								HttpProblemTypeExtensionMember.ExceptionsTypes => exception.GetConcatenatedExceptionTypesFromAllInnerExceptions(),
								HttpProblemTypeExtensionMember.ExceptionsAggregatedMessages => exception.GetConcatenatedMessagesFromAllInnerExceptions(),
								HttpProblemTypeExtensionMember.ExceptionsAggregatedData => exception.GetConcatenatedDataFromAllInnerExceptions(),
								var extensionMemberRequiredButMissing => throw new NotImplementedException($"the extension member {extensionMemberRequiredButMissing} is not supported when a {httpProblemType.GetType().Name}-type problem occurs.")
							}));

				httpProblem = HttpProblem.From(httpProblemType, httpProblemOccurrence);
				return true;
			}
			catch
			{
				httpProblem = null!;
				return false;
			}
		}
	}
}
