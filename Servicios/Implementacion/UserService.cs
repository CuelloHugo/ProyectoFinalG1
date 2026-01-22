// Application/Services/Implementations/UserService.cs
using Application.Services.Interfaces;
using Datos;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Servicios.Dto;

namespace Servicios.Implementacion
{
    public class UserService(UserManager<Usuario> userManager, ApplicationDbContext context) : IUserService
    {
      private readonly UserManager<Usuario> _userManager = userManager;
        private readonly ApplicationDbContext _context = context;

     // ═══════════════════════════════════════════════════════════════════════
        // OBTENER TODOS LOS USUARIOS
    // ═══════════════════════════════════════════════════════════════════════
  public async Task<IEnumerable<UserResponseDto>> GetAllUsersAsync(string? role = null)
        {
       var users = await _userManager.Users
           .Include(u => u.CarteraVirtual)
          .AsNoTracking()
            .ToListAsync();

            var userDtos = new List<UserResponseDto>();

         foreach (var user in users)
 {
          var roles = await _userManager.GetRolesAsync(user);
      userDtos.Add(MapToDto(user, roles));
      }

     if (!string.IsNullOrEmpty(role))
      return userDtos.Where(x => x.Roles.Contains(role));

  return userDtos;
        }

      // ═══════════════════════════════════════════════════════════════════════
    // OBTENER PERFIL POR ID
        // ═══════════════════════════════════════════════════════════════════════
        public async Task<UserResponseDto?> GetUserProfileByIdAsync(int userId)
        {
            var user = await _userManager.Users
      .Include(u => u.CarteraVirtual)
     .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null) return null;

    var roles = await _userManager.GetRolesAsync(user);
      return MapToDto(user, roles);
        }

        // ═══════════════════════════════════════════════════════════════════════
        // ACTUALIZAR PERFIL
     // ═══════════════════════════════════════════════════════════════════════
        public async Task<(bool success, string message, UserResponseDto? user)> UpdateUserProfileAsync(int userId, UpdateProfileDto model)
        {
            var user = await _userManager.Users
       .Include(u => u.CarteraVirtual)
          .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                return (false, "Usuario no encontrado.", null);

   // Actualizar solo campos con valor
     if (!string.IsNullOrWhiteSpace(model.Nombre)) user.Nombre = model.Nombre;
   if (!string.IsNullOrWhiteSpace(model.Apellido)) user.Apellido = model.Apellido;
        if (!string.IsNullOrWhiteSpace(model.Direccion)) user.Direccion = model.Direccion;
   if (!string.IsNullOrWhiteSpace(model.Telefono)) user.Telefono = model.Telefono;
       if (!string.IsNullOrWhiteSpace(model.Cedula)) user.Cedula = model.Cedula;
     if (!string.IsNullOrWhiteSpace(model.Referencia)) user.Referencia = model.Referencia;
      if (!string.IsNullOrWhiteSpace(model.TelefonoReferencia)) user.TelefonoReferencia = model.TelefonoReferencia;

 // Manejar foto de perfil
    if (model.EliminarFoto)
            {
    user.FotoUrl = null;
          }
   else if (!string.IsNullOrWhiteSpace(model.FotoUrl))
          {
           user.FotoUrl = model.FotoUrl;
   }

          // Actualizar fecha de modificación
  user.FechaActualizacion = DateTime.UtcNow;

  var result = await _userManager.UpdateAsync(user);
          if (!result.Succeeded)
    {
   var errors = string.Join(", ", result.Errors.Select(e => e.Description));
 return (false, $"Error al actualizar perfil: {errors}", null);
          }

   var roles = await _userManager.GetRolesAsync(user);
         return (true, "Perfil actualizado correctamente.", MapToDto(user, roles));
      }

 // ═══════════════════════════════════════════════════════════════════════
        // ACTUALIZAR FOTO DE PERFIL
     // ═══════════════════════════════════════════════════════════════════════
   public async Task<(bool success, string message, UserResponseDto? user)> UpdateUserPhotoAsync(int userId, UpdateProfileDto model)
        {
            var user = await _userManager.Users
    .Include(u => u.CarteraVirtual)
        .FirstOrDefaultAsync(u => u.Id == userId);

      if (user == null)
       return (false, "Usuario no encontrado.", null);

            if (string.IsNullOrWhiteSpace(model.FotoUrl))
        return (false, "La URL de la foto no puede estar vacía.", null);

            user.FotoUrl = model.FotoUrl;
     user.FechaActualizacion = DateTime.UtcNow;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
         {
  var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return (false, $"Error al actualizar foto: {errors}", null);
      }

      var roles = await _userManager.GetRolesAsync(user);
     return (true, "Foto de perfil actualizada correctamente.", MapToDto(user, roles));
        }

