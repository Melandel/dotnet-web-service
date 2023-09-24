using Microsoft.Extensions.DependencyInjection;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.ExtensionMethods;

static class ServiceCollectionExtensionMethods
{
	public static IServiceCollection AddController<TController>(this IServiceCollection services)
		where TController : Microsoft.AspNetCore.Mvc.ControllerBase
	=> CrossContextConcerns.InMemoryTestServerConfiguration.Integration.DependencyInjection.AddControllerToServiceCollection<TController>(services);
}
