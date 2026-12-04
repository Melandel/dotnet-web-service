namespace Mel.DotnetWebService.Tests.FearlessProgramming.ExtensionMethods;

static class ExceptionExtensionMethods
{
	public static void SuffixMessageWith(this Exception ex, string suffix)
	=> CrossContextConcerns.FailingTestFeedback.Integration.ExceptionEnrichments.AddSuffixToMessage(ex, suffix);
}
