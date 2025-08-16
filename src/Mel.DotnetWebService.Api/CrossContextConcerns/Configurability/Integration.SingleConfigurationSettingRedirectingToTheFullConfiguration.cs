namespace Mel.DotnetWebService.Api.CrossContextConcerns.Configurability;

static partial class Integration
{
	public static class SingleConfigurationSettingRedirectingToTheFullConfiguration
	{
		public const string ConfigurationLocationMainIdentifier = nameof(ConfigurationLocationMainIdentifier);
		public const string ConfigurationLocationFallbackIdentifier = nameof(ConfigurationLocationFallbackIdentifier);
	}
}
