using Microsoft.AspNetCore.Http;
using System.Net;
using System.Text.Json;

namespace WebApiCrud.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (KeyNotFoundException ex)
            {
                await WriteErrorAsync(
                    context,
                    HttpStatusCode.NotFound,
                    ex.Message
                );
            }
            catch (ArgumentException ex)
            {
                await WriteErrorAsync(
                    context,
                    HttpStatusCode.BadRequest,
                    ex.Message
                );
            }
            catch (Exception ex)
            {
                await WriteErrorAsync(
                    context,
                    HttpStatusCode.InternalServerError,
                    ex.ToString()
                );
            }

        }

        private static async Task WriteErrorAsync(
            HttpContext context,
            HttpStatusCode statusCode,
            string message)
        {
            context.Response.StatusCode = (int)statusCode;
            context.Response.ContentType = "application/json";

            var payload = new
            {
                status = (int)statusCode,
                error = message,
                path = context.Request.Path
            };

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(payload)
            );
        }
    }
}
