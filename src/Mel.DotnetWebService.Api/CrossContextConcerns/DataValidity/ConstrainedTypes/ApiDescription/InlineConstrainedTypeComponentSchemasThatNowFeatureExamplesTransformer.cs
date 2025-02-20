using System.Text.Json.Nodes;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Mel.DotnetWebService.Api.CrossContextConcerns.DataValidity.ConstrainedTypes.ApiDescription;

public sealed class InlineConstrainedTypeComponentSchemasThatNowFeatureExamplesTransformer : IOpenApiDocumentTransformer
{
	const string SchemaPrefix = "#/components/schemas/";
	const OpenApiSpecVersion OpenApiSpecVersion = OpenApiSpecVersion.OpenApi3_1;
	readonly ConstrainedTypeComponentNameProvider _constrainedTypeComponentNameProvider;

	public InlineConstrainedTypeComponentSchemasThatNowFeatureExamplesTransformer(ConstrainedTypeComponentNameProvider constrainedTypeComponentNameProvider)
	{
		_constrainedTypeComponentNameProvider = constrainedTypeComponentNameProvider;
	}

	public async Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
	{
		var json = await document.SerializeAsJsonAsync(OpenApiSpecVersion, cancellationToken);
		var root = JsonNode.Parse(json) ?? throw new InvalidOperationException($"Invalid {OpenApiSpecVersion} document.");
		if (root["components"]?["schemas"] is not JsonObject components)
		{
			return;
		}

		var constrainedTypeComponents = components
			.Select(x => x.Key)
			.Where(_constrainedTypeComponentNameProvider.HasProvided)
			.ToHashSet(StringComparer.Ordinal);
		if (constrainedTypeComponents.Count == 0)
		{
			return;
		}

		var definitions = components.ToDictionary(
			x => x.Key,
			x => x.Value?.DeepClone(),
			StringComparer.Ordinal);

		var expanded = new HashSet<string>(StringComparer.Ordinal);
		var resolving = new HashSet<string>(StringComparer.Ordinal);
		root = Transform(root, resolving, constrainedTypeComponents, definitions, expanded);
		foreach (var name in expanded)
		{
			components.Remove(name);
		}

		var result = OpenApiDocument.Parse(root!.ToJsonString(), "json");
		if (result.Document is null)
		{
			throw new InvalidOperationException("Failed to deserialize transformed OpenAPI document.");
		}

		CopyDocument(result.Document, document);
	}

	static JsonNode? Transform(JsonNode? node, HashSet<string> resolving, HashSet<string> constrainedTypeComponents, Dictionary<string, JsonNode?> definitions, HashSet<string> expanded)
	{
		if (node is null)
		{
			return null;
		}

		if (node is JsonArray array)
		{
			var result = new JsonArray();
			foreach (var item in array)
			{
				result.Add(Transform(item, resolving, constrainedTypeComponents, definitions, expanded));
			}

			return result;
		}

		if (node is not JsonObject obj)
		{
			return node.DeepClone();
		}

		if (obj["$ref"] is JsonValue refValue && refValue.TryGetValue<string>(out var reference) && reference.StartsWith(SchemaPrefix, StringComparison.Ordinal))
		{
			var name = Uri.UnescapeDataString(reference[SchemaPrefix.Length..]);

			if (constrainedTypeComponents.Contains(name) && definitions.TryGetValue(name, out var definition) && definition is not null)
			{
				// Prevent infinite recursion.
				if (!resolving.Add(name))
				{
					return obj.DeepClone();
				}

				try
				{
					var replacement = definition.DeepClone();

					if (replacement is JsonObject replacementObject)
					{
						foreach (var sibling in obj)
						{
							if (sibling.Key != "$ref")
							{
								replacementObject[sibling.Key] = sibling.Value?.DeepClone();
							}
						}
					}

					expanded.Add(name);

					return Transform(replacement, resolving, constrainedTypeComponents, definitions, expanded);
				}
				finally
				{
					resolving.Remove(name);
				}
			}
		}

		var transformed = new JsonObject();

		foreach (var property in obj)
		{
			transformed[property.Key] = Transform(property.Value, resolving, constrainedTypeComponents, definitions, expanded);
		}

		return transformed;
	}

	static void CopyDocument(OpenApiDocument source, OpenApiDocument destination)
	{
		destination.Info = source.Info;
		destination.Servers = source.Servers;
		destination.Paths = source.Paths;
		destination.Webhooks = source.Webhooks;
		destination.Components = source.Components;
		destination.Security = source.Security;
		destination.Tags = source.Tags;
		destination.ExternalDocs = source.ExternalDocs;
		destination.Extensions = source.Extensions;
		destination.JsonSchemaDialect = source.JsonSchemaDialect;
	}
}
