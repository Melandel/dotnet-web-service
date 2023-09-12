using Mel.DotnetWebService.CrossCuttingConcerns.DataValidity.ConstrainedTypes;
using Microsoft.AspNetCore.Mvc;

namespace Mel.DotnetWebService.Api.Controllers;

[ApiController]
[CrossContextConcerns.ErrorHandling.Rfc9457.AccessToReceivingControllerContext.StoreReceivingControllerContextInsideHttpContext]
[CrossContextConcerns.EnumsHandling.IntegerToEnumTypeProhibition.ModelBinding.ProhibitIntegerToEnumTypeBinding]
[Route("api/v{version:apiVersion}/[controller]/[action]")]
public abstract class ApiController : ControllerBase
{
	protected HttpProblemTypeProvider HttpProblemTypeProvider => HttpContext.RequestServices.GetRequiredService<HttpProblemTypeProvider>();
}
