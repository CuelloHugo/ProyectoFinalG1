# ?? PLAN DE ACCIONES ESPECÍFICAS - AUDITORIA

**Objetivo**: Eliminar duplicidad, código inseguro y mejorar mantenibilidad  
**Sin romper funcionalidad existente**  
**Prioridad**: Seguridad > Flujo > Limpieza

---

## FASE 1: SEGURIDAD CRÍTICA (2-3 horas)

### Acción 1.1: Corregir CORS Inseguro
**Archivo**: `ProyectoFinalG1\Program.cs` (línea 68-78)

**Actual (? INSEGURO)**:
```csharp
options.AddPolicy("AllowAll", policy =>
{
    policy.AllowAnyOrigin()
      .AllowAnyMethod()
        .AllowAnyHeader();
});
```

**Nuevo (? SEGURO)**:
```csharp
options.AddPolicy("AllowFrontend", policy =>
{
    var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>() 
        ?? new[] { "https://localhost:3000" };
    
    policy.WithOrigins(allowedOrigins)
     .AllowAnyMethod()
        .AllowCredentials()
        .WithHeaders("Content-Type", "Authorization", "Accept");
});

// En appsettings.json agregar:
"AllowedOrigins": ["https://localhost:3000", "https://yourdomain.com"]
```

**Cambios en línea**:
- L68: Cambiar nombre de política
- L70-73: Reemplazar AllowAnyOrigin con WithOrigins
- L74: Agregar AllowCredentials()
- L75: Agregar WithHeaders específicos

**Validación**: ? No rompe flujo (solo restringe, no cambia lógica)

---

### Acción 1.2: Agregar Validación de Roles en Servicios
**Problema**: Los servicios NO validan que el usuario tenga acceso a los datos

**Archivos a modificar**:
1. `Servicios\Implementacion\PrestamoService.cs`
2. `Servicios\Implementacion\CuotaService.cs`
3. `Servicios\Implementacion\PagosAvanzadosService.cs`

**Patrón a implementar**:
```csharp
// Antes (sin validación)
public async Task<PrestamoDetalleDto?> GetLoanDetailsAsync(int prestamoId)
{
    return await _context.Prestamos.FindAsync(prestamoId);
}

// Después (con validación)
public async Task<PrestamoDetalleDto?> GetLoanDetailsAsync(int prestamoId, int usuarioId, string rol)
{
    var prestamo = await _context.Prestamos.FindAsync(prestamoId);
    if (prestamo == null) return null;
    
    // Cliente solo ve sus propios préstamos
    if (rol == RoleConstants.Cliente && prestamo.UsuarioId != usuarioId)
  throw new UnauthorizedAccessException("No tienes acceso a este préstamo");

    // Analista solo ve si está asignado (si aplica)
    // SuperAdmin ve todo
    
    return mapper.Map<PrestamoDetalleDto>(prestamo);
}
```

**Cambios específicos**:
- Agregar parámetros `usuarioId` y `rol` a métodos
- Agregar validación al inicio de cada método
- Usar `RoleConstants` en lugar de magic strings
- Lanzar `UnauthorizedAccessException` si no tiene acceso

**Validación**: ? No rompe flujo (agrega protección)

---

### Acción 1.3: Agregar Auditoría de Acceso Crítico
**Archivo**: Crear `ProyectoFinalG1\Middleware\AuditMiddleware.cs`

```csharp
public class AuditMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<AuditMiddleware> _logger;
    
  public AuditMiddleware(RequestDelegate next, ILogger<AuditMiddleware> logger)
    {
  _next = next;
        _logger = logger;
    }
    
    public async Task InvokeAsync(HttpContext context)
    {
    // Rutas críticas a auditar
     var rutasCriticas = new[] 
   { 
            "/api/productos", 
       "/api/prestamos/aprobar",
   "/api/pagos",
 "/api/dashboard"
        };
        
        var esRutaCritica = rutasCriticas.Any(r => context.Request.Path.StartsWithSegments(r));
        
 if (esRutaCritica)
  {
         var usuario = context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "Desconocido";
         var rol = context.User?.FindFirst(ClaimTypes.Role)?.Value ?? "Sin Rol";
            
       _logger.LogInformation(
    "?? ACCESO CRÍTICO: Usuario={usuario}, Rol={rol}, Método={metodo}, Ruta={ruta}, IP={ip}",
    usuario, rol, context.Request.Method, context.Request.Path, 
  context.Connection.RemoteIpAddress);
        }
        
        await _next(context);
    }
}

// En Program.cs agregar:
app.UseMiddleware<AuditMiddleware>();
```

