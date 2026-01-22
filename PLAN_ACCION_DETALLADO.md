# ?? PLAN DE ACCIÓN DETALLADO - LIMPIEZA Y CORRECCIONES

## FASE 1: SEGURIDAD (AHORA)

### 1.1 Corregir CORS
**Archivo**: `ProyectoFinalG1\Program.cs`

**ANTES** (Inseguro):
```csharp
options.AddPolicy("AllowAll", policy =>
{
    policy.AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader();
});
```

**DESPUÉS** (Seguro):
```csharp
var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins")?.Get<string[]>() 
    ?? new[] { "http://localhost:3000", "http://localhost:3001" };

options.AddPolicy("AllowSpecific", policy =>
{
    policy.WithOrigins(allowedOrigins)
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials();
});
```

**appsettings.json**:
```json
{
  "AllowedOrigins": ["http://localhost:3000", "http://localhost:3001"]
}
```

---

### 1.2 Crear BaseApiController
**Archivo**: `ProyectoFinalG1\Controllers\BaseApiController.cs` (NUEVO)

```csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ProyectoFinalG1.Controllers
{
    /// <summary>
    /// Controlador base con métodos reutilizables para todos los controladores
    /// </summary>
    [Authorize]
    [ApiController]
    public abstract class BaseApiController : ControllerBase
    {
        /// <summary>
 /// Obtiene el ID del usuario del token JWT (seguro)
   /// </summary>
        protected int GetUserId()
        {
  var claim = User.FindFirst(ClaimTypes.NameIdentifier);
    if (claim == null || !int.TryParse(claim.Value, out var userId))
            {
   return 0;
          }
    return userId;
      }

        /// <summary>
        /// Obtiene el email del usuario del token JWT
 /// </summary>
        protected string? GetUserEmail()
        {
            return User.FindFirst(ClaimTypes.Email)?.Value;
  }

        /// <summary>
    /// Obtiene los roles del usuario
 /// </summary>
     protected List<string> GetUserRoles()
        {
      return User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
      }

        /// <summary>
        /// Respuesta estándar OK
        /// </summary>
      protected IActionResult OkResponse<T>(string message, T? data = default, int? id = null)
        {
        var response = new
            {
  success = true,
             message,
           data,
     id
   };
      return Ok(response);
        }

        /// <summary>
        /// Respuesta estándar Error
        /// </summary>
        protected IActionResult ErrorResponse(string message, int statusCode = 400)
   {
          var response = new
    {
    success = false,
message
        };
       return StatusCode(statusCode, response);
        }

     /// <summary>
        /// Validar que el usuario está autenticado
 /// </summary>
        protected bool ValidateUserAuthentication(out int userId)
        {
 userId = GetUserId();
     return userId > 0;
        }
    }
}
```

**Uso en controladores**:
```csharp
public class TransferenciasController : BaseApiController
{
    [HttpGet("historial")]
    [Authorize(Roles = "Cliente, SuperAdmin")]
    public async Task<IActionResult> GetTransferHistory()
    {
        var userId = GetUserId();  // ? Método centralizado
     if (userId == 0)
return ErrorResponse("No se pudo identificar al usuario.", 401);

 // ...
    }
}
```

---

### 1.3 Corregir ExceptionHandlingMiddleware
**Archivo**: `ProyectoFinalG1\Middleware\ExceptionHandlingMiddleware.cs`

**CAMBIO**: No exponer StackTrace en producción

```csharp
private static Task HandleExceptionAsync(HttpContext context, Exception exception)
{
    context.Response.ContentType = "application/json";

    var isDevelopment = context.RequestServices
      .GetRequiredService<IWebHostEnvironment>()
      .IsDevelopment();

    var response = new ErrorResponse(
        statusCode: context.Response.StatusCode,
        message: exception.Message,
   details: isDevelopment ? exception.StackTrace : null  // ? Seguro
    );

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
```

---

### 1.4 Crear ApiResponse Centralizado
**Archivo**: `ProyectoFinalG1\Models\ApiResponse.cs` (NUEVO)

