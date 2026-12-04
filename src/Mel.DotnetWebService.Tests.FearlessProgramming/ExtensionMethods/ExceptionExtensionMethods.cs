namespace Mel.DotnetWebService.Tests.FearlessProgramming.ExtensionMethods;

static class ExceptionExtensionMethods
{
	public static void SuffixMessageWith(this Exception ex, string suffix)
	=> Concerns.FailingTestFeedback.Integration.ExceptionEnrichments.AddSuffixToMessage(ex, suffix);
}