**Validación**: ? No rompe (solo registra logs)

---

## FASE 2: ELIMINAR CÓDIGO DUPLICADO (2-3 horas)

### Acción 2.1: Centralizar GetUserIdFromToken()
**Problema**: Repetido en 4+ controllers

**Solución**: Crear Extension Method

**Archivo a crear**: `ProyectoFinalG1\Extensions\ClaimsPrincipalExtensions.cs`

```csharp
namespace ProyectoFinalG1.Extensions
{
  public static class ClaimsPrincipalExtensions
    {
        /// <summary>
        /// Obtiene el ID del usuario autenticado desde el token JWT
        /// </summary>
        public static int GetUserId(this ClaimsPrincipal user)
        {
      var idClaim = user?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(idClaim, out var id) ? id : 0;
  }
        
        /// <summary>
    /// Obtiene el rol del usuario autenticado
        /// </summary>
 public static string GetUserRole(this ClaimsPrincipal user)
     {
  return user?.FindFirst(ClaimTypes.Role)?.Value ?? "";
  }
     
  /// <summary>
        /// Obtiene el email del usuario autenticado
      /// </summary>
        public static string GetUserEmail(this ClaimsPrincipal user)
        {
return user?.FindFirst(ClaimTypes.Email)?.Value ?? "";
        }
    }
}
```

**Cambios en Controllers**:

```csharp
// Antes (?)
var userId = GetUserIdFromToken();
if (userId <= 0) return Unauthorized(...);

// Después (?)
var userId = User.GetUserId();
if (userId <= 0) return Unauthorized(...);
```

**Archivos afectados**:
- `ProductosPrestamoController.cs` - búsqueda de `GetUserIdFromToken`
- `PagosAvanzadosController.cs` - búsqueda de `GetUserIdFromToken`
- `DashboardController.cs` - búsqueda de `GetUserIdFromToken`

**Cambios**: Reemplazar todas las instancias (~10 líneas total)

**Validación**: ? No rompe (mismo resultado, más limpio)

---

### Acción 2.2: Eliminar Duplicado en MoraCalculatorService
**Problema**: `PrestamoService.GetLoanDetailsAsync()` duplica lógica de mora

**Archivo**: `Servicios\Implementacion\PrestamoService.cs` (buscar "CalcularMora")

**Antes (? CON DUPLICADO)**:
```csharp
// En GetLoanDetailsAsync
foreach (var cuota in prestamo.Cuotas)
{
    var resultadoMora = MoraCalculatorService.CalcularMora(cuota, tipoPago, tasaMoraPorcentaje);
    // ... lógica de mora duplicada ...
}
```

**Después (? LIMPIO)**:
```csharp
// En GetLoanDetailsAsync - NO hacer el cálculo aquí
// Dejar que cada CuotaDto haga su propio mapeo

// El mapeo en MappingProfile.cs ya lo hace:
CreateMap<Cuota, CuotaDto>()
    .ForMember(d => d.MontoMoraAcumulada, opt => opt.Ignore()) // Se calcula después
```

**Cambios específicos**:
1. En `GetLoanDetailsAsync`: Remover bloque de cálculo de mora
2. Dejar que `_mapper` mappe automáticamente
3. Si se necesita mora: usar `MoraCalculatorService.CalcularMoraPrestamo()`

**Líneas a eliminar**: ~50 líneas de código duplicado

**Validación**: ? No rompe (MoraCalculatorService sigue siendo fuente única de verdad)

---

### Acción 2.3: Crear FormatterService para Moneda
**Problema**: `$"RD$ {amount:N2}"` aparece en 20+ lugares

**Archivo a crear**: `Servicios\Helpers\FormatterService.cs`