        // ═══════════════════════════════════════════════════════════════════════
        // CAMBIAR ESTADO DEL USUARIO
        // ═══════════════════════════════════════════════════════════════════════
        public async Task<(bool success, string message, UserResponseDto? user)> ChangeUserStatusAsync(int userId, string estado)
        {
        var estadosValidos = new[] { "Activo", "Inactivo", "Suspendido" };
            if (!estadosValidos.Contains(estado))
       return (false, $"Estado inválido. Valores permitidos: {string.Join(", ", estadosValidos)}", null);

     var user = await _userManager.Users
  .Include(u => u.CarteraVirtual)
       .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
         return (false, "Usuario no encontrado.", null);

  user.Estado = estado;
  user.FechaActualizacion = DateTime.UtcNow;

    var result = await _userManager.UpdateAsync(user);
      if (!result.Succeeded)
         {
var errors = string.Join(", ", result.Errors.Select(e => e.Description));
     return (false, $"Error al cambiar estado: {errors}", null);
            }

            var roles = await _userManager.GetRolesAsync(user);
         return (true, $"Estado cambiado a '{estado}' correctamente.", MapToDto(user, roles));
     }

 // ═══════════════════════════════════════════════════════════════════════
  // ELIMINAR USUARIO (CON VALIDACIÓN Y LIMPIEZA DE RELACIONES)
        // ═══════════════════════════════════════════════════════════════════════
        public async Task<(bool success, string message)> DeleteUserAsync(int userId)
 {
 using var transaction = await _context.Database.BeginTransactionAsync();

   try
     {
     var user = await _context.Users
           .Include(u => u.CarteraVirtual)
        .Include(u => u.CuentasBancarias)
          .Include(u => u.Prestamos)
          .Include(u => u.Notificaciones)
         .FirstOrDefaultAsync(u => u.Id == userId);

   if (user == null)
                return (false, "Usuario no encontrado.");

    // Verificar roles - No eliminar SuperAdmin
        var roles = await _userManager.GetRolesAsync(user);
    if (roles.Contains("SuperAdmin"))
   return (false, "No se puede eliminar una cuenta SuperAdmin.");

          // Verificar préstamos activos
        var hasActiveLoans = user.Prestamos?.Any(p => 
      p.Estado == "Activo" || p.Estado == "Solicitado" || p.Estado == "Aprobado") ?? false;

            if (hasActiveLoans)
          return (false, "No se puede eliminar: El usuario tiene préstamos activos o pendientes.");

        // ═══════════════════════════════════════════════════════════════
  // ELIMINAR RELACIONES DEL USUARIO (sin préstamos activos)
     // ═══════════════════════════════════════════════════════════════

      // 1. Eliminar notificaciones
    if (user.Notificaciones?.Any() == true)
{
                _context.Notificaciones.RemoveRange(user.Notificaciones);
          }

       // 2. Eliminar tickets de soporte y mensajes
            var tickets = await _context.TicketsSoporte
 .Include(t => t.Mensajes)
   .Where(t => t.ClienteId == userId)
     .ToListAsync();

         foreach (var ticket in tickets)
     {
     if (ticket.Mensajes?.Any() == true)
           _context.MensajesSoporte.RemoveRange(ticket.Mensajes);
        }
        _context.TicketsSoporte.RemoveRange(tickets);

                // 3. Eliminar transferencias y cartera virtual
        if (user.CarteraVirtual != null)
    {
             var transferenciasCartera = await _context.Transferencias
            .Where(t => t.CarteraVirtualOrigenId == user.CarteraVirtual.Id ||
     t.CarteraVirtualDestinoId == user.CarteraVirtual.Id)
       .ToListAsync();
     _context.Transferencias.RemoveRange(transferenciasCartera);
            _context.CarterasVirtuales.Remove(user.CarteraVirtual);
              }

      // 4. Eliminar transferencias y cuentas bancarias
    if (user.CuentasBancarias?.Any() == true)
  {
       foreach (var cuenta in user.CuentasBancarias)
          {
        var transferenciasCuenta = await _context.Transferencias
            .Where(t => t.CuentaBancariaOrigenId == cuenta.Id ||
       t.CuentaBancariaDestinoId == cuenta.Id)
            .ToListAsync();
       _context.Transferencias.RemoveRange(transferenciasCuenta);
    }
       _context.CuentasBancarias.RemoveRange(user.CuentasBancarias);
   }

    // 5. Eliminar préstamos saldados/rechazados y sus cuotas/documentos
     if (user.Prestamos?.Any() == true)
           {
      foreach (var prestamo in user.Prestamos)
            {
              var cuotas = await _context.Cuotas.Where(c => c.PrestamoId == prestamo.Id).ToListAsync();
 _context.Cuotas.RemoveRange(cuotas);

    var documentos = await _context.Documentos.Where(d => d.PrestamoId == prestamo.Id).ToListAsync();
       _context.Documentos.RemoveRange(documentos);
     }
              _context.Prestamos.RemoveRange(user.Prestamos);
      }

    // 6. Eliminar datos de Identity
            var userRoles = await _context.UserRoles.Where(ur => ur.UserId == userId).ToListAsync();
  _context.UserRoles.RemoveRange(userRoles);

     var userClaims = await _context.UserClaims.Where(uc => uc.UserId == userId).ToListAsync();
       _context.UserClaims.RemoveRange(userClaims);

  var userLogins = await _context.UserLogins.Where(ul => ul.UserId == userId).ToListAsync();
        _context.UserLogins.RemoveRange(userLogins);

        var userTokens = await _context.UserTokens.Where(ut => ut.UserId == userId).ToListAsync();
   _context.UserTokens.RemoveRange(userTokens);

    // 7. Eliminar el usuario
      _context.Users.Remove(user);

    await _context.SaveChangesAsync();
      await transaction.CommitAsync();

    return (true, $"Usuario '{user.Email}' eliminado correctamente.");
  }
 catch (Exception ex)
       {
        await transaction.RollbackAsync();
     return (false, $"Error al eliminar usuario: {ex.Message}");
            }
        }

