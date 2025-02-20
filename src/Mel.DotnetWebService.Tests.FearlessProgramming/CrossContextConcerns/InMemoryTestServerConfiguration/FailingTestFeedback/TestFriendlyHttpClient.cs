using Mel.DotnetWebService.Api.CrossContextConcerns.Routing.RouteNamingConvention;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.InMemoryTestServerConfiguration.FailingTestFeedback;

class TestFriendlyHttpClient : HttpClient
{
	readonly HttpClient _httpClient;
	readonly List<HttpResponseMessage> _httpResponseMessagesInvolvedCurrentTest;
	readonly Func<HttpResponseMessage, HttpResponseMessage> _keepTraceOf;
	static readonly KebabCaseConverter KebabCaseConverter = new KebabCaseConverter();
	TestFriendlyHttpClient(
		HttpClient httpClient,
		List<HttpResponseMessage> httpResponseMessagesInvolvedInCurrentTest)
	{
		_httpClient = httpClient;
		_httpResponseMessagesInvolvedCurrentTest = httpResponseMessagesInvolvedInCurrentTest;
		_keepTraceOf = httpResponseMessage => { _httpResponseMessagesInvolvedCurrentTest.Add(httpResponseMessage); return httpResponseMessage; };
	}

	public static TestFriendlyHttpClient ThatStoresHttpResponseMessages(HttpClient httpClient, List<HttpResponseMessage> httpResponseMessagesInvolvedInCurrentTest)
	{
		return new(httpClient, httpResponseMessagesInvolvedInCurrentTest);
	}

