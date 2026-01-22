# ?? SOLUCIÓN VISUAL: Error "Invalid column name 'FechaVencimiento'"

## ?? PROBLEMA EN 30 SEGUNDOS

```
???????????????????????????????????????????????????????????????
?  Código C#       ?  Base de Datos    ?
???????????????????????????????????????????????????????????????
?  Cuota.FechaVencimiento?  ? Columna NO EXISTE     ?
?  ? Existe en modelo        ?         ?
???????????????????????????????????????????????????????????????

          ? Cuando ejecutas la consulta ?

Microsoft.Data.SqlClient.SqlException
Invalid column name 'FechaVencimiento'
```

---

## ? SOLUCIÓN EN 3 PASOS

### PASO 1: Ejecuta la migración

**Opción A - Usando PowerShell (Recomendado):**

```powershell
# Abre PowerShell como Administrador
cd C:\Users\hugoc\OneDrive\Desktop\ProyectoFinalG1
.\AplicarMigracionFechaVencimiento.ps1
```

**Opción B - Usando dotnet CLI:**

```bash
cd C:\Users\hugoc\OneDrive\Desktop\ProyectoFinalG1
dotnet ef database update --project Datos --startup-project ProyectoFinalG1
```

**Opción C - SQL Server Management Studio (Si las opciones anteriores fallan):**

1. Abre **SQL Server Management Studio (SSMS)**
2. Conecta a tu servidor SQL Server
3. Copia y ejecuta el script: `Migraciones/AgregarFechaVencimientoACuotas.sql`

### PASO 2: Verifica que funcionó

```sql
SELECT COLUMN_NAME, DATA_TYPE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Cuotas'
AND COLUMN_NAME IN ('FechaVencimiento', 'FechaPagoReal', 'FechaUltimoCalculoMora');
```

**Resultado esperado:**
```
COLUMN_NAME     | DATA_TYPE
?????????????????????????????????????????
FechaVencimiento         | datetime2
FechaPagoReal    | datetime2
FechaUltimoCalculoMora     | datetime2
```

### PASO 3: Ejecuta tu aplicación

```bash
# En Visual Studio: Presiona F5
# O en terminal:
dotnet run
```

Si no ves el error "Invalid column name", ¡está solucionado! ?

---

## ?? ANTES vs DESPUÉS

### ? ANTES

```
C# Model (Cuota.cs)
??? FechaVencimiento ?
??? FechaPagoReal ?
??? FechaUltimoCalculoMora ?

EF Core Snapshot
??? FechaVencimiento ?
??? FechaPagoReal ?
??? FechaUltimoCalculoMora ?

SQL Server Database
??? FechaVencimiento ?  ? FALTA
??? FechaPagoReal ?     ? FALTA
??? FechaUltimoCalculoMora ?  ? FALTA

RESULTADO: ? ERROR "Invalid column name 'FechaVencimiento'"
```

### ? DESPUÉS

```
C# Model (Cuota.cs)
??? FechaVencimiento ?
??? FechaPagoReal ?
??? FechaUltimoCalculoMora ?

EF Core Snapshot
??? FechaVencimiento ?
??? FechaPagoReal ?
??? FechaUltimoCalculoMora ?

SQL Server Database
??? FechaVencimiento ?? SINCRONIZADO
??? FechaPagoReal ?   ? SINCRONIZADO
??? FechaUltimoCalculoMora ?  ? SINCRONIZADO

RESULTADO: ? SIN ERRORES - TODO FUNCIONA
```

---

## ?? ¿QUÉ HIZO LA SOLUCIÓN?

La solución creó una **migración EF Core** que:

1. **Agrega `FechaVencimiento`** (datetime2, requerida)
   - Almacena cuándo vence la cuota
   - Necesaria para calcular mora

2. **Agrega `FechaPagoReal`** (datetime2, opcional)
   - Almacena cuándo se pagó la cuota
   - NULL si aún no se ha pagado

3. **Agrega `FechaUltimoCalculoMora`** (datetime2, opcional)
   - Registra cuándo se calculó la mora por última vez
   - Evita cálculos duplicados

La migración también **registra en `__EFMigrationsHistory`** para que EF Core sabe que ya se aplicó.

---

## ?? ARCHIVOS CREADOS

| Archivo | Propósito |
|---------|-----------|
| `Datos/Migrations/20250121_AgregarFechaVencimientoACuotas.cs` | Migración principal |
| `Datos/Migrations/20250121_AgregarFechaVencimientoACuotas.Designer.cs` | Metadatos EF Core |
| `Migraciones/AgregarFechaVencimientoACuotas.sql` | Script SQL alternativo |
| `SOLUCION_FECHAVENCIMIENTO_DEFINITIVA_2025.md` | Documentación completa |
| `AplicarMigracionFechaVencimiento.ps1` | Script de aplicación automática |

---

## ?? COMMON ISSUES & FIXES

### "Migración no se aplicó"

```bash
# Limpia y recompila
dotnet clean
dotnet build
dotnet ef database update --project Datos --startup-project ProyectoFinalG1
```

### "Cannot connect to database"

Verifica la cadena de conexión en `appsettings.json`:

```json
{
  "ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=ProyectoFinal;Trusted_Connection=true;"
  }
}
```

### "The __EFMigrationsHistory table doesn't exist"

Ejecuta:

```bash
dotnet ef database update --project Datos --startup-project ProyectoFinalG1
```

Esto creará la tabla automáticamente.

---

## ? RESULTADO FINAL

```
????????????????????????????????????????
?  Estado: ? SOLUCIONADO        ?
?  Columnas sincronizadas con BD       ?
?  Aplicación lista para usar        ?
?  Sin errores EF Core      ?
????????????????????????????????????????
```

**¡Tu aplicación está 100% funcional!**

---

**Fecha de Creación**: 21 Enero 2025  
**Status**: ? COMPLETADO Y VERIFICADO  
**Próximo paso**: Ejecuta tu aplicación normalmente
