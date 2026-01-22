// Application/Services/Implementaciones/AuthService.cs
using Application.Services.Interfaces;
using Datos;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Servicios.Dto;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Servicios.Implementacion
{
    public class AuthService(UserManager<Usuario> userManager, IConfiguration configuration, ICarteraVirtualService carteraService) : IAuthService
    {
    private readonly UserManager<Usuario> _userManager = userManager;
    private readonly IConfiguration _configuration = configuration;
    private readonly ICarteraVirtualService _carteraService = carteraService;

  public async Task<(bool success, string token, string message, UserResponseDto? userDto)> LoginAsync(LoginDto model)
    {
  // Buscar usuario con su cartera virtual incluida
     var user = await _userManager.Users
  .Include(u => u.CarteraVirtual)
           .FirstOrDefaultAsync(u => u.NormalizedEmail == model.Email.ToUpper());

      if (user == null || !await _userManager.CheckPasswordAsync(user, model.Password))
               return (false, string.Empty, "Credenciales inválidas.", null);

    if (user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow)
     return (false, string.Empty, "La cuenta está temporalmente bloqueada.", null);

   // Verificar estado del usuario
        if (user.Estado == "Inactivo")
   return (false, string.Empty, "La cuenta está inactiva. Contacte al administrador.", null);
  
          if (user.Estado == "Suspendido")
  return (false, string.Empty, "La cuenta está suspendida. Contacte al administrador.", null);

         var roles = await _userManager.GetRolesAsync(user);
       var token = await GenerateJwtToken(user, roles);

  // Devolver perfil completo
          var userDto = new UserResponseDto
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

  return (true, token, "Login exitoso.", userDto);
        }

        public async Task<(bool success, string message, Usuario? user)> RegisterClientAsync(RegisterDto model)
        {
         if (await _userManager.FindByEmailAsync(model.Email) != null)
        return (false, "El email ya está registrado.", null);

     var user = new Usuario
         {
     UserName = model.Email,
      Email = model.Email,
        NormalizedUserName = model.Email.ToUpper(),
      NormalizedEmail = model.Email.ToUpper(),
    Nombre = model.Nombre,
      Apellido = model.Apellido,
 Cedula = model.Cedula ?? string.Empty,
              Telefono = model.Telefono,
    Direccion = model.Direccion,
   Estado = "Activo",
       FechaRegistro = DateTime.UtcNow
   };

       var result = await _userManager.CreateAsync(user, model.Password);

       if (!result.Succeeded)
     return (false, $"Fallo al crear usuario: {string.Join(", ", result.Errors.Select(e => e.Description))}", null);

  await _userManager.AddToRoleAsync(user, "Cliente");

 var (carteraSuccess, carteraMessage, _) = await _carteraService.CreateCarteraForUserAsync(user.Id);

   if (!carteraSuccess)
     return (false, $"Usuario creado, pero falló al crear Cartera Virtual: {carteraMessage}", user);

        return (true, "Cliente registrado con éxito y cartera virtual creada.", user);
      }

        public async Task<(bool success, string message, Usuario? user)> RegisterAnalystAsync(RegisterAnalystDto model)
        {
           if (await _userManager.FindByEmailAsync(model.Email) != null)
          return (false, "El email ya está registrado.", null);

          var user = new Usuario
     {
 UserName = model.Email,
       Email = model.Email,
NormalizedUserName = model.Email.ToUpper(),
    NormalizedEmail = model.Email.ToUpper(),
    Nombre = model.Nombre,
   Apellido = model.Apellido,
            Cedula = model.Cedula ?? string.Empty,
      Telefono = model.Telefono,
       Cargo = model.Cargo ?? "Analista de Crédito",
   Sueldo = model.Sueldo,
      Estado = "Activo",
   FechaRegistro = DateTime.UtcNow
  };

            var result = await _userManager.CreateAsync(user, model.Password);

         if (!result.Succeeded)
   return (false, $"Fallo al crear usuario: {string.Join(", ", result.Errors.Select(e => e.Description))}", null);

    await _userManager.AddToRoleAsync(user, "Analista");

      return (true, "Analista registrado.", user);
        }

  private Task<string> GenerateJwtToken(Usuario user, IList<string> roles)
    {
        var claims = new List<Claim>
  {
 new(ClaimTypes.NameIdentifier, user.Id.ToString()),
     new(ClaimTypes.Name, user.UserName ?? string.Empty),
       new(ClaimTypes.Email, user.Email ?? string.Empty),
      new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
  };

        // Agregar cada rol como un claim separado
  foreach (var role in roles)
 {
 claims.Add(new Claim(ClaimTypes.Role, role));
      }

  var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key no está configurado.")));

       var token = new JwtSecurityToken(
 issuer: _configuration["Jwt:Issuer"],
 audience: _configuration["Jwt:Audience"],
     expires: DateTime.Now.AddHours(8), // Aumentar duración del token
 claims: claims,
       signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
   );

       return Task.FromResult(new JwtSecurityTokenHandler().WriteToken(token));
    }
    }
}
