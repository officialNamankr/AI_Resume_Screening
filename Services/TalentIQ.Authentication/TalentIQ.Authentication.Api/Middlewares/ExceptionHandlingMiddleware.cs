using System.Net;
using System.Text.Json;
using TalentIQ.Authentication.Core.Shared;

namespace TalentIQ.Authentication.Api.Middlewares
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        public ExceptionHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }
            
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                // Handle unhandled exceptions
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";
                var response = new Response
                {
                    IsSuccess = false,
                    ErrorMessages = new List<string> { ex.Message },
                    DisplayMessage = "An unexpected error occurred"
                };
                var json = JsonSerializer.Serialize(response);
                await context.Response.WriteAsync(json);
            }
        }
    }
}