	public async Task<HttpResponseMessage> DeleteAsync<TController>(string controllerMethodName) => await DeleteAsync(BuildRequestUri<TController>(controllerMethodName));
	public async Task<HttpResponseMessage> DeleteAsync<TController>(string controllerMethodName, CancellationToken cancellationToken) => await DeleteAsync(BuildRequestUri<TController>(controllerMethodName), cancellationToken);
	public async Task<HttpResponseMessage> DeleteAsync<TController>(string controllerMethodName, string uriSuffix) => await DeleteAsync($"{BuildRequestUri<TController>(controllerMethodName)}{uriSuffix}");
	public async Task<HttpResponseMessage> DeleteAsync<TController>(string controllerMethodName, string uriSuffix, CancellationToken cancellationToken) => await DeleteAsync($"{BuildRequestUri<TController>(controllerMethodName)}{uriSuffix}", cancellationToken);
	public async Task<HttpResponseMessage> GetAsync<TController>(string controllerMethodName) => await GetAsync(BuildRequestUri<TController>(controllerMethodName));
	public async Task<HttpResponseMessage> GetAsync<TController>(string controllerMethodName, CancellationToken cancellationToken) => await GetAsync(BuildRequestUri<TController>(controllerMethodName), cancellationToken);
	public async Task<HttpResponseMessage> GetAsync<TController>(string controllerMethodName, string uriSuffix) => await GetAsync($"{BuildRequestUri<TController>(controllerMethodName)}{uriSuffix}");
	public async Task<HttpResponseMessage> GetAsync<TController>(string controllerMethodName, string uriSuffix, CancellationToken cancellationToken) => await GetAsync($"{BuildRequestUri<TController>(controllerMethodName)}{uriSuffix}", cancellationToken);
	public async Task<HttpResponseMessage> PatchAsync<TController>(string controllerMethodName, HttpContent content) => await PatchAsync(BuildRequestUri<TController>(controllerMethodName), content);
	public async Task<HttpResponseMessage> PatchAsync<TController>(string controllerMethodName, HttpContent content, CancellationToken cancellationToken) => await PatchAsync(BuildRequestUri<TController>(controllerMethodName), content, cancellationToken);
	public async Task<HttpResponseMessage> PatchAsync<TController>(string controllerMethodName, string uriSuffix, HttpContent content) => await PatchAsync($"{BuildRequestUri<TController>(controllerMethodName)}{uriSuffix}", content);
	public async Task<HttpResponseMessage> PatchAsync<TController>(string controllerMethodName, string uriSuffix, HttpContent content, CancellationToken cancellationToken) => await PatchAsync($"{BuildRequestUri<TController>(controllerMethodName)}{uriSuffix}", content, cancellationToken);
	public async Task<HttpResponseMessage> PostAsync<TController>(string controllerMethodName, HttpContent content) => await PostAsync(BuildRequestUri<TController>(controllerMethodName), content);
	public async Task<HttpResponseMessage> PostAsync<TController>(string controllerMethodName, HttpContent content, CancellationToken cancellationToken) => await PostAsync(BuildRequestUri<TController>(controllerMethodName), content, cancellationToken);
	public async Task<HttpResponseMessage> PostAsync<TController>(string controllerMethodName, string uriSuffix, HttpContent content) => await PostAsync($"{BuildRequestUri<TController>(controllerMethodName)}{uriSuffix}", content);
	public async Task<HttpResponseMessage> PostAsync<TController>(string controllerMethodName, string uriSuffix, HttpContent content, CancellationToken cancellationToken) => await PostAsync($"{BuildRequestUri<TController>(controllerMethodName)}{uriSuffix}", content, cancellationToken);
	public async Task<HttpResponseMessage> PutAsync<TController>(string controllerMethodName, HttpContent content) => await PutAsync(BuildRequestUri<TController>(controllerMethodName), content);
	public async Task<HttpResponseMessage> PutAsync<TController>(string controllerMethodName, HttpContent content, CancellationToken cancellationToken) => await PutAsync(BuildRequestUri<TController>(controllerMethodName), content, cancellationToken);
	public async Task<HttpResponseMessage> PutAsync<TController>(string controllerMethodName, string uriSuffix, HttpContent content) => await PutAsync($"{BuildRequestUri<TController>(controllerMethodName)}{uriSuffix}", content);
	public async Task<HttpResponseMessage> PutAsync<TController>(string controllerMethodName, string uriSuffix, HttpContent content, CancellationToken cancellationToken) => await PutAsync($"{BuildRequestUri<TController>(controllerMethodName)}{uriSuffix}", content, cancellationToken);
	public static string BuildRequestUri<TController>(string controllerMethodName)
	{
		var routeName = KebabCaseParameterTransformer.RemoveAnyHttpVerbPrefix(controllerMethodName);

		var requestUri = String.Format(
			"api/v1/{0}/{1}",
			KebabCaseConverter.Convert(typeof(TController).Name),
			KebabCaseConverter.Convert(routeName));

		return requestUri;
	}
	public new async Task<HttpResponseMessage> DeleteAsync(Uri requestUri)                                         => _keepTraceOf(await _httpClient.DeleteAsync(requestUri));
	public new async Task<HttpResponseMessage> DeleteAsync(string requestUri, CancellationToken cancellationToken) => _keepTraceOf(await _httpClient.DeleteAsync(requestUri, cancellationToken));
	public new async Task<HttpResponseMessage> DeleteAsync(string requestUri)                                      => _keepTraceOf(await _httpClient.DeleteAsync(requestUri));
	public new async Task<HttpResponseMessage> DeleteAsync(Uri requestUri, CancellationToken cancellationToken)    => _keepTraceOf(await _httpClient.DeleteAsync(requestUri, cancellationToken));

	public new async Task<HttpResponseMessage> GetAsync(string requestUri, HttpCompletionOption completionOption)                                      => _keepTraceOf(await _httpClient.GetAsync(requestUri, completionOption));
	public new async Task<HttpResponseMessage> GetAsync(string requestUri)                                                                             => _keepTraceOf(await _httpClient.GetAsync(requestUri));
	public new async Task<HttpResponseMessage> GetAsync(Uri requestUri, HttpCompletionOption completionOption, CancellationToken cancellationToken)    => _keepTraceOf(await _httpClient.GetAsync(requestUri, completionOption, cancellationToken));
	public new async Task<HttpResponseMessage> GetAsync(Uri requestUri, HttpCompletionOption completionOption)                                         => _keepTraceOf(await _httpClient.GetAsync(requestUri, completionOption));
	public new async Task<HttpResponseMessage> GetAsync(Uri requestUri)                                                                                => _keepTraceOf(await _httpClient.GetAsync(requestUri));
	public new async Task<HttpResponseMessage> GetAsync(string requestUri, CancellationToken cancellationToken)                                        => _keepTraceOf(await _httpClient.GetAsync(requestUri, cancellationToken));
	public new async Task<HttpResponseMessage> GetAsync(string requestUri, HttpCompletionOption completionOption, CancellationToken cancellationToken) => _keepTraceOf(await _httpClient.GetAsync(requestUri, completionOption, cancellationToken));
	public new async Task<HttpResponseMessage> GetAsync(Uri requestUri, CancellationToken cancellationToken)                                           => _keepTraceOf(await _httpClient.GetAsync(requestUri, cancellationToken));

