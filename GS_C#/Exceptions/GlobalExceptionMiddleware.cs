using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace GS_C_.Exceptions
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next,  ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        private static async Task WriteResponseAsync(HttpContext context, int statusCode, string message)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            var response = new
            {
                StatusCode = statusCode,
                Message = message,
                Timestamp = DateTime.UtcNow.ToString("O")
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch(AppException e)
            {
                _logger.LogWarning("[AppException] {message}", e.Message);
                await WriteResponseAsync(context, e.StatusCode, e.Message);
            }
            catch(KeyNotFoundException e)
            {
                _logger.LogWarning("[NotFound] {message}", e.Message);
                await WriteResponseAsync(context, 404, e.Message);
            }
            catch(ArgumentNullException e)
            {
                _logger.LogWarning("[ArgumentNull] {message}", e.Message);
                await WriteResponseAsync(context, 400, $"Argumento inválido: {e.ParamName}");
            }
            catch(FormatException e)
            {
                _logger.LogWarning("[FormatException] {message}", e.Message);
                await WriteResponseAsync(context, 400, "Formato de dado inválido.");
            }
            catch(DbUpdateException e)
            {
                _logger.LogWarning("[DbUpdateException] {message}", e.Message);
                await WriteResponseAsync(context, 500, "Erro ao salvar os dados. Tente novamente.");
            }
            catch(Exception e)
            {
                _logger.LogWarning("[Exception] Erro inesperado.");
                await WriteResponseAsync(context, 500, "Erro interno do servidor.");
            }
        }
    }
}
