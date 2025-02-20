using Microsoft.AspNetCore.Mvc.ModelBinding;
using Mel.DotnetWebService.CrossCuttingConcerns.DataValidity.ConstrainedTypes.Serialization;

namespace Mel.DotnetWebService.Api.CrossContextConcerns.DataValidity.ConstrainedTypes.ModelBinding;

public class ConstrainedTypeBinderProvider : IModelBinderProvider
{
	public IModelBinder GetBinder(ModelBinderProviderContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException(nameof(context));
		}

		if (ConstrainedTypeJsonConverter.IsAbleToConvert(context.Metadata.ModelType))
		{
			return new ConstrainedTypeModelBinder();
		}

		return null!;
	}
}
