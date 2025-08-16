using System.Collections.Concurrent;
using Mel.DotnetWebService.Api.CrossContextConcerns.ErrorHandling.Rfc9457.ErrorResponseRedaction;
using Mel.DotnetWebService.CrossCuttingConcerns.Configurability;
using Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.InMemoryTestServerConfiguration.FailingTestFeedback;
using Mel.DotnetWebService.Tests.FearlessProgramming.TestSuites.WebServiceConcerns.ErrorHandling.Rfc9457;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextTestDoubles;

class InMemoryTestServer : WebApplicationFactory<Program>
{
	readonly ConcurrentDictionary<string, List<HttpResponseMessage>> _httpResponseMessagesByTestId;
	readonly Dictionary<string, string> _configurationSettingsOverwrite;
	readonly Lazy<HttpProblemType[]> _httpProblemTypes;
	readonly Lazy<OpenApiDocument> _openApiDocument;
	public OpenApiDocument OpenApiDocument => _openApiDocument.Value;
	public CrossContextConcerns.InMemoryTestServerConfiguration.FailingTestFeedback.TestFriendlyHttpClient HttpClient => CreateTestFriendlyHttpClient();

	static InMemoryTestServer()
	{
		CrossContextConcerns.ConstrainedTypes.Integration.TypesLoading.LoadConstrainedTypesFromExecutingAssemblyIfNecessary();
	}

	InMemoryTestServer(Dictionary<string, string> configurationSettingsOverwrite)
	{
		_httpResponseMessagesByTestId = new ConcurrentDictionary<string, List<HttpResponseMessage>>();
		_configurationSettingsOverwrite = configurationSettingsOverwrite;

		var testFriendlyHttpClient = CreateTestFriendlyHttpClient();
		_httpProblemTypes = new Lazy<HttpProblemType[]>(() => CrossContextConcerns.InMemoryTestServerConfiguration.Integration.ErrorHandling.QueryListOfHttpProblemTypes(testFriendlyHttpClient));
		_openApiDocument = new Lazy<OpenApiDocument>(() => CrossContextConcerns.InMemoryTestServerConfiguration.Integration.ApiDescription.QueryApiV1OpenApiDocument(testFriendlyHttpClient));
	}
	protected override IHost CreateHost(IHostBuilder builder)
	{
		builder
			.ConfigureHostConfiguration(config => config.AddInMemoryCollection(_configurationSettingsOverwrite))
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

	public static InMemoryTestServer Create(DeploymentEnvironment hostEnvironment = null, Dictionary<string, string> fullConfigurationSettings = null)
	=> new InMemoryTestServer(BuildConfigurationSettingsOverwrite(hostEnvironment, fullConfigurationSettings));

	static Dictionary<string, string> BuildConfigurationSettingsOverwrite(DeploymentEnvironment hostEnvironment, Dictionary<string, string> fullConfigurationSettings)
	{
		var configurationSettingsOverwrite = new Dictionary<string, string>
		{
			{ DeploymentEnvironment.ConfigurationSettingKey, hostEnvironment ?? DeploymentEnvironment.Production }
		};

		if (fullConfigurationSettings is not null)
		{
			configurationSettingsOverwrite.Add(nameof(ConfigurationSettingsResolutionStatus), ConfigurationSettingsResolutionStatus.FullyResolved);

			foreach (var kvp in fullConfigurationSettings)
			{
				configurationSettingsOverwrite.Add(kvp.Key, kvp.Value);
			}
		}

		return configurationSettingsOverwrite;
	}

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
