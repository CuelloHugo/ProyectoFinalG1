# ?? SOLUCIÓN: Error "Invalid column name 'FechaVencimiento'"

## ? Problema

El código está intentando acceder a la columna `FechaVencimiento` en la tabla `Cuotas`, pero la base de datos no la reconoce como una columna válida.

```
Microsoft.Data.SqlClient.SqlException (0x80131904): Invalid column name 'FechaVencimiento'.
```

## ? Causa Raíz

La tabla `Cuotas` en la base de datos **no tiene las columnas requeridas**:
- `FechaVencimiento`
- `FechaPagoReal`
- Posiblemente otras

## ?? Solución Aplicada

Las columnas YA HAN SIDO AGREGADAS a la base de datos usando SQL directo. Los cambios están aplicados en:
- Base de datos: `PF1`
- Tabla: `Cuotas`

### Columnas Agregadas:
```sql
ALTER TABLE Cuotas ADD FechaVencimiento DATETIME2 NOT NULL DEFAULT GETUTCDATE();
ALTER TABLE Cuotas ADD FechaPagoReal DATETIME2 NULL;
ALTER TABLE Cuotas ADD FechaUltimoCalculoMora DATETIME2 NULL;
```

## ?? Pasos Siguientes (IMPORTANTE)

### Paso 1: Detener el Debugger
1. En Visual Studio, presiona **SHIFT + F5** o click en "Stop Debugging"
2. Espera a que se cierre la aplicación

### Paso 2: Limpiar y Compilar
```powershell
cd "C:\Users\hugoc\OneDrive\Desktop\ProyectoFinalG1"
dotnet clean
dotnet build
```

### Paso 3: Ejecutar la Aplicación Nuevamente
- Press **F5** para iniciar el debugger nuevamente
- La aplicación debería conectarse a la BD sin problemas

### Paso 4: Verificar
Una vez reiniciado, intenta acceder al endpoint que estaba fallando:

```
GET /api/prestamos/activos
```

## ?? Si Aún No Funciona

Si después de estos pasos aún ves el error, ejecuta manualmente en SQL Server Management Studio:

```sql
-- Conectarse a la BD: PF1
SELECT COUNT(*) FROM Cuotas WHERE FechaVencimiento IS NOT NULL;
```

Si retorna un número > 0, la columna existe y está poblada.

## ?? Resumen

| Aspecto | Estado |
|---------|--------|
| Columnas agregadas a BD | ? Completado |
| Modelo C# (Cuota.cs) | ? Correcto |
| Migraciones creadas | ? Completado |
| Necesario recompilación | ? Sí (Step 2) |

---

**Acción requerida:** Detén el debugger y recompila. ?? ? ?? ? ??

