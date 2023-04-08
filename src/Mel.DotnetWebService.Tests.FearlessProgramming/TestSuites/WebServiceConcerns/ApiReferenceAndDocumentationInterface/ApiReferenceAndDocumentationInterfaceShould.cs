namespace Mel.DotnetWebService.Tests.FearlessProgramming.TestSuites.WebServiceConcerns.ApiReferenceAndDocumentationInterface;

class ApiReferenceAndDocumentationInterfaceShould
{
	[Test]
	public async Task Appear_Without_Error_When_Querying_DocumentationInterface_Url()
	{
		// Arrange
		var testServer = InMemoryTestServer.Create();
		var client = testServer.HttpClient;
		var documentationInterfaceUrl = "/scalar/";

		// Act
		var httpResponse = await client.GetAsync(documentationInterfaceUrl);
		var responseContent = await httpResponse.GetContentAsString();

		// Assert
		using (Assert.EnterMultipleScope())
		{
			Assert.That(httpResponse.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
			Assert.That(responseContent, Is.Not.Null);
			Assert.That(responseContent, Does.Contain("<!DOCTYPE html>").IgnoreCase);
			Assert.That(responseContent, Does.Contain("API Reference</title>"));
			Assert.That(responseContent, Does.Not.Contain("Error when attempting to fetch resource"));
			Assert.That(responseContent, Does.Not.Contain("could not be loaded"));
		};
	}
};