        // ═══════════════════════════════════════════════════════════════════════
        // ELIMINAR USUARIO FORZADO (SOLO SUPERADMIN)
        // ═══════════════════════════════════════════════════════════════════════
 public async Task<(bool success, string message)> ForceDeleteUserAsync(int userId)
        {
   using var transaction = await _context.Database.BeginTransactionAsync();

   try
 {
         var user = await _context.Users
  .Include(u => u.CarteraVirtual)
 .Include(u => u.CuentasBancarias)
  .Include(u => u.Prestamos).ThenInclude(p => p.Cuotas)
 .Include(u => u.Prestamos).ThenInclude(p => p.Documentos)
   .Include(u => u.Notificaciones)
         .Include(u => u.TicketsSoporteCreados).ThenInclude(t => t.Mensajes)
 .FirstOrDefaultAsync(u => u.Id == userId);

     if (user == null)
            return (false, "Usuario no encontrado.");

    var roles = await _userManager.GetRolesAsync(user);
          if (roles.Contains("SuperAdmin"))
    return (false, "No se puede eliminar una cuenta SuperAdmin.");

 // 1. Mensajes de soporte
var ticketIds = user.TicketsSoporteCreados.Select(t => t.Id).ToList();
     var mensajes = await _context.MensajesSoporte
      .Where(m => ticketIds.Contains(m.TicketSoporteId))
     .ToListAsync();
      _context.MensajesSoporte.RemoveRange(mensajes);

 // 2. Tickets de soporte
  _context.TicketsSoporte.RemoveRange(user.TicketsSoporteCreados);

        // 3. Notificaciones
 _context.Notificaciones.RemoveRange(user.Notificaciones);

   // 4. Documentos y cuotas de préstamos
      foreach (var prestamo in user.Prestamos)
        {
         if (prestamo.Documentos?.Any() == true)
       _context.Documentos.RemoveRange(prestamo.Documentos);
         if (prestamo.Cuotas?.Any() == true)
    _context.Cuotas.RemoveRange(prestamo.Cuotas);
     }

        // 5. Préstamos
    _context.Prestamos.RemoveRange(user.Prestamos);

  // 6. Transferencias y cartera virtual
          if (user.CarteraVirtual != null)
       {
     var transferenciasCartera = await _context.Transferencias
        .Where(t => t.CarteraVirtualOrigenId == user.CarteraVirtual.Id ||
     t.CarteraVirtualDestinoId == user.CarteraVirtual.Id)
    .ToListAsync();
      _context.Transferencias.RemoveRange(transferenciasCartera);
        _context.CarterasVirtuales.Remove(user.CarteraVirtual);
    }

       // 7. Transferencias y cuentas bancarias
      foreach (var cuenta in user.CuentasBancarias)
    {
       var transferenciasCuenta = await _context.Transferencias
        .Where(t => t.CuentaBancariaOrigenId == cuenta.Id ||
     t.CuentaBancariaDestinoId == cuenta.Id)
          .ToListAsync();
     _context.Transferencias.RemoveRange(transferenciasCuenta);
       }
     _context.CuentasBancarias.RemoveRange(user.CuentasBancarias);

    // 8. Identity: roles, claims, logins, tokens
_context.UserRoles.RemoveRange(await _context.UserRoles.Where(ur => ur.UserId == userId).ToListAsync());
      _context.UserClaims.RemoveRange(await _context.UserClaims.Where(uc => uc.UserId == userId).ToListAsync());
      _context.UserLogins.RemoveRange(await _context.UserLogins.Where(ul => ul.UserId == userId).ToListAsync());
         _context.UserTokens.RemoveRange(await _context.UserTokens.Where(ut => ut.UserId == userId).ToListAsync());

          // 9. Usuario
      _context.Users.Remove(user);

     await _context.SaveChangesAsync();
  await transaction.CommitAsync();

       return (true, $"Usuario '{user.Email}' eliminado completamente.");
   }
        catch (Exception ex)
   {
         await transaction.RollbackAsync();
      return (false, $"Error al eliminar usuario: {ex.Message}");
    }
  }

// ═══════════════════════════════════════════════════════════════════════
        // NUEVA (TAREA 4): Reinicio de estado del cliente
  // ═══════════════════════════════════════════════════════════════════════
        /// <summary>
      /// Reinicia el estado de un cliente cuando su préstamo queda completamente pagado.
        /// Marca el préstamo como FINALIZADO y habilita al cliente para solicitar nuevo préstamo.
        /// </summary>
      public async Task<(bool success, string message)> ReiniciarEstadoClienteAsync(int prestamoId, int analistaId)
       {
   using var transaction = await _context.Database.BeginTransactionAsync();

 try
    {
  var prestamo = await _context.Prestamos
       .Include(p => p.Usuario)
     .Include(p => p.Cuotas)
  .FirstOrDefaultAsync(p => p.Id == prestamoId);

       if (prestamo == null)
    return (false, "Préstamo no encontrado.");

           // Validar que el cliente sea válido
 if (prestamo.Usuario == null)
       return (false, "Cliente del préstamo no encontrado.");

         // Validar que todas las cuotas estén pagadas
         var cuotasSinPagar = prestamo.Cuotas
       .Where(c => c.Estado != "Pagada" && c.Estado != "Pagada con Mora" && c.Estado != "Parcial")
             .Count();

         if (cuotasSinPagar > 0)
        return (false, $"No se puede finalizar: Aún hay {cuotasSinPagar} cuota(s) sin pagar.");

         // Marcar prestamo como FINALIZADO
            prestamo.Estado = "Finalizado";
  _context.Entry(prestamo).State = EntityState.Modified;

      // Limpiar indicadores de deuda y alertas
      // (No hay campos específicos en el modelo actual para limpiar,
   // pero si hubiera CuotasVencidas, DeudaTotal, etc., se limpiarían aquí)

      await _context.SaveChangesAsync();
      await transaction.CommitAsync();

  return (true, $"Estado del cliente reiniciado. Préstamo #{prestamoId} marcado como FINALIZADO. " +
   $"El cliente '{prestamo.Usuario.NombreCompleto}' puede solicitar un nuevo préstamo.");
      }
   catch (Exception ex)
 {
           await transaction.RollbackAsync();
  return (false, $"Error al reiniciar estado del cliente: {ex.Message}");
   }
      }

     // ═══════════════════════════════════════════════════════════════════════
// HELPER: MAPEAR A DTO
   // ═══════════════════════════════════════════════════════════════════════
        private static UserResponseDto MapToDto(Usuario user, IList<string> roles)
      {
   return new UserResponseDto
      {
   Id = user.Id,
      Email = user.Email,
        UserName = user.UserName,
  Nombre = user.Nombre ?? string.Empty,
                Apellido = user.Apellido ?? string.Empty,
    Direccion = user.Direccion,
                Telefono = user.Telefono,
     Cedula = user.Cedula,
       Referencia = user.Referencia,
                TelefonoReferencia = user.TelefonoReferencia,
         FotoUrl = user.FotoUrl,
  Estado = user.Estado,
                FechaRegistro = user.FechaRegistro,
         FechaActualizacion = user.FechaActualizacion,
              Roles = [.. roles],
 CarteraVirtualId = user.CarteraVirtual?.Id,
         SaldoCartera = user.CarteraVirtual?.Saldo,
           Cargo = user.Cargo,
          Sueldo = user.Sueldo
      };
        }
    }
}
