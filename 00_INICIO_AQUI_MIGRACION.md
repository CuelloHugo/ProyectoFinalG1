# ?? INICIO AQUÍ - Solución Error FechaVencimiento

**¿Tienes este error?**
```
Invalid column name 'FechaVencimiento'
```

**¿Sí? Sigue estos pasos:**

---

## ?? OPCIÓN 1: Solución en 30 segundos (RECOMENDADA)

### Paso 1: Cerrar Visual Studio
```
Guardar ? Cerrar completamente ? Esperar 5 segundos
```

### Paso 2: Ejecutar PowerShell
```powershell
cd "C:\Users\hugoc\OneDrive\Desktop\ProyectoFinalG1"
.\AplicarMigracionFechaVencimiento.ps1
```

### Paso 3: Esperar
```
Script ejecuta automáticamente todo:
? Compila
? Crea migración
? Aplica a BD
? Muestra resultado
```

**Tiempo total: ~1 minuto**

---

## ?? OPCIÓN 2: Solución en 60 segundos (MANUAL)

```powershell
cd "C:\Users\hugoc\OneDrive\Desktop\ProyectoFinalG1"

# Crear migración
dotnet ef migrations add AgregarFechaVencimientoACuota -p Datos -s ProyectoFinalG1

# Aplicar a BD
dotnet ef database update -p Datos -s ProyectoFinalG1
```

---

## ?? OPCIÓN 3: Solución en 10 segundos (SQL DIRECTO)

Si tienes SQL Server Management Studio abierto:

```sql
-- En BD: ProyectoFinalG1

ALTER TABLE [Cuotas]
ADD [FechaVencimiento] DATETIME2 NOT NULL DEFAULT GETUTCDATE();
```

---

## ? Validar que funcionó

```powershell
cd "C:\Users\hugoc\OneDrive\Desktop\ProyectoFinalG1"
dotnet build

# Debe mostrar:
# Build succeeded. 0 errors
```

---

## ?? ¿Necesitas más información?

Abre uno de estos archivos:

| Archivo | Para qué |
|---------|----------|
| **RESUMEN_EJECUTIVO_MIGRACION.md** | Entender qué pasa |
| **FIX_INVALID_COLUMN_FECHAVENCIMIENTO.md** | Guía paso a paso |
| **INDICE_SOLUCIONES_MIGRACION.md** | Ver todas las opciones |
| **SOLUCION_FECHA_VENCIMIENTO_CUOTA.md** | Documentación técnica |

---

## ?? ¿Algo no funciona?

**Error: "File locked"**
? Cerrar Visual Studio más tiempo

**Error: "Connection timeout"**
? Iniciar SQL Server (Services)

**Error: "Permission denied"**
? Ejecutar PowerShell como Admin

**Error: "Command not found"**
? Instalar: `dotnet tool install --global dotnet-ef`

---

## ?? Resumen

```
Antes: ? Invalid column name 'FechaVencimiento'
    ?
Migración: ALTER TABLE [Cuotas] ADD [FechaVencimiento] DATETIME2
  ?
Después: ? Aplicación corriendo sin errores
```

---

## ?? Línea de tiempo

```
Minuto 0:  Cierras VS
Minuto 1:  Ejecutas script
Minuto 2:  Listo
```

---

**¡Es todo! Ahora ejecuta tu opción favorita y continúa. ??**
