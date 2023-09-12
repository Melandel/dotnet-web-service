using System.Net;
using System.Text.Json.Serialization;
using Mel.DotnetWebService.Api.CrossContextConcerns.ErrorHandling.Rfc9457.Serialization;

namespace Mel.DotnetWebService.Api.CrossContextConcerns.ErrorHandling.Rfc9457.ErrorResponseRedaction;

public abstract record HttpProblemType
{
	public Uri Uri { get; }

	[JsonConverter(typeof(HttpStatusCodeConverter))]
	public HttpStatusCode? RecommendedHttpStatusCode { get; }
	public string Title { get; }
	public HttpProblemTypeSpecification DefiningSpecification { get; }

	HttpProblemType(
		Uri uri,
		HttpStatusCode? recommendedHttpStatusCode,
		string title,
		HttpProblemTypeSpecification definingSpecification)
	{
		Uri = uri;
		RecommendedHttpStatusCode = recommendedHttpStatusCode;
		Title = title;
		DefiningSpecification = definingSpecification;
	}

	protected HttpProblemType(
		Uri uri,
		HttpStatusCode? recommendedHttpStatusCode,
		string title,
		string description,
		params HttpProblemTypeExtensionMember[] expectedExtensionMembers)
	: this(
		uri,
		recommendedHttpStatusCode,
		title,
		HttpProblemTypeSpecification.From(description, expectedExtensionMembers))
	{
	}
}
