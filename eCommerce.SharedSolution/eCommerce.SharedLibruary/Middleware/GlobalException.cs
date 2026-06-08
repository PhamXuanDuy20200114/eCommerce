using eCommerce.SharedLibruary.Logs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Text.Json;

namespace eCommerce.SharedLibruary.Middleware
{
    public class GlobalException(RequestDelegate next)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            //Declare default variables
            string message = "Sorry, internal server error occurred. Kindly try again";
            int statusCode = (int)HttpStatusCode.InternalServerError;
            string title = "Error";

            try
            {
                await next(context);
                // check if Response is Too many Request // 429 status code
                if(context.Response.StatusCode == (int)StatusCodes.Status429TooManyRequests)
                {
                    title = "Warning";
                    message = "Too many reqest made.";
                    statusCode = (int)StatusCodes.Status429TooManyRequests;
                    await ModifyHeader(context, title, message, statusCode);
                }

                // if Response is Unauthorized // 401 status code
                if(context.Response.StatusCode == (int)StatusCodes.Status401Unauthorized)
                {
                    title = "Alert";
                    message = "You are not authorized to access";
                    statusCode = (int)StatusCodes.Status401Unauthorized;
                    await ModifyHeader(context, title, message, statusCode);
                }

                // if Response is Forbidden // 403 status code
                if (context.Response.StatusCode == (int)StatusCodes.Status403Forbidden)
                {
                    title = "Out of Access";
                    message = "You are not allowed/required to access";
                    statusCode = (int)StatusCodes.Status403Forbidden;
                }
            }
            catch (Exception ex)
            {
                // Log Original Exceprion / File, Debug, Console 
                LogException.LogExceptions(ex);

                // Check if Exception is Timeout
                if (ex is TaskCanceledException || ex is TimeoutException) {
                    title = "Out of time";
                    message = "Request timeout .... try again";
                    statusCode = (int)StatusCodes.Status408RequestTimeout;
                }
                // If none of the exceptions then do the default
                await ModifyHeader(context, title, message, statusCode);
            }
        }

        private static async Task ModifyHeader(HttpContext context, string title, string message, int statusCode)
        {
            // display scary-free message to client
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(new ProblemDetails() {
                Detail = message,
                Status = statusCode,
                Title = title,
            }), CancellationToken.None);
        }
    }
}
