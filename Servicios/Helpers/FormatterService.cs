namespace Servicios.Helpers
{
    /// <summary>
    /// Servicio centralizado para formatear datos comunes
    /// Evita duplicación de lógica de formatting en DTOs y controllers
/// </summary>
    public static class FormatterService
    {
    private const string MonedaPredeterminada = "RD$";
        
     /// <summary>
        /// Formatea un monto monetario (default: pesos dominicanos)
        /// </summary>
        /// <example>
        /// FormatterService.FormatearMoneda(1500.50m) ? "RD$ 1,500.50"
        /// </example>
   public static string FormatearMoneda(decimal monto, string moneda = MonedaPredeterminada)
        {
     return $"{moneda} {monto:N2}";
}

        /// <summary>
        /// Formatea una cantidad sin símbolo de moneda
        /// </summary>
      public static string FormatearCantidad(decimal cantidad)
        {
    return $"{cantidad:N2}";
        }

        /// <summary>
        /// Formatea una fecha en formato DD/MM/YYYY
        /// </summary>
        /// <example>
        /// FormatterService.FormatearFecha(DateTime.Now) ? "20/01/2025"
        /// </example>
        public static string FormatearFecha(DateTime fecha)
        {
            return fecha.ToString("dd/MM/yyyy");
   }

        /// <summary>
        /// Formatea una fecha y hora
      /// </summary>
   public static string FormatearFechaHora(DateTime fecha)
        {
    return fecha.ToString("dd/MM/yyyy HH:mm:ss");
        }

        /// <summary>
        /// Formatea un porcentaje
  /// </summary>
        /// <example>
  /// FormatterService.FormatearPorcentaje(0.05m) ? "5.00%"
    /// FormatterService.FormatearPorcentaje(25) ? "25.00%"
        /// </example>
        public static string FormatearPorcentaje(decimal porcentaje)
        {
        return $"{porcentaje:F2}%";
        }

        /// <summary>
        /// Formatea un teléfono
        /// </summary>
        /// <example>
        /// FormatterService.FormatearTelefono("8095551234") ? "(809) 555-1234"
     /// </example>
        public static string FormatearTelefono(string telefono)
   {
            if (string.IsNullOrWhiteSpace(telefono) || telefono.Length < 10)
    return telefono;

 // Formato: (809) 555-1234
        return $"({telefono.Substring(0, 3)}) {telefono.Substring(3, 3)}-{telefono.Substring(6)}";
        }

     /// <summary>
        /// Formatea una cédula de identidad
        /// </summary>
        /// <example>
 /// FormatterService.FormatearCedula("00123456789") ? "001-2345-6789"
/// </example>
        public static string FormatearCedula(string cedula)
 {
        if (string.IsNullOrWhiteSpace(cedula) || cedula.Length < 11)
        return cedula;

            // Formato: 001-2345-6789
return $"{cedula.Substring(0, 3)}-{cedula.Substring(3, 4)}-{cedula.Substring(7)}";
        }

        /// <summary>
        /// Trunca un texto a una longitud máxima
   /// </summary>
        public static string Truncar(string texto, int maxLongitud)
 {
            if (string.IsNullOrEmpty(texto) || texto.Length <= maxLongitud)
        return texto;

      return $"{texto.Substring(0, maxLongitud)}...";
        }

    /// <summary>
   /// Formatea el estado de un objeto de forma legible
        /// </summary>
        public static string FormatearEstado(string estado)
      {
   return estado switch
        {
   "Pagada" => "? Pagada",
  "PagadaConMora" => "? Pagada con Mora",
    "Pendiente" => "? Pendiente",
 "Parcial" => "?? Pago Parcial",
           "Atrasada" => "? Atrasada",
     "Vencida" => "? Vencida",
         "Solicitado" => "?? Solicitado",
      "Aprobado" => "? Aprobado",
"Rechazado" => "? Rechazado",
  "Desembolsado" => "?? Desembolsado",
  "Activo" => "?? Activo",
 "Saldado" => "? Saldado",
 "Cancelado" => "? Cancelado",
 _ => estado
            };
   }

        /// <summary>
        /// Calcula el porcentaje con dos decimales
  /// </summary>
      public static decimal CalcularPorcentaje(decimal valor, decimal porcentaje)
    {
            return Math.Round((valor * porcentaje) / 100m, 2);
        }

        /// <summary>
  /// Valida y formatea un monto (verifica que sea positivo)
        /// </summary>
        public static (bool valido, string mensaje, string formateado) FormatearYValidarMoneda(decimal monto)
     {
   if (monto < 0)
     return (false, "El monto no puede ser negativo", string.Empty);

if (monto == 0)
       return (false, "El monto debe ser mayor a 0", string.Empty);

            return (true, string.Empty, FormatearMoneda(monto));
     }
    }
}
