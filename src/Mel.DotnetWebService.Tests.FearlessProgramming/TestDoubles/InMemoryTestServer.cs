using System.Collections.Concurrent;
using Mel.DotnetWebService.Api.Concerns.ErrorHandling.Rfc9457.ErrorResponseRedaction;
using Mel.DotnetWebService.Tests.FearlessProgramming.Concerns.ConstrainedTypesLoading;
using Mel.DotnetWebService.CrossCuttingConcerns.Configurability;
using Mel.DotnetWebService.Tests.FearlessProgramming.TestSuites.WebServiceConcerns.ErrorHandling.Rfc9457;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.TestDoubles;

class InMemoryTestServer : WebApplicationFactory<Program>
{
	readonly ConcurrentDictionary<string, List<HttpResponseMessage>> _httpResponseMessagesByTestId;
	readonly Dictionary<string, string> _configurationSettingsOverwrite;
	readonly Lazy<HttpProblemTypeArchetype.Deserializable[]> _httpProblemTypes;
	readonly Lazy<OpenApiDocument> _openApiDocument;
	public TestFriendlyHttpClient HttpClient => CreateHttpClient();
	public OpenApiDocument OpenApiDocument => _openApiDocument.Value;

	static InMemoryTestServer()
	{
		ConstrainedTypesLoader.LoadConstrainedTypesFromExecutingAssemblyIfNecessary();
	}

	InMemoryTestServer(Dictionary<string, string> configurationSettingsOverwrite)
	{
		_httpResponseMessagesByTestId = new ConcurrentDictionary<string, List<HttpResponseMessage>>();
		_configurationSettingsOverwrite = configurationSettingsOverwrite;
		_httpProblemTypes = new Lazy<HttpProblemTypeArchetype.Deserializable[]>(() =>
		{
			var httpProblemTypesAsHttpResponse = HttpClient.GetAsync("api/v1/http-problem-types")
				.GetAwaiter()
				.GetResult();
			var httpProblemTypes = httpProblemTypesAsHttpResponse.ToResponseObject<HttpProblemTypeArchetype.Deserializable[]>()
				.GetAwaiter()
				.GetResult();
			return httpProblemTypes;
		});
		_openApiDocument = new Lazy<OpenApiDocument>(() =>
		{
			var documentAsHttpResponse = HttpClient.GetAsync("/openapi/v1.json")
				.GetAwaiter()
				.GetResult();
			using var documentAsStream = documentAsHttpResponse.Content.ReadAsStream();
			var document = OpenApiDocument.LoadAsync(documentAsStream)
				.GetAwaiter()
				.GetResult();

			return document.Document ?? throw new InvalidOperationException("Failed to parse OpenAPI document.");
		});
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

	public TestFriendlyHttpClient CreateHttpClient()
	{
		var httpClient = CreateDefaultClient();

		var httpResponseMessagesInvolvedInCurrentTest = new List<HttpResponseMessage>();
		_httpResponseMessagesByTestId.TryAdd(TestContext.CurrentContext.Test.ID, httpResponseMessagesInvolvedInCurrentTest);

		return TestFriendlyHttpClient.ThatStoresHttpResponseMessages(
			httpClient,
			httpResponseMessagesInvolvedInCurrentTest);
	}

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
