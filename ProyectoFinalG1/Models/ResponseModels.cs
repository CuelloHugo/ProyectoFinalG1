namespace ProyectoFinalG1.Models
{
    /// <summary>
    /// Respuesta de error estándar para la API.
    /// Se utiliza para mantener consistencia en los mensajes de error.
    /// </summary>
    public class ErrorResponse
    {
     /// <summary>
    /// Código de estado HTTP.
  /// </summary>
        public int StatusCode { get; set; }

    /// <summary>
        /// Mensaje de error descriptivo.
        /// </summary>
      public string Message { get; set; }

      /// <summary>
    /// Detalles adicionales del error (opcional).
 /// </summary>
        public object? Details { get; set; }

        /// <summary>
   /// Timestamp del error para debugging.
    /// </summary>
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        public ErrorResponse(int statusCode, string message, object? details = null)
        {
     StatusCode = statusCode;
    Message = message;
     Details = details;
        }
    }

   /// <summary>
        /// Respuesta de éxito estándar para la API.
  /// </summary>
    public class SuccessResponse<T>
    {
  /// <summary>
  /// Indica si la operación fue exitosa.
   /// </summary>
      public bool Success { get; set; } = true;

    /// <summary>
      /// Mensaje de éxito.
        /// </summary>
      public string Message { get; set; }

    /// <summary>
  /// Datos retornados (puede ser null).
   /// </summary>
     public T? Data { get; set; }

public SuccessResponse(string message, T? data = default)
   {
      Message = message;
   Data = data;
  }
   }
}
