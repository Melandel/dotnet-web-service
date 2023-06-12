using System.Text;
using Asp.Versioning.ApiExplorer;
using Scalar.AspNetCore;

namespace Mel.DotnetWebService.Api.CrossContextConcerns.Versioning;

static partial class Integration
{
	public static class ApiReferenceAndDocumentationInterface
	{
		public static ScalarOptions AddDocumentForEachApiVersion(ScalarOptions options, IApiVersionDescriptionProvider apiVersionDescriptionProvider)
		{
			var versionsFromLatestToEarliest = apiVersionDescriptionProvider
				.ApiVersionDescriptions
				.OrderByDescending(x => x.ApiVersion)
				.ToArray();

			for(var i = 0; i < versionsFromLatestToEarliest.Length; i++)
			{
				var apiVersion = versionsFromLatestToEarliest[i];
				var documentName = apiVersion.GroupName;
				var documentTitle = GetApiVersionedDocumentTitle(apiVersion);

				options.AddDocument(documentName, documentTitle, isDefault: i == 0);
			}

			return options;
		}

		public static string GetApiVersionedDocumentTitle(ApiVersionDescription apiVersionDescription)
		{
			var sb = new StringBuilder();
			sb.Append(CrossContextConcerns.ApiDescription.Integration.WebServiceMetadataDocumentation.Title);
			sb.Append(' ');
			sb.Append(apiVersionDescription.GroupName);
			if (apiVersionDescription.IsDeprecated)
			{
				sb.Append(" (Deprecated)");
			}

			return sb.ToString();
		}
	}
}
