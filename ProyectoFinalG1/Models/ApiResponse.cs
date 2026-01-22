namespace ProyectoFinalG1.Models
{
    /// <summary>
    /// Respuesta estándar de la API para operaciones exitosas.
    /// </summary>
    /// <typeparam name="T">Tipo de datos de la respuesta</typeparam>
    public class ApiResponse<T>
    {
        /// <summary>
        /// Indica si la operación fue exitosa
        /// </summary>
        public bool Success { get; set; } = true;

     /// <summary>
      /// Mensaje descriptivo de la respuesta
     /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
/// Datos devueltos por la operación
        /// </summary>
     public T? Data { get; set; }

   /// <summary>
        /// Código de estado HTTP
        /// </summary>
        public int? StatusCode { get; set; }

        /// <summary>
        /// Timestamp de la respuesta
        /// </summary>
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Respuesta estándar de error de la API.
    /// </summary>
    public class ApiErrorResponse
    {
     /// <summary>
     /// Siempre false para errores
        /// </summary>
        public bool Success { get; set; } = false;

        /// <summary>
        /// Código de estado HTTP del error
   /// </summary>
        public int StatusCode { get; set; }

        /// <summary>
  /// Mensaje de error
   /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Detalles adicionales del error (solo en desarrollo)
        /// </summary>
        public string? Details { get; set; }

        /// <summary>
        /// Timestamp del error
        /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