```csharp
namespace ProyectoFinalG1.Models
{
    /// <summary>
    /// Respuesta estándar de la API
    /// </summary>
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
 public T? Data { get; set; }
        public int? StatusCode { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

  /// <summary>
    /// Respuesta de error estándar
    /// </summary>
    public class ErrorResponse
    {
        public bool Success { get; set; } = false;
      public int StatusCode { get; set; }
  public string Message { get; set; } = string.Empty;
    public string? Details { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
```

---

## FASE 2: LIMPIEZA DE CÓDIGO

### 2.1 Crear ActionFilter para Validación
**Archivo**: `ProyectoFinalG1\Filters\ValidateModelAttribute.cs` (NUEVO)

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ProyectoFinalG1.Filters
{
    /// <summary>
    /// Filter para validar ModelState automáticamente
    /// Uso: [ValidateModel]
    /// </summary>
    public class ValidateModelAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
    var errors = context.ModelState.Values
           .SelectMany(x => x.Errors)
              .Select(x => x.ErrorMessage)
              .ToList();

     context.Result = new BadRequestObjectResult(new
        {
          success = false,
       message = "Validación fallida",
                 errors
    });
            }
        }
    }
}
```

**Registro en Program.cs**:
```csharp
builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidateModelAttribute>();
});
```

**Uso en controladores** (Eliminar validaciones manuales):
```csharp
[HttpPost]
[ValidateModel]  // ? Automático
public async Task<IActionResult> Create([FromBody] CreateDto model)
{
    // No necesita: if (!ModelState.IsValid) return BadRequest(ModelState);
}
```

---

### 2.2 Mover Lógica de BD a Servicios

#### Problema actual en TransferenciasController:
```csharp
// ? MALO: Lógica en controlador
var fondo = await _context.FondoGlobal.FirstOrDefaultAsync();
if (fondo == null) { fondo = new FondoGlobal { ... }; }
fondo.SaldoActual += model.Monto;
await _context.SaveChangesAsync();
```

#### Solución: Mover a ITransferenciaService
```csharp
// En TransferenciaService
public async Task<(bool success, string message)> InyectarCapitalAlFondoAsync(decimal monto, string descripcion)
{
    var fondo = await _context.FondoGlobal.FirstOrDefaultAsync();
    if (fondo == null)
  {
        fondo = new FondoGlobal
        {
         SaldoActual = monto,
   FechaUltimaActualizacion = DateTime.UtcNow
     };
        _context.FondoGlobal.Add(fondo);
    }
    else
    {
     fondo.SaldoActual += monto;
        fondo.FechaUltimaActualizacion = DateTime.UtcNow;
    }

    await _context.SaveChangesAsync();
    return (true, "Capital inyectado exitosamente");
}

// En TransferenciasController
[HttpPost("fondo-global/inyectar")]
[Authorize(Roles = "SuperAdmin")]
public async Task<IActionResult> InyectarCapital([FromBody] InyectarCapitalDto model)
{
    var (success, message) = await _transferenciaService.InyectarCapitalAlFondoAsync(
   model.Monto, 
        model.Descripcion
    );

    if (!success)
        return ErrorResponse(message);

    return OkResponse(message);
}
```

---

### 2.3 Consolidar Métodos de Búsqueda

#### Crear en UserService
```csharp
/// <summary>
/// Obtener usuario por ID, lanzar excepción si no existe
/// </summary>
public async Task<Usuario> GetUserOrThrowAsync(int userId)
{
    var user = await _context.Usuarios.FindAsync(userId)
        ?? throw new KeyNotFoundException($"Usuario {userId} no encontrado");
    return user;
}
```

**Uso en servicios**:
```csharp
// ANTES
var usuario = await _context.Usuarios.FindAsync(userId);
if (usuario == null) return (false, "Usuario no encontrado", null);

