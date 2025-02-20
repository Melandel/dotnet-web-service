using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.ExtensionMethods;

static class ServiceCollectionExtensionMethods
{
	public static IServiceCollection AddController<TController>(this IServiceCollection services)
		where TController : Microsoft.AspNetCore.Mvc.ControllerBase
	=> CrossContextConcerns.InMemoryTestServerConfiguration.Integration.DependencyInjection.AddControllerToServiceCollection<TController>(services);

	public static IServiceCollection AssertThatServiceIsNotInjected(
		this IServiceCollection services,
		Type typeOfServiceThatShouldNotBeInjected,
		string testThatRequiresTheAbsenceOfTheService,
		[CallerFilePath] string callerFilePath = "",
		[CallerMemberName] string callerMethodeName = "")
	=> CrossContextConcerns.InMemoryTestServerConfiguration.Integration.DependencyInjection.AssertThatServiceIsNotInjected(
			services,
			typeOfServiceThatShouldNotBeInjected,
			testThatRequiresTheAbsenceOfTheService,
			callerFilePath,
			callerMethodeName);
}
