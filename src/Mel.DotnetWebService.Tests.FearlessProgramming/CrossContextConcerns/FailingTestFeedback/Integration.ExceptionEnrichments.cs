using System.Reflection;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.FailingTestFeedback;

static partial class Integration
{
	public static class ExceptionEnrichments
	{
		public static void AddSuffixToMessage(Exception ex, string suffix)
		=> ex.GetType()
			.GetField("_message", BindingFlags.Instance | BindingFlags.NonPublic)
			.SetValue(ex, $"{ex.Message}{Environment.NewLine}{suffix}");
	}
}
