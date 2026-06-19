using System.Net;
using Warehouse.Manager.CustomExceptions;

namespace WarehouseManagement.API.Middlewares
{
    public class GlobalExceptionMiddleware : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }

        }

        private async Task HandleExceptionAsync(HttpContext httpContext, Exception exception)
        {
            int statusCode = GetStatusCode(exception);
            httpContext.Response.StatusCode = statusCode;
            httpContext.Response.ContentType = "application/json";

            var responseObj = new
            {
                success = false,
                message = exception.Message,
                statusCode = statusCode
            };

            await httpContext.Response.WriteAsJsonAsync(responseObj);
        }

        private static int GetStatusCode(Exception exception)
        {
            return exception switch
            {
                ProductNotFoundException => (int)HttpStatusCode.NotFound,
                StockMovementNotFoundException => (int)HttpStatusCode.NotFound,
                UnauthorizedAccessException => (int)HttpStatusCode.Forbidden,
                ArgumentException => (int)HttpStatusCode.BadRequest,
                InvalidOperationException => (int)HttpStatusCode.BadRequest,
                _ => (int)HttpStatusCode.InternalServerError
            };
        }
    }
}