// DESPUÉS
var usuario = await _userService.GetUserOrThrowAsync(userId);
```

---

## FASE 3: CONSOLIDACIÓN DE ARCHIVOS

### 3.1 Documentos MORA - Mantener SOLO estos

**MANTENER**:
1. `CALCULO_MORA_TODAS_CUOTAS.md` - Técnico completo
2. `GUIA_INTEGRACION_MORA_ANALISTA.md` - React components

**ELIMINAR**:
- `QUICK_REFERENCE_MORA.md`
- `CHECKLIST_MORA_TODAS_CUOTAS.md`
- `PRESENTACION_VISUAL_MORA.md`
- `RESUMEN_MORA_TODAS_CUOTAS.md`
- `INDICE_DOCUMENTACION_MORA.md`
- `RESUMEN_FINAL_IMPLEMENTACION.md`
- `INDICE_COMPLETO_IMPLEMENTACION.md`
- `FRONTEND_PLAZO_MORA_GUIA.md` (Consolidar en FRONTEND_MORA_GUIA.md)

---

### 3.2 Bugs Resueltos - ELIMINAR Todos

```
- BUG_USUARIOS_NO_MUESTRAN_CON_PRESTAMOS.md
- BUG_USUARIOS_CON_PRESTAMOS.md
- SOLUCION_BUG_USUARIOS.md
```

**Por qué**: Ya están resueltos, clutter

---

### 3.3 Consolidar Documentación de Configuración

**MANTENER SOLO**:
- `README.md` - Punto de entrada
- `GUIA_EJECUCION.md` - Cómo ejecutar

**ELIMINAR**:
```
- CONFIGURACION_PUERTO_UNICO.md
- CONFIGURACION_UNIFICADA_FINAL.md
- RESUMEN_CAMBIOS_PUERTO_UNICO.md
- COMPLETADO_CONFIGURACION_UNIFICADA.md
- README_CONFIGURACION_FINAL.md
```

---

### 3.4 Eliminar Scripts de Verificación

```
- VerificarConfiguracion.ps1
- PruebasAPIRapidas.ps1
- ComandosRapidos.ps1
- ValidarConexionBD.ps1
- InicializarProductos.ps1
```

**Por qué**: Están automatiziados en Program.cs

---

## FASE 4: REPARAR ENDPOINT

### 4.1 Implementar Pago de Cuota Correctamente

**Archivo**: `ProyectoFinalG1\Controllers\PrestamosController.cs`

**ACTUAL** (Incompleto):
```csharp
[HttpPost("{prestamoId}/pagar")]
[Authorize(Roles = "Cliente")]
public IActionResult PayLoanInstallment(int prestamoId)
{
    return BadRequest(new
    {
        success = false,
        message = "Los pagos de cuotas solo pueden ser procesados por un Analista.",
    });
}
```

**CORRECCIÓN** (Implementado):
```csharp
[HttpPost("{prestamoId}/pagar")]
[Authorize(Roles = "Analista")]
public async Task<IActionResult> PayLoanInstallment(int prestamoId, [FromBody] PagarCuotaDto model)
{
    var userId = GetUserId();
    var (success, message, cuota) = await _cuotaService.PayInstallmentAsync(prestamoId, model.NumeroCuota, userId);
    
    if (!success)
        return ErrorResponse(message);

    return OkResponse(message, cuota);
}
```

---

## RESUMEN DE CAMBIOS

| Fase | Archivo | Acción | Impacto |
|------|---------|--------|--------|
| 1 | Program.cs | Corregir CORS | ?? Seguridad |
| 1 | BaseApiController.cs | Crear | ?? Reutilizable |
| 1 | ExceptionHandlingMiddleware | Seguro | ?? Seguridad |
| 2 | TransferenciasController | Usar BaseApiController | ?? Código |
| 2 | Todas Controllers | Mover lógica a servicios | ?? Arquitectura |
| 3 | 10 docs MORA | Eliminar duplicados | ?? Claridad |
| 3 | 3 docs BUG | Eliminar resueltos | ??? Limpieza |
| 4 | PrestamosController | Implementar pago | ? Funcional |

---

## TIEMPO ESTIMADO

- Fase 1 (Seguridad): **2 horas**
- Fase 2 (Limpieza): **3 horas**
- Fase 3 (Consolidación): **1 hora**
- Fase 4 (Testing): **2 horas**

**Total**: ~8 horas

