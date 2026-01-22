namespace Servicios.Constants
{
    /// <summary>
  /// Constantes para los roles de usuario del sistema.
    /// Uso: [Authorize(Roles = RoleConstants.SuperAdmin)]
    /// </summary>
    public static class RoleConstants
    {
 /// <summary>
        /// SuperAdmin: Acceso total al sistema. Puede crear analistas, productos y ver todas las operaciones.
  /// </summary>
        public const string SuperAdmin = "SuperAdmin";

        /// <summary>
        /// Analista: Puede revisar, aprobar y rechazar solicitudes de préstamos.
        /// </summary>
   public const string Analista = "Analista";

    /// <summary>
        /// Cliente: Usuario estándar que solicita préstamos, realiza pagos y administra su cartera.
        /// </summary>
        public const string Cliente = "Cliente";

        /// <summary>
      /// Retorna una lista de todos los roles disponibles.
     /// </summary>
        public static List<string> GetAllRoles() => new() { SuperAdmin, Analista, Cliente };
    }
}
