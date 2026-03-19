using System.Net;
using System.Text.Json;

namespace ProductCatalog.Middlewares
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
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            HttpStatusCode statusCode = HttpStatusCode.InternalServerError;

            if (ex.Message.Contains("não encontrada") || ex.Message.Contains("não existe"))
                statusCode = HttpStatusCode.NotFound;

            else if (ex.Message.Contains("já existe") || ex.Message.Contains("deve") || ex.Message.Contains("não pode"))
                statusCode = HttpStatusCode.BadRequest;

            var response = new
            {
                status = (int)statusCode,
                erro = ex.Message
            };

            var json = JsonSerializer.Serialize(response);

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            return context.Response.WriteAsync(json);
        }
    }
}