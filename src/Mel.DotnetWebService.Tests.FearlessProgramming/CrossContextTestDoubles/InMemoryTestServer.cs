using System.Collections.Concurrent;
using Mel.DotnetWebService.Api.CrossContextConcerns.ErrorHandling.Rfc9457.ErrorResponseRedaction;
using Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.InMemoryTestServerConfiguration.FailingTestFeedback;
using Mel.DotnetWebService.Tests.FearlessProgramming.TestSuites.WebServiceConcerns.ErrorHandling.Rfc9457;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextTestDoubles;

class InMemoryTestServer : WebApplicationFactory<Program>
{
	readonly ConcurrentDictionary<string, List<HttpResponseMessage>> _httpResponseMessagesByTestId;
	readonly DeploymentEnvironment _deploymentEnvironment;
	readonly Lazy<HttpProblemType[]> _httpProblemTypes;
	readonly Lazy<OpenApiDocument> _openApiDocument;
	public OpenApiDocument OpenApiDocument => _openApiDocument.Value;
	public CrossContextConcerns.InMemoryTestServerConfiguration.FailingTestFeedback.TestFriendlyHttpClient HttpClient => CreateTestFriendlyHttpClient();

	static InMemoryTestServer()
	{
		CrossContextConcerns.ConstrainedTypes.Integration.TypesLoading.LoadConstrainedTypesFromExecutingAssemblyIfNecessary();
	}

	InMemoryTestServer(DeploymentEnvironment deploymentEnvironment)
	{
		_httpResponseMessagesByTestId = new ConcurrentDictionary<string, List<HttpResponseMessage>>();
		_deploymentEnvironment = deploymentEnvironment;

		var testFriendlyHttpClient = CreateTestFriendlyHttpClient();
		_httpProblemTypes = new Lazy<HttpProblemType[]>(() => CrossContextConcerns.InMemoryTestServerConfiguration.Integration.ErrorHandling.QueryListOfHttpProblemTypes(testFriendlyHttpClient));
		_openApiDocument = new Lazy<OpenApiDocument>(() => CrossContextConcerns.InMemoryTestServerConfiguration.Integration.ApiDescription.QueryApiV1OpenApiDocument(testFriendlyHttpClient));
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

	TestFriendlyHttpClient CreateTestFriendlyHttpClient()
	=> CrossContextConcerns.InMemoryTestServerConfiguration.Integration.FailingTestFeedback.CreateTestFriendlyHttpClient(
		CreateDefaultClient(),
		_httpResponseMessagesByTestId);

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

	public OpenApiOperation GetRouteDocumentation<TController>(string controllerMethod, HttpMethod httpMethod)
	=> GetRouteDocumentationFromDocumentPath<TController>(
		$"/{TestFriendlyHttpClient.BuildRequestUri<TController>(controllerMethod)}",
		httpMethod);

	public OpenApiOperation GetRouteDocumentation<TController>(string controllerMethod, string routeSuffix, HttpMethod httpMethod)
	=> GetRouteDocumentationFromDocumentPath<TController>(
		$"/{TestFriendlyHttpClient.BuildRequestUri<TController>(controllerMethod)}{routeSuffix}",
		httpMethod);

	OpenApiOperation GetRouteDocumentationFromDocumentPath<TController>(string openApiDocumentPath, HttpMethod httpMethod)
	=> OpenApiDocument.Paths[openApiDocumentPath].Operations[httpMethod];
}
