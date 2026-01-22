// SeedData.cs - Inicialización de datos del sistema de préstamos
using Datos;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Clase para inicializar los datos base del sistema de préstamos.
/// Incluye: Roles, SuperAdmin, Productos Fijos, Fondo Global
/// </summary>
public static class SeedData
{
    // ═══════════════════════════════════════════════════════════════
  // CONSTANTES DEL SISTEMA
    // ═══════════════════════════════════════════════════════════════
    
    private const string RolSuperAdmin = "SuperAdmin";
    private const string RolAnalista = "Analista";
    private const string RolCliente = "Cliente";

    // Credenciales del SuperAdmin (en producción usar configuración segura)
    private const string AdminEmail = "ramonmendez0102@gmail.com";
    private const string AdminPassword = "10121997Jd@";

 // Fondo Global inicial según especificaciones
    private const decimal FONDO_GLOBAL_INICIAL = 400000.00m;

    // Tasa de mora fija del sistema (5%)
    private const decimal TASA_MORA_FIJA = 0.05m;

    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
    Console.WriteLine("═══════════════════════════════════════════════════════════════");
    Console.WriteLine("🚀 [SeedData] INICIANDO SISTEMA DE PRÉSTAMOS");
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
      
        var roleManager = serviceProvider.GetRequiredService<RoleManager<Rol>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<Usuario>>();
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

