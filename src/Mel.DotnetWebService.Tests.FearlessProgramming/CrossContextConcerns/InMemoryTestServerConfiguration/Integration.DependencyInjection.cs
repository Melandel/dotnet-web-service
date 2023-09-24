using Microsoft.Extensions.DependencyInjection;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.InMemoryTestServerConfiguration;

static partial class Integration
{
	public static class DependencyInjection
	{
		public static IServiceCollection AddControllerToServiceCollection<TController>(IServiceCollection services)
			where TController : Microsoft.AspNetCore.Mvc.ControllerBase
		{
			if (services is null)
			{
				return null;
			}

			var partManager = (Microsoft.AspNetCore.Mvc.ApplicationParts.ApplicationPartManager)services
				.Last(descriptor => descriptor.ServiceType == typeof(Microsoft.AspNetCore.Mvc.ApplicationParts.ApplicationPartManager))
				.ImplementationInstance;

			partManager.FeatureProviders.Add(new ControllersConfiguration.ApplicationFeatureProviderThatAddsController<TController>());

			return services;
		}
	}
}
