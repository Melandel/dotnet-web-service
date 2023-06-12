namespace Mel.DotnetWebService.Tests.FearlessProgramming.TestSuites.WebServiceConcerns.ApiReferenceAndDocumentationInterface;

class ApiReferenceAndDocumentationInterfaceShould
{
	static readonly InMemoryTestServer TestServer;
	static ApiReferenceAndDocumentationInterfaceShould() => TestServer = InMemoryTestServer.Create();
	static readonly string DocumentationInterfaceUrl = Api.Concerns.ApiReferenceAndDocumentationInterface.Integration.AccessToUI.Route;

	[Test]
	public async Task Appear_Without_Error_When_Querying_DocumentationInterface_Url()
	{
		// Arrange

		// Act
		var httpResponse = await TestServer.HttpClient.GetAsync(DocumentationInterfaceUrl);
		var responseContent = await httpResponse.GetContentAsString();

		// Assert
		using (Assert.EnterMultipleScope())
		{
			Assert.That(httpResponse.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
			Assert.That(responseContent, Is.Not.Null);
			Assert.That(httpResponse.Headers.Location, Is.Null);
			Assert.That(responseContent, Does.Contain("<!DOCTYPE html>").IgnoreCase);
			Assert.That(responseContent, Does.Contain("API Reference</title>"));
			Assert.That(responseContent, Does.Not.Contain("Error when attempting to fetch resource"));
			Assert.That(responseContent, Does.Not.Contain("could not be loaded"));
		};
	}

	[TestCaseSource(typeof(WebApiRoutes), nameof(WebApiRoutes.CommonlyUsedAsDefaultRoutes))]
	public async Task Appear_Without_Error_When_Querying_Commonly_Used_Default_Routes(string route)
	{
		// Arrange

		// Act
		var httpResponse = await TestServer.HttpClient.GetAsync(route);
		var responseContent = await httpResponse.GetContentAsString();

		// Assert
		using (Assert.EnterMultipleScope())
		{
			Assert.That(httpResponse.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.Redirect));
			Assert.That(httpResponse.Headers.GetValues("Location"), Is.EquivalentTo([ DocumentationInterfaceUrl ]));
		};
	}

	[TestCaseSource(typeof(WebApiRoutes), nameof(WebApiRoutes.InvalidRoutes))]
	public async Task Not_Appear_When_Querying_Invalid_Routes(string route)
	{
		// Arrange

		// Act
		var httpResponse = await TestServer.HttpClient.GetAsync(route);
		var responseContent = await httpResponse.GetContentAsString();

		// Assert
		Assert.That(httpResponse.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.NotFound));
	}
};
