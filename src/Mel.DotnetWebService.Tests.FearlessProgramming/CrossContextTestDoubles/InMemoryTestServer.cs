using Mel.DotnetWebService.Api.CrossContextConcerns.ErrorHandling.ErrorResponseRedaction;
using Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.InMemoryTestServerConfiguration.FailingTestFeedback;
using Mel.DotnetWebService.Tests.FearlessProgramming.TestSuites.WebServiceConcerns.ErrorHandling.Rfc9457;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextTestDoubles;

class InMemoryTestServer : WebApplicationFactory<Program>
{
	readonly Dictionary<string, List<HttpResponseMessage>> _httpResponseMessagesByTestId;
	readonly DeploymentEnvironment _deploymentEnvironment;
	readonly Lazy<HttpProblemType[]> _httpProblemTypes;
	public CrossContextConcerns.InMemoryTestServerConfiguration.FailingTestFeedback.TestFriendlyHttpClient HttpClient
	=> CrossContextConcerns.InMemoryTestServerConfiguration.Integration.FailingTestFeedback.CreateTestFriendlyHttpClient(
		CreateDefaultClient(),
		_httpResponseMessagesByTestId);

	InMemoryTestServer(DeploymentEnvironment deploymentEnvironment)
	{
		_httpResponseMessagesByTestId = new Dictionary<string, List<HttpResponseMessage>>();
		_deploymentEnvironment = deploymentEnvironment;
		_httpProblemTypes = new Lazy<HttpProblemType[]>(() => CrossContextConcerns.InMemoryTestServerConfiguration.Integration.ErrorHandling.QueryListOfHttpProblemTypes(HttpClient));
	}
	protected override IHost CreateHost(IHostBuilder builder)
	{
		builder
			.UseEnvironment(_deploymentEnvironment.ToString())
			.ConfigureLogging(logging => logging.ClearProviders())
			.ConfigureServices(services =>
			{
				services
					.AddController<ControllerTestDoubles.StubbedEndpointsSpecificallyCreatedForTests>();

				services
					.AssertThatServiceIsNotInjected(
						WebServiceShould.Implementent_Rfc9457.TypeOfServiceThatShouldNotBeInjected,
						WebServiceShould.Implementent_Rfc9457.TestThatSpecificallyRequiresServiceNotInjected);
			});

		return base.CreateHost(builder);
	}

	public static InMemoryTestServer Create(DeploymentEnvironment deploymentEnvironment = DeploymentEnvironment.Production)
	=> new InMemoryTestServer(deploymentEnvironment);

	public async Task LogHttpResponseMessagesFrom(string testId)
	{
		if (_httpResponseMessagesByTestId.Remove(testId, out var httpResponseMessagesInvolvedInTheTest))
		{
			foreach (var httpResponseMessage in httpResponseMessagesInvolvedInTheTest)
			{
				TestContext.Out.WriteLine(await httpResponseMessage.Render());
			}
		}
	}

	public IReadOnlyCollection<string> HttpProblemTypeRoutes
	=> _httpProblemTypes.Value
		.Select(httpProblemType => httpProblemType.Uri.ToString())
		.ToArray();

	public HttpProblemType GetHttpProblemTypeByName(string httpProblemTypeName)
	=> _httpProblemTypes.Value
		.Single(httpProblemType => httpProblemType.Uri.ToString().EndsWith(httpProblemTypeName));
}