	public new async Task<HttpResponseMessage> PatchAsync(string requestUri, HttpContent content, CancellationToken cancellationToken) => _keepTraceOf(await _httpClient.PatchAsync(requestUri, content, cancellationToken));
	public new async Task<HttpResponseMessage> PatchAsync(string requestUri, HttpContent content)                                      => _keepTraceOf(await _httpClient.PatchAsync(requestUri, content));
	public new async Task<HttpResponseMessage> PatchAsync(Uri requestUri, HttpContent content)                                         => _keepTraceOf(await _httpClient.PatchAsync(requestUri, content));
	public new async Task<HttpResponseMessage> PatchAsync(Uri requestUri, HttpContent content, CancellationToken cancellationToken)    => _keepTraceOf(await _httpClient.PatchAsync(requestUri, content, cancellationToken));

	public new async Task<HttpResponseMessage> PostAsync(string requestUri, HttpContent content)                                      => _keepTraceOf(await _httpClient.PostAsync(requestUri, content));
	public new async Task<HttpResponseMessage> PostAsync(string requestUri, HttpContent content, CancellationToken cancellationToken) => _keepTraceOf(await _httpClient.PostAsync(requestUri, content, cancellationToken));
	public new async Task<HttpResponseMessage> PostAsync(Uri requestUri, HttpContent content)                                         => _keepTraceOf(await _httpClient.PostAsync(requestUri, content));
	public new async Task<HttpResponseMessage> PostAsync(Uri requestUri, HttpContent content, CancellationToken cancellationToken)    => _keepTraceOf(await _httpClient.PostAsync(requestUri, content, cancellationToken));

	public new async Task<HttpResponseMessage> PutAsync(Uri requestUri, HttpContent content)                                         => _keepTraceOf(await _httpClient.PutAsync(requestUri, content));
	public new async Task<HttpResponseMessage> PutAsync(Uri requestUri, HttpContent content, CancellationToken cancellationToken)    => _keepTraceOf(await _httpClient.PutAsync(requestUri, content, cancellationToken));
	public new async Task<HttpResponseMessage> PutAsync(string requestUri, HttpContent content)                                      => _keepTraceOf(await _httpClient.PutAsync(requestUri, content));
	public new async Task<HttpResponseMessage> PutAsync(string requestUri, HttpContent content, CancellationToken cancellationToken) => _keepTraceOf(await _httpClient.PutAsync(requestUri, content, cancellationToken));

	public new HttpResponseMessage Send(HttpRequestMessage request, HttpCompletionOption completionOption, CancellationToken cancellationToken) => _keepTraceOf(_httpClient.Send(request, completionOption, cancellationToken));
	public new HttpResponseMessage Send(HttpRequestMessage request, CancellationToken cancellationToken)                                        => _keepTraceOf(_httpClient.Send(request, cancellationToken));
	public new HttpResponseMessage Send(HttpRequestMessage request, HttpCompletionOption completionOption)                                      => _keepTraceOf(_httpClient.Send(request, completionOption));
	public new HttpResponseMessage Send(HttpRequestMessage request)                                                                             => _keepTraceOf(_httpClient.Send(request));

	public new async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)                                        => _keepTraceOf(await _httpClient.SendAsync(request, cancellationToken));
	public new async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request)                                                                             => _keepTraceOf(await _httpClient.SendAsync(request));
	public new async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, HttpCompletionOption completionOption)                                      => _keepTraceOf(await _httpClient.SendAsync(request, completionOption));
	public new async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, HttpCompletionOption completionOption, CancellationToken cancellationToken) => _keepTraceOf(await _httpClient.SendAsync(request, completionOption, cancellationToken));
}