```csharp
namespace Servicios.Helpers
{
    public static class FormatterService
    {
        private const string MonedaPredeterminada = "RD$";
        
        /// <summary>
    /// Formatea un monto monetario en pesos dominicanos
        /// </summary>
        public static string FormatearMoneda(decimal monto, string moneda = MonedaPredeterminada)
        {
    return $"{moneda} {monto:N2}";
        }
    
        /// <summary>
 /// Formatea una fecha en formato DD/MM/YYYY
        /// </summary>
        public static string FormatearFecha(DateTime fecha)
   {
         return fecha.ToString("dd/MM/yyyy");
  }
        
        /// <summary>
        /// Formatea un porcentaje
      /// </summary>
        public static string FormatearPorcentaje(decimal porcentaje)
        {
            return $"{porcentaje:F2}%";
        }
    }
}
```

**Cambios en DTOs**: Reemplazar hardcoded formatters

**Antes**:
```csharp
public class CuotaDto
{
    public decimal MontoMoraAcumulada { get; set; }
    public string MontoMoraFormateado => $"RD$ {MontoMoraAcumulada:N2}";
}
```

**Después**:
```csharp
public class CuotaDto
{
 public decimal MontoMoraAcumulada { get; set; }
    public string MontoMoraFormateado => FormatterService.FormatearMoneda(MontoMoraAcumulada);
}
```

**Archivos afectados**:
- `Servicios\Dto\CuotaDto.cs`
- `Servicios\Dto\PrestamoDetalleDto.cs`
- `Servicios\Dto\ReciboPagoDto.cs`
- `Servicios\Dto\DashboardResumenDto.cs`
- Otros DTOs con formateo

**Validación**: ? No rompe (mismo output, centralizado)

---

## FASE 3: LIMPIEZA DE DOCUMENTACIÓN (2-3 horas)

### Acción 3.1: Crear DOCUMENTACION_CENTRALIZADA.md
**Archivo a crear**: `DOCUMENTACION_CENTRALIZADA.md`

Consolidar en UNO todos los guías:
- Arquitectura
- Flujos por rol
- Endpoints principales
- DTOs importantes
- Cálculo de mora (MANTENER detalles, pero una sola copia)
- Frontend (referencias)

---

### Acción 3.2: Eliminar Archivos Innecesarios
**Para ELIMINAR (25 archivos)**:
```
DUPLICADOS DE MORA:
X CALCULO_MORAS_TIPO_PRESTAMO.md
X FRONTEND_MORA_GUIA.md
X FRONTEND_CORRECCION_PLAZO.md
X RESUMEN_MORA_TODAS_CUOTAS.md

REDUNDANTES:
X INDICE_COMPLETO_IMPLEMENTACION.md
X RESUMEN_FINAL_IMPLEMENTACION.md
X INDICE_DOCUMENTACION_MORA.md
X PRESENTACION_VISUAL_MORA.md (archivarlo, no eliminar)

OBSOLETOS:
X BUG_USUARIOS_CON_PRESTAMOS.md
X BUG_USUARIOS_NO_MUESTRAN_CON_PRESTAMOS.md
X SOLUCION_BUG_USUARIOS.md
X SUPERADMIN_ACTIVADO.md
X ANALISIS_SUPERADMIN.md

SCRIPTS OBSOLETOS:
X InicializarProductos.ps1
X ActivarProductos.sql
X ActualizarProductos.sql
```

**Mantener (8 archivos)**:
- `DOCUMENTACION_CENTRALIZADA.md` (nuevo, consolidado)
- `QUICK_REFERENCE_MORA.md` (resumen rápido)
- `GUIA_INTEGRACION_MORA_ANALISTA.md` (componentes React)
- `CALCULO_MORA_TODAS_CUOTAS.md` (lógica técnica - referencia)
- `FRONTEND_PLAZO_MORA_GUIA.md` (campos disponibles)
- `README.md` (proyecto)
- `AUDITORIA_COMPLETA_PROYECTO.md` (este documento)

**Validación**: ? Menos confusión para desarrolladores nuevos

---

## FASE 4: MEJORAR CONSISTENCIA (1-2 horas)

### Acción 4.1: Reemplazar Magic Strings con Enums
**Problema**: Estados como `"Pagada"`, `"Saldado"` en magic strings

**Archivo a crear**: `Datos\Enums\EstadosDto.cs`

