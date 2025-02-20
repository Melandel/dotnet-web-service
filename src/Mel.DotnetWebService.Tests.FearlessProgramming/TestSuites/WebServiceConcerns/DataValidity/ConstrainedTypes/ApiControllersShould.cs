using static Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextTestDoubles.ControllerTestDoubles;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.TestSuites.WebServiceConcerns.DataValidity.ConstrainedTypes;

class ApiControllersShould : TestSuiteUsingTestServer
{
	[Test]
	public async Task Receive_Guid_When_Guid_Is_Passed_As_HttpPostRequestBody()
	{
		// Arrange
		var validGuid = Some.Valid<Guid, NonEmptyGuid>();
		var controllerMethod = nameof(StubbedEndpointsSpecificallyCreatedForTests.PostGuidInsideBody);
		var payload = validGuid.GetStringRepresentation();

		// Act
		var httpResponse = await TestServer.HttpClient.PostAsync<StubbedEndpointsSpecificallyCreatedForTests>(
			controllerMethod,
			payload.ToJsonContent());

		// Assert
		using (Assert.EnterMultipleScope())
		{
		Assert.That(httpResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
		Assert.That(await httpResponse.ToResponseObject<Guid>(), Is.EqualTo(validGuid));
		}
	}

	[Test]
	public async Task Receive_CorrectlyDeserializedInput()
	=> await ConstrainedTypesModelBindingTestCases.Foo
		.ParallelForEachAsync(async (testCase, failingTestMessage, cancellationToken) =>
		{
			// Arrange
			var controllerMethod = testCase.PassThroughControllerMethodName;
			var payload = Some.Valid(testCase.PassThroughInputType).GetStringRepresentation();

			// Act
			var httpResponse = await TestServer.HttpClient.PostAsync<StubbedEndpointsSpecificallyCreatedForTests>(
				controllerMethod,
				payload.ToJsonContent(),
				cancellationToken);

			// Assert
			using (Assert.EnterMultipleScope())
			{
				Assert.That(httpResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), failingTestMessage);
				Assert.That(await httpResponse.GetContentAsString(), Is.EqualTo(payload), failingTestMessage);
			}
		});

	[Test]
	public async Task Receive_CorrectlyDeserializedInput_Inside_Body__WhenHttpVerbIs_Post__When_InputContains_ConstrainedType__As_PropertyOf_RootObject_From_StringWithDifferentPropertyOrder()
	{
		// Arrange
		var controllerMethod = nameof(StubbedEndpointsSpecificallyCreatedForTests.PostPositionalRecordContainingNonEmptyGuidInsideBody);
		var payloadAsObject = new ClassArchetype.PositionalRecordContainingANonEmptyGuid(
			"foo",
			NonEmptyGuid.ApplyConstraintsTo("ffabd9c8-dc4f-482f-9954-d6cd06816cc3"));
		var payloadAsStringWithPropertiesWrittenInDifferentOrder = "{\"SecondProperty\":\"ffabd9c8-dc4f-482f-9954-d6cd06816cc3\",\"FirstProperty\":\"foo\"}";

		// Act
		var httpResponse = await TestServer.HttpClient.PostAsync<StubbedEndpointsSpecificallyCreatedForTests>(
			controllerMethod,
			payloadAsStringWithPropertiesWrittenInDifferentOrder.ToJsonContent());

		// Assert
		using (Assert.EnterMultipleScope())
		{
			Assert.That(httpResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
			Assert.That(await httpResponse.GetContentAsString(), Is.EqualTo(payloadAsObject.GetStringRepresentation()));
		}
	}

	public class Return_CorrectlySerialized_Output
	{
		public class When_Output_Contains_ConstrainedType
		{
			public class As_RootObject
			{
			}
			public class As_APropertyOf_RootObject
			{
			}
		}
	}
}
