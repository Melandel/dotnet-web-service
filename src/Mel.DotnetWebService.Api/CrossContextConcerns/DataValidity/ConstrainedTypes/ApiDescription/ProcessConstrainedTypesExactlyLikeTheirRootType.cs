using Asp.Versioning.OpenApi;
using Microsoft.Extensions.Options;

namespace Mel.DotnetWebService.Api.CrossContextConcerns.DataValidity.ConstrainedTypes.ApiDescription;

class ProcessConstrainedTypesExactlyLikeTheirRootType : IConfigureNamedOptions<VersionedOpenApiOptions>
{
	readonly ConstrainedTypeComponentNameProvider _constrainedTypeComponentNameProvider;

	public ProcessConstrainedTypesExactlyLikeTheirRootType(ConstrainedTypeComponentNameProvider constrainedTypeComponentNameProvider)
	{
		_constrainedTypeComponentNameProvider = constrainedTypeComponentNameProvider;
	}

	public void Configure(string? name, VersionedOpenApiOptions options)
	=> Configure(options);

	public void Configure(VersionedOpenApiOptions options)
	{
		var openApiOptions = options.Document;

		openApiOptions
			.DescribeConstrainedTypesAsComponentsWithReferenceableSchema(_constrainedTypeComponentNameProvider)
			.AddOperationTransformer<RevertTheNativeFrameworkBehaviorThatInlinesConstrainedTypesAsPrimitiveSchemasTransformer>()
			.AddSchemaTransformer<DescribeConstrainedTypesAsPrimitiveTypesHavingExamplesTransformer>()
			.AddDocumentTransformer<InlineConstrainedTypeComponentSchemasThatNowFeatureExamplesTransformer>();
	}
}
