using Asp.Versioning;
using Microsoft.Extensions.Options;

namespace Mel.DotnetWebService.Api.CrossContextConcerns.Versioning.Routing;

public class ReadApiVersionFromUrlSegment : IConfigureNamedOptions<ApiVersioningOptions>
{
	public void Configure(string? name, ApiVersioningOptions options)
	=> Configure(options);

	public void Configure(ApiVersioningOptions options)
	{
		options.ApiVersionReader = new UrlSegmentApiVersionReader();
	}
}
