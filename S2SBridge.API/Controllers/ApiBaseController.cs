using Microsoft.AspNetCore.Mvc;
using S2SBridge.Application.Common.Results;

namespace S2SBridge.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public abstract class ApiBaseController : ControllerBase
    {
        protected static ActionResult<T> ToActionResult<T>(ResultT<T> result)
        {
            if (result.IsSuccess)
                return new OkObjectResult(result.Value);

            return ToProblem(result.Error);
        }

        protected static ActionResult ToActionResult(Result result)
        {
            if (result.IsSuccess)
                return new OkResult();

            return ToProblem(result.Error);
        }

        private static ObjectResult ToProblem(IReadOnlyList<Error> errors)
        {
            var firstError = errors[0];

            var statusCode = firstError.Type switch
            {
                ErrorType.Validation => StatusCodes.Status400BadRequest,
                ErrorType.BadRequest => StatusCodes.Status400BadRequest,
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                _ => StatusCodes.Status500InternalServerError
            };

            var problem = new ProblemDetails
            {
                Status = statusCode,
                Title = firstError.Code,
                Detail = firstError.Description,
                Extensions =
                {
                    ["errors"] = errors
                }
            };

            return new ObjectResult(problem)
            {
                StatusCode = statusCode,
                ContentTypes = { "application/problem+json" }
            };
        }
    }
}

