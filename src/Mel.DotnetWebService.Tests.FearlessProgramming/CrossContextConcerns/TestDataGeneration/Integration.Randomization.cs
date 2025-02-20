using System.Text;
using Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.TestDataGeneration.Randomization;
using NUnit.Framework.Interfaces;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.TestDataGeneration;

static partial class Integration
{
	public class Randomization
	{
		public const string RetryTestProperty = "Retry";
		public static void LogHintOnFailingTest()
		{
			if (TestContext.CurrentContext.Test.Properties.ContainsKey(RetryTestProperty))
			{
				return;
			}

			if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed
				&& RandomizedTestDataFeedbackProvider.TryRead(
					TestContext.CurrentContext.Test.ID,
					out var randomizedTestDataFeedback))
			{
				TestContext.Progress.WriteLine(
					BuildFailedTestUsingRandomizedDataFeedback(randomizedTestDataFeedback));
			}

			RandomizedTestDataFeedbackProvider.ForgetFeedbackTiedTo(TestContext.CurrentContext.Test.ID);
		}

		static string BuildFailedTestUsingRandomizedDataFeedback(string randomizedTestDataFeedback)
		=> new StringBuilder(3 * TestContext.CurrentContext.Test.FullName.Length)
			.AppendLine()
			.AppendLine($"{TestContext.CurrentContext.Test.FullName}")
			.AppendLine(new string('=', TestContext.CurrentContext.Test.FullName.Length))
			.AppendLine($"Failed using the following {nameof(Randomized)} Test Data")
			.AppendLine()
			.AppendLine(randomizedTestDataFeedback.IndentWith(new string(' ', 2)))
			.AppendLine()
			.ToString();
	}
}
