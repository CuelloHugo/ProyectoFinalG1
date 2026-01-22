using System.Security.Claims;

namespace ProyectoFinalG1.Middleware
{
    /// <summary>
    /// Middleware que registra (audita) accesos a rutas críticas del sistema
    /// Proporciona trazabilidad de operaciones importantes
    /// </summary>
    public class AuditMiddleware
    {
  private readonly RequestDelegate _next;
        private readonly ILogger<AuditMiddleware> _logger;

        // Rutas críticas que deben ser auditadas
        private static readonly string[] RutasCriticas = new[]
        {
            "/api/productos",  // Crear/editar productos
      "/api/prestamos/aprobar",  // Aprobar préstamos
 "/api/prestamos/rechazar", // Rechazar préstamos
     "/api/cuotas/pagar",       // Procesar pagos
     "/api/pagos",        // Pagos avanzados
 "/api/dashboard/fondo-global", // Operaciones de fondo
  "/api/usuarios"      // Gestión de usuarios (SuperAdmin)
    };

        public AuditMiddleware(RequestDelegate next, ILogger<AuditMiddleware> logger)
   {
      _next = next;
    _logger = logger;
        }

    public async Task InvokeAsync(HttpContext context)
 {
      var rutaActual = context.Request.Path.Value ?? string.Empty;
      var esRutaCritica = RutasCriticas.Any(ruta => 
    rutaActual.StartsWith(ruta, StringComparison.OrdinalIgnoreCase));

         if (esRutaCritica)
     {
        var usuario = context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "Desconocido";
    var rol = context.User?.FindFirst(ClaimTypes.Role)?.Value ?? "SinRol";
         var email = context.User?.FindFirst(ClaimTypes.Email)?.Value ?? "Sin email";
                var metodo = context.Request.Method;
          var ipRemota = context.Connection.RemoteIpAddress?.ToString() ?? "Desconocida";

             // Registrar operación crítica
    _logger.LogWarning(
    "?? OPERACIÓN CRÍTICA AUDITADA | Usuario: {usuario} | Email: {email} | Rol: {rol} | " +
     "Método: {metodo} | Ruta: {ruta} | IP: {ip} | Timestamp: {timestamp}",
      usuario, email, rol, metodo, rutaActual, ipRemota, DateTime.UtcNow);

           // Registrar en un formato más detallado para análisis
       LogearDetalles(context, usuario, rol, email, metodo, rutaActual);
   }

         await _next(context);
        }

   /// <summary>
    /// Registra los detalles completos de la operación
      /// </summary>
        private void LogearDetalles(HttpContext context, string usuario, string rol, 
   string email, string metodo, string ruta)
     {
    try
  {
          if (context.Connection.RemoteIpAddress != null && context.Request.Headers.ContainsKey("User-Agent"))
          {
          var detalles = new Dictionary<string, object>
 {
  { "Timestamp", DateTime.UtcNow },
          { "Usuario", usuario },
     { "Email", email },
      { "Rol", rol },
          { "Método", metodo },
      { "Ruta", ruta },
      { "IP", context.Connection.RemoteIpAddress.ToString() },
     { "UserAgent", context.Request.Headers["User-Agent"].ToString() }
           };

     // Aquí se podría guardar en BD, archivo de log persistente, etc.
     _logger.LogInformation(
      "Detalles de auditoría: {@detalles}", detalles);
          }
      }
      catch (Exception ex)
         {
  _logger.LogError(ex, "Error al registrar detalles de auditoría");
  }
        }
    }
}
