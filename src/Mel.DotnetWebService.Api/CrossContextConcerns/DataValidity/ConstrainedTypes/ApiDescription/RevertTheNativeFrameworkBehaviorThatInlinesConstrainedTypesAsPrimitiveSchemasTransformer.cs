using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using Mel.DotnetWebService.CrossCuttingConcerns.DataValidity.ConstrainedTypes.Runtime;
using System.Collections;
using System.Text.Json.Nodes;
using Mel.DotnetWebService.CrossCuttingConcerns.ExtensionMethods;

namespace Mel.DotnetWebService.Api.CrossContextConcerns.DataValidity.ConstrainedTypes.ApiDescription;

public sealed class RevertTheNativeFrameworkBehaviorThatInlinesConstrainedTypesAsPrimitiveSchemasTransformer
: IOpenApiOperationTransformer
{
	readonly ConstrainedTypeComponentNameProvider _constrainedTypeComponentNameProvider;

	public RevertTheNativeFrameworkBehaviorThatInlinesConstrainedTypesAsPrimitiveSchemasTransformer(ConstrainedTypeComponentNameProvider constrainedTypeComponentNameProvider)
	{
		_constrainedTypeComponentNameProvider = constrainedTypeComponentNameProvider;
	}

	public async Task TransformAsync(OpenApiOperation operation, OpenApiOperationTransformerContext context, CancellationToken cancellationToken)
	{
		if (context.Description.ActionDescriptor is not ControllerActionDescriptor action)
		{
			return;
		}

		var actionParameters = context.Description.ParameterDescriptions;
		foreach (var apiParameter in actionParameters)
		{
			var type = apiParameter.ModelMetadata?.ModelType;

			if (type is null || !ConstrainedTypeInfos.TryGet(type, out var constrainedTypeInfo))
			{
				continue;
			}

			if (operation.Parameters is null)
			{
				continue;
			}

			var parameter = operation.Parameters.FirstOrDefault(p => p.Name == apiParameter.Name);
			if (parameter is null)
			{
				continue;
			}

			var index = operation.Parameters.IndexOf(parameter);
			operation.Parameters[index] = new OpenApiParameter
			{
				Name = parameter.Name,
				In = parameter.In,
				Required = parameter.Required,
				Description = parameter.Description,
				Style = parameter.Style,
				Explode = parameter.Explode,
				Schema = new OpenApiSchemaReference(GetComponentName(type), context.Document)
			};;
		}

		var requestBody = context.Description.ParameterDescriptions.Where(apiParameter => apiParameter.Source?.Id == "Body");
		foreach (var apiParameter in requestBody)
		{
			if (apiParameter.Source?.Id != "Body")
			{
				continue;
			}

			var type = apiParameter.ModelMetadata?.ModelType;
			if (type is null || !ConstrainedTypeInfos.TryGet(type, out var contrainedTypeInfo))
			{
				continue;
			}

			if (operation.RequestBody?.Content is null)
			{
				continue;
			}

			foreach (var mediaType in operation.RequestBody.Content.Values)
			{
				mediaType.Schema = new OpenApiSchemaReference(GetComponentName(type), context.Document);
			}
		}

		var responses = context.Description.SupportedResponseTypes;
		foreach (var responseType in responses)
		{
			var type = responseType.Type;

			if (type is null || !ConstrainedTypeInfos.TryGet(type, out var contrainedTypeInfo))
			{
				continue;
			}

			if (operation.Responses is null)
			{
				continue;
			}

			if (!operation.Responses.TryGetValue(responseType.StatusCode.ToString(), out var response))
			{
				continue;
			}

			if (response.Content is null)
			{
				continue;
			}

			foreach (var mediaType in response.Content.Values)
			{
				mediaType.Schema = new OpenApiSchemaReference(GetComponentName(type), context.Document);
			}
		}
	}

	string GetComponentName(Type type)
	=> _constrainedTypeComponentNameProvider.GetUniqueComponentName(type);

	public static void Overwrite(OpenApiSchema schema, OpenApiSchema with, IList examples)
	{
		OverwriteNullableType(schema, with);

		schema.Type = with.Type;
		schema.Title = with.Title;
		schema.Description = with.Description;
		schema.Format = with.Format;
		schema.ReadOnly = with.ReadOnly;
		schema.WriteOnly = with.WriteOnly;
		schema.Deprecated = with.Deprecated;

		schema.Default = with.Default;
		schema.Enum = with.Enum;
		schema.Required = with.Required;

		schema.Properties = with.Properties;
		schema.Items = with.Items;
		schema.AdditionalProperties = with.AdditionalProperties;
		schema.AdditionalPropertiesAllowed = with.AdditionalPropertiesAllowed;

		schema.AllOf = with.AllOf;
		schema.AnyOf = with.AnyOf;
		schema.OneOf = with.OneOf;
		schema.Not = with.Not;

		schema.Minimum = with.Minimum;
		schema.Maximum = with.Maximum;
		schema.ExclusiveMinimum = with.ExclusiveMinimum;
		schema.ExclusiveMaximum = with.ExclusiveMaximum;
		schema.MultipleOf = with.MultipleOf;

		schema.MinLength = with.MinLength;
		schema.MaxLength = with.MaxLength;
		schema.Pattern = with.Pattern;

		schema.MinItems = with.MinItems;
		schema.MaxItems = with.MaxItems;
		schema.UniqueItems = with.UniqueItems;

		schema.MinProperties = with.MinProperties;
		schema.MaxProperties = with.MaxProperties;

		schema.ExternalDocs = with.ExternalDocs;
		schema.Xml = with.Xml;
		schema.Extensions = with.Extensions;

		schema.Discriminator = with.Discriminator;

		OverwriteExamples(schema, examples);
	}

	static void OverwriteExamples(OpenApiSchema schema, IList examples)
	{
		var jsonNodeExamples = new JsonNode[examples.Count];
		for (var i = 0; i < examples.Count; i++)
		{
			jsonNodeExamples[i] = JsonNode.Parse(examples[i].GetStringRepresentation())!;
		}
		schema.Examples = jsonNodeExamples;
	}

	static void OverwriteNullableType(OpenApiSchema schema, OpenApiSchema with)
	{
		bool withIsNullable = with.Type?.HasFlag(JsonSchemaType.Null) == true;
		bool schemaIsNullable = schema.Type?.HasFlag(JsonSchemaType.Null) == true;
		if (!schemaIsNullable && withIsNullable)
		{
			schema.Type |= JsonSchemaType.Null;
		}
		else if (schemaIsNullable && !withIsNullable)
		{
			schema.Type &= ~JsonSchemaType.Null;
		}
	}
}