      await SeedRolesAsync(roleManager);
        await SeedSuperAdminAsync(userManager, context);
        await SeedProductosPrestamoFijosAsync(context);
        await SeedFondoGlobalAsync(context);
   
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("✅ [SeedData] SISTEMA INICIALIZADO CORRECTAMENTE");
     Console.WriteLine("═══════════════════════════════════════════════════════════════");
    }

    // ═══════════════════════════════════════════════════════════════
    // ROLES DEL SISTEMA
    // ═══════════════════════════════════════════════════════════════
    private static async Task SeedRolesAsync(RoleManager<Rol> roleManager)
    {
        string[] roleNames = { RolSuperAdmin, RolAnalista, RolCliente };

        foreach (var roleName in roleNames)
        {
 if (!await roleManager.RoleExistsAsync(roleName))
  {
     await roleManager.CreateAsync(new Rol { Name = roleName, NormalizedName = roleName.ToUpper() });
          Console.WriteLine($"✅ [Roles] Rol creado: {roleName}");
            }
  }
    }

    // ═══════════════════════════════════════════════════════════════
    // SUPERADMIN
    // ═══════════════════════════════════════════════════════════════
    private static async Task SeedSuperAdminAsync(UserManager<Usuario> userManager, ApplicationDbContext context)
    {
   var user = await userManager.FindByEmailAsync(AdminEmail);

    if (user == null)
        {
            var adminUser = new Usuario
  {
        Email = AdminEmail,
      UserName = AdminEmail,
    NormalizedEmail = AdminEmail.ToUpper(),
                NormalizedUserName = AdminEmail.ToUpper(),
                EmailConfirmed = true,
Cargo = "SuperAdmin",
             Nombre = "Ramon",
     Apellido = "Mendez",
       Cedula = "000-0000000-0"
      };

     var result = await userManager.CreateAsync(adminUser, AdminPassword);

   if (result.Succeeded)
   {
    await userManager.AddToRoleAsync(adminUser, RolSuperAdmin);
          Console.WriteLine($"✅ [SuperAdmin] Creado: {AdminEmail}");
             await CrearCarteraVirtualAsync(context, adminUser.Id, adminUser.Email!);
            }
        }
        else
      {
   if (!await userManager.IsInRoleAsync(user, RolSuperAdmin))
            {
  await userManager.AddToRoleAsync(user, RolSuperAdmin);
          }
            
            var tieneCartera = await context.CarterasVirtuales.AnyAsync(c => c.UsuarioId == user.Id);
            if (!tieneCartera)
        {
      await CrearCarteraVirtualAsync(context, user.Id, user.Email!);
     }
        }
    }

    private static async Task CrearCarteraVirtualAsync(ApplicationDbContext context, int userId, string email)
    {
        var numeroCartera = $"CV-{userId:D6}-{DateTime.UtcNow:yyyyMMdd}";
        
        var cartera = new CarteraVirtual
   {
       UsuarioId = userId,
     NumeroCarteraVirtual = numeroCartera,
     Saldo = 0m,
            FechaActualizacion = DateTime.UtcNow
        };
     
   context.CarterasVirtuales.Add(cartera);
        await context.SaveChangesAsync();
        
        Console.WriteLine($"💳 [Cartera] Creada para {email}: {numeroCartera}");
  }

    // ═══════════════════════════════════════════════════════════════
    // PRODUCTOS DE PRÉSTAMO FIJOS (4 PRODUCTOS SEGÚN ESPECIFICACIONES)
    // ═══════════════════════════════════════════════════════════════
    /// <summary>
    /// Crea o actualiza los 4 productos de préstamo fijos del sistema.
    /// Montos: RD$ 1,000.00 | RD$ 3,000.00 | RD$ 5,000.00 | RD$ 20,000.00
    /// Tasas: 10% | 12% | 15% | 18%
    /// Estos productos NO pueden ser creados desde el frontend.
    /// Solo el SuperAdmin puede modificar tasas o activar/desactivar.
    /// </summary>
    private static async Task SeedProductosPrestamoFijosAsync(ApplicationDbContext context)
    {
        // Verificar si ya existen los 4 productos base
        var productosExistentes = await context.ProductosPrestamos
    .Where(p => p.EsProductoBase == true)
     .ToListAsync();

   if (productosExistentes.Count >= 4)
      {
       Console.WriteLine($"📦 [Productos] Verificando tasas de {productosExistentes.Count} productos base...");

   // Actualizar tasas si es necesario
   var productosDiario = productosExistentes.FirstOrDefault(p => p.Monto == 1000m);
            var productosSemanal = productosExistentes.FirstOrDefault(p => p.Monto == 3000m);
        var productosQuincenal = productosExistentes.FirstOrDefault(p => p.Monto == 5000m);
     var productosMensual = productosExistentes.FirstOrDefault(p => p.Monto == 20000m);
       
            bool huboActualizacion = false;
  
            if (productosDiario != null && productosDiario.TasaInteres != 10m)
      {
        productosDiario.TasaInteres = 10m;
     productosDiario.GananciaTotal = 100m;
            productosDiario.ValorCuotaBase = 110m;
     productosDiario.TasaMora = TASA_MORA_FIJA;
    huboActualizacion = true;
     Console.WriteLine($"   ✅ Diario actualizado: Tasa 10%");
         }
       
       if (productosSemanal != null && productosSemanal.TasaInteres != 12m)
    {
          productosSemanal.TasaInteres = 12m;
                productosSemanal.GananciaTotal = 360m;
  productosSemanal.ValorCuotaBase = 560m;
    productosSemanal.TasaMora = TASA_MORA_FIJA;
                huboActualizacion = true;
                Console.WriteLine($"   ✅ Semanal actualizado: Tasa 12%");
            }
            
          if (productosQuincenal != null && productosQuincenal.TasaInteres != 15m)
            {
    productosQuincenal.TasaInteres = 15m;
     productosQuincenal.GananciaTotal = 750m;
   productosQuincenal.ValorCuotaBase = 1437.50m;
    productosQuincenal.TasaMora = TASA_MORA_FIJA;
     huboActualizacion = true;
      Console.WriteLine($"   ✅ Quincenal actualizado: Tasa 15%");
            }
      
            if (productosMensual != null && productosMensual.TasaInteres != 18m)
     {
          productosMensual.TasaInteres = 18m;
   productosMensual.GananciaTotal = 3600m;
       productosMensual.ValorCuotaBase = 3933.33m;
  productosMensual.TasaMora = TASA_MORA_FIJA;
      huboActualizacion = true;
    Console.WriteLine($"   ✅ Mensual actualizado: Tasa 18%");
            }
     
            if (huboActualizacion)
        {
await context.SaveChangesAsync();
     Console.WriteLine($"💾 [Productos] Tasas actualizadas correctamente");
            }
            
            await MostrarResumenProductosAsync(context);
            return;
        }

 Console.WriteLine("📦 [Productos] Creando los 4 productos de préstamo FIJOS...");
        
      // ═══════════════════════════════════════════════════════════════
        // PRODUCTO 1: RD$ 1,000.00 - DIARIO
        // ═══════════════════════════════════════════════════════════════
        var producto1 = new ProductoPrestamo
        {
  Nombre = "Préstamo Rápido RD$ 1,000",
         Descripcion = "Préstamo de RD$ 1,000.00 con pagos diarios. Ideal para emergencias pequeñas.",
   Monto = 1000.00m,
            MontoMinimo = 1000.00m,
          MontoMaximo = 1000.00m,
            TasaInteres = 10m, // 10% de interés
            TasaMora = TASA_MORA_FIJA,   // 5% mora fija
      Cuotas = 10,                  // 10 cuotas
            PeriodicidadDias = 1,     // Diario
            TipoPago = "Diario",
            PlazoMinimo = 10,
          PlazoMaximo = 10,
    GananciaTotal = 100.00m,      // 10% de 1,000
       ValorCuotaBase = 110.00m,     // (1,000 + 100) / 10
         EsActivo = true,
            EsProductoBase = true,   // Producto del sistema - NO eliminar
            FechaCreacion = DateTime.UtcNow
        };

        // ═══════════════════════════════════════════════════════════════
    // PRODUCTO 2: RD$ 3,000.00 - SEMANAL
      // ═══════════════════════════════════════════════════════════════
 var producto2 = new ProductoPrestamo
        {
 Nombre = "Préstamo Semanal RD$ 3,000",
Descripcion = "Préstamo de RD$ 3,000.00 con pagos semanales. Perfecto para gastos del hogar.",
        Monto = 3000.00m,
            MontoMinimo = 3000.00m,
         MontoMaximo = 3000.00m,
 TasaInteres = 12m,       // 12% de interés
   TasaMora = TASA_MORA_FIJA,   // 5% mora fija
          Cuotas = 6,            // 6 cuotas
   PeriodicidadDias = 7,         // Semanal (cada 7 días)
            TipoPago = "Semanal",
      PlazoMinimo = 6,
     PlazoMaximo = 6,
 GananciaTotal = 360.00m,      // 12% de 3,000
            ValorCuotaBase = 560.00m,     // (3,000 + 360) / 6
            EsActivo = true,
            EsProductoBase = true,
  FechaCreacion = DateTime.UtcNow
        };

        // ═══════════════════════════════════════════════════════════════
        // PRODUCTO 3: RD$ 5,000.00 - QUINCENAL
        // ═══════════════════════════════════════════════════════════════
        var producto3 = new ProductoPrestamo
     {
            Nombre = "Préstamo Quincenal RD$ 5,000",
            Descripcion = "Préstamo de RD$ 5,000.00 con pagos quincenales. Ideal para proyectos personales.",
      Monto = 5000.00m,
            MontoMinimo = 5000.00m,
    MontoMaximo = 5000.00m,
            TasaInteres = 15m,           // 15% de interés
       TasaMora = TASA_MORA_FIJA,   // 5% mora fija
      Cuotas = 4,             // 4 cuotas
      PeriodicidadDias = 15,      // Quincenal (cada 15 días)
            TipoPago = "Quincenal",
    PlazoMinimo = 4,
            PlazoMaximo = 4,
            GananciaTotal = 750.00m,      // 15% de 5,000
      ValorCuotaBase = 1437.50m,    // (5,000 + 750) / 4
            EsActivo = true,
            EsProductoBase = true,
            FechaCreacion = DateTime.UtcNow
        };

    // ═══════════════════════════════════════════════════════════════
        // PRODUCTO 4: RD$ 20,000.00 - MENSUAL
        // ═══════════════════════════════════════════════════════════════
        var producto4 = new ProductoPrestamo
        {
  Nombre = "Préstamo Mensual RD$ 20,000",
    Descripcion = "Préstamo de RD$ 20,000.00 con pagos mensuales. Para inversiones y negocios.",
   Monto = 20000.00m,
            MontoMinimo = 20000.00m,
            MontoMaximo = 20000.00m,
       TasaInteres = 18m,      // 18% de interés
       TasaMora = TASA_MORA_FIJA, // 5% mora fija
            Cuotas = 6, // 6 cuotas
      PeriodicidadDias = 30,        // Mensual (cada 30 días)
         TipoPago = "Mensual",
            PlazoMinimo = 6,
         PlazoMaximo = 6,
          GananciaTotal = 3600.00m,     // 18% de 20,000
            ValorCuotaBase = 3933.33m,    // (20,000 + 3,600) / 6
            EsActivo = true,
            EsProductoBase = true,
        FechaCreacion = DateTime.UtcNow
        };

        // Agregar todos los productos
        context.ProductosPrestamos.AddRange(producto1, producto2, producto3, producto4);
        await context.SaveChangesAsync();

        Console.WriteLine("╔═══════════════════════════════════════════════════════════════╗");
      Console.WriteLine("║     ✅ 4 PRODUCTOS DE PRÉSTAMO FIJOS CREADOS           ║");
        Console.WriteLine("╠═══════════════════════════════════════════════════════════════╣");
        Console.WriteLine($"║  1. RD$ 1,000.00 - Diario    (10 cuotas × RD$ 110.00)   ║");
    Console.WriteLine($"║  2. RD$ 3,000.00 - Semanal   (6 cuotas  × RD$ 560.00)        ║");
   Console.WriteLine($"║  3. RD$ 5,000.00 - Quincenal (4 cuotas  × RD$ 1,437.50)      ║");
        Console.WriteLine($"║  4. RD$ 20,000.00 - Mensual  (6 cuotas  × RD$ 3,933.33)      ║");
 Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝");
    }

    private static async Task MostrarResumenProductosAsync(ApplicationDbContext context)
 {
        var productos = await context.ProductosPrestamos
            .Where(p => p.EsProductoBase == true)
     .OrderBy(p => p.Monto)
            .ToListAsync();

   Console.WriteLine("╔═══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║  PRODUCTOS DE PRÉSTAMO DISPONIBLES          ║");
        Console.WriteLine("╠═══════════════════════════════════════════════════════════════╣");
        foreach (var p in productos)
        {
            var estado = p.EsActivo == true ? "✅ Activo" : "❌ Inactivo";
    Console.WriteLine($"║  RD$ {p.Monto:N2} - {p.TipoPago,-10} | {p.Cuotas} cuotas | {estado,-12} ║");
   }
        Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝");
    }

    // ═══════════════════════════════════════════════════════════════
    // FONDO GLOBAL - RD$ 400,000.00 INICIAL
    // ═══════════════════════════════════════════════════════════════
    private static async Task SeedFondoGlobalAsync(ApplicationDbContext context)
    {
        if (await context.FondoGlobal.AnyAsync())
        {
 var fondo = await context.FondoGlobal.FirstAsync();
            Console.WriteLine($"💰 [Fondo Global] Saldo actual: RD$ {fondo.SaldoActual:N2}");
            return;
        }

      var fondoGlobal = new FondoGlobal
        {
          SaldoActual = FONDO_GLOBAL_INICIAL,
    FechaUltimaActualizacion = DateTime.UtcNow
        };

        context.FondoGlobal.Add(fondoGlobal);
        await context.SaveChangesAsync();
        
    Console.WriteLine($"💰 [Fondo Global] Creado con saldo inicial: RD$ {FONDO_GLOBAL_INICIAL:N2}");
 }
}
