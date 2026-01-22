using ProyectoFinalG1.Models;
using System.Text.Json;

namespace ProyectoFinalG1.Middleware
{
    /// <summary>
    /// Middleware para manejar excepciones globales y retornar respuestas de error estandarizadas.
 /// </summary>
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
  private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
        _next = next;
            _logger = logger;
     }

        public async Task InvokeAsync(HttpContext context)
        {
            try
         {
                await _next(context);
      }
  catch (Exception ex)
  {
           _logger.LogError(ex, $"Excepción no manejada: {ex.Message}");
     await HandleExceptionAsync(context, ex);
    }
     }

        private Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

 // No exponer StackTrace en producción por seguridad
  var isDevelopment = context.RequestServices
         .GetRequiredService<IWebHostEnvironment>()
         .IsDevelopment();

 var response = new ErrorResponse(
         statusCode: context.Response.StatusCode,
     message: exception.Message,
      details: isDevelopment ? exception.StackTrace : null  // Solo en desarrollo
        );

     // Asignar código de estado apropiado según el tipo de excepción
      context.Response.StatusCode = exception switch
           {
  UnauthorizedAccessException => StatusCodes.Status401Unauthorized,
      ArgumentException => StatusCodes.Status400BadRequest,
      KeyNotFoundException => StatusCodes.Status404NotFound,
    _ => StatusCodes.Status500InternalServerError
           };

     response.StatusCode = context.Response.StatusCode;

      return context.Response.WriteAsJsonAsync(response);
  }
    }
}