```csharp
namespace Datos.Enums
{
 /// <summary>
    /// Estados posibles de una cuota
    /// </summary>
    public enum EstadoCuota
    {
 Pendiente = 0,
        Parcial = 1,
        Vencida = 2,
  Pagada = 3,
        PagadaConMora = 4,
        Atrasada = 5
    }
    
    /// <summary>
    /// Estados posibles de un préstamo
    /// </summary>
    public enum EstadoPrestamo
    {
        Solicitado = 0,
        Aprobado = 1,
        Rechazado = 2,
        Desembolsado = 3,
     Activo = 4,
        Saldado = 5,
        Cancelado = 6,
        Vencido = 7
    }
}
```

**Cambios en code**:

**Antes**:
```csharp
if (cuota.Estado == "Pagada") { }
if (prestamo.Estado == "Saldado") { }
```

**Después**:
```csharp
if (cuota.Estado == EstadoCuota.Pagada.ToString()) { }
if (prestamo.Estado == EstadoPrestamo.Saldado.ToString()) { }
```

**Archivos afectados**:
- `Servicios\Implementacion\CuotaService.cs`
- `Servicios\Implementacion\PrestamoService.cs`
- `Servicios\Implementacion\PagosAvanzadosService.cs`
- Controllers (búsqueda de magic strings)

**Cambios**: ~30 instancias a reemplazar

**Validación**: ? No rompe (mismo resultado, type-safe)

---

### Acción 4.2: Usar RoleConstants en Toda Parte
**Problema**: Mix de hardcoded strings y RoleConstants

**Búsqueda**:
```
[Authorize(Roles = "SuperAdmin")]   ?
[Authorize(Roles = "Analista")]     ?
[Authorize(Roles = RoleConstants...)] ?
```

**Cambios en controllers**:
- `ProductosPrestamoController.cs`: reemplazar `"SuperAdmin,Administrador"` con `RoleConstants.SuperAdmin`
- `DashboardController.cs`: reemplazar `"SuperAdmin"` con `RoleConstants.SuperAdmin`
- Búsqueda global: `Roles = "` ? reemplazar todos

**Cambios**: ~15 instancias

**Validación**: ? No rompe (consistencia)

---

## FASE 5: VALIDACIÓN FINAL (1-2 horas)

### Checklist de Compilación
```bash
# 1. Limpiar solución
dotnet clean

# 2. Restaurar packages
dotnet restore

# 3. Compilar
dotnet build

# 4. Buscar warnings
dotnet build /p:TreatWarningsAsErrors=true

# 5. Ejecutar (opcional)
dotnet run --project ProyectoFinalG1
```

### Checklist de Funcionalidad
- [ ] Login funciona
- [ ] Crear préstamo funciona
- [ ] Aprobar préstamo funciona (analista)
- [ ] Pagar cuota funciona
- [ ] Cálculo de mora es correcto
- [ ] Swagger carga sin errores
- [ ] CORS funciona con dominios permitidos

### Checklist de Seguridad
- [ ] CORS solo permite dominios whitelisted
- [ ] JWT validation funciona
- [ ] Roles se validan en servicios
- [ ] Usuario no puede ver datos ajenos

---

## ESTIMACIÓN DE ESFUERZO

| Fase | Tarea | Horas | Riesgo |
|------|-------|-------|--------|
| 1 | Corregir CORS | 0.5 | Bajo |
| 1 | Validar roles en servicios | 1.5 | Bajo |
| 1 | Agregar auditoría | 1 | Bajo |
| 2 | Centralizar GetUserId | 1 | Muy Bajo |
| 2 | Eliminar duplicado mora | 0.5 | Muy Bajo |
| 2 | Crear FormatterService | 1 | Bajo |
| 3 | Documentación | 2 | Muy Bajo |
| 4 | Enums y constantes | 1.5 | Muy Bajo |
| 5 | Validación | 1.5 | Muy Bajo |
| **TOTAL** | | **11-12 horas** | **Bajo** |

---

## ORDEN DE IMPLEMENTACIÓN

1. ? Acciones 1.1 - 1.3 (Seguridad - CRÍTICO)
2. ? Acciones 2.1 - 2.3 (Código duplicado)
3. ? Acciones 3.1 - 3.2 (Documentación)
4. ? Acciones 4.1 - 4.2 (Consistencia)
5. ? Acciones 5 (Validación)

**Riesgo de ruptura**: MUY BAJO (cambios son principalmente internos)

---

**Próximo paso**: Empezar con Acción 1.1 (Corregir CORS)
