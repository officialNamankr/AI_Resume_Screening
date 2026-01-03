using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using TalentIQ.Authentication.Core.Shared;

namespace TalentIQ.Authentication.Api.Filters
{
    public class ModelStateResposneFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                var errors = context.ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                context.HttpContext.Items["ModelStateErrors"] = errors;
                //context.Result = new BadRequestResult();
                var response = new Response
                {
                    IsSuccess = false,
                    ErrorMessages = errors,
                    DisplayMessage = "Validation failed"
                };

                context.Result = new JsonResult(response)
                {
                    StatusCode = StatusCodes.Status400BadRequest
                };
            }
        }
        public void OnActionExecuted(ActionExecutedContext context) { }
    }
}
