# ?? SOLUCIÓN: Agregar Columna FechaVencimiento a Cuotas

**Problema:** La columna `FechaVencimiento` no existe en la tabla `Cuotas` pero el modelo la requiere.

**Error:**
```
Invalid column name 'FechaVencimiento'
```

---

## ? SOLUCIÓN RÁPIDA (2 opciones)

### Opción 1: Aplicar migración automática con Entity Framework

1. **Detener Visual Studio** (para liberar los archivos DLL bloqueados)

2. **Ejecutar en PowerShell:**
```powershell
cd "C:\Users\hugoc\OneDrive\Desktop\ProyectoFinalG1"
dotnet ef migrations add AgregarFechaVencimientoACuota -p Datos -s ProyectoFinalG1
dotnet ef database update -p Datos -s ProyectoFinalG1
```

3. **Verificar que la migración se aplicó:**
```sql
SELECT COLUMN_NAME, DATA_TYPE 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'Cuotas';
```

---

### Opción 2: Aplicar SQL manualmente

1. **Abrir SQL Server Management Studio**

2. **Conectar a la BD:** `ProyectoFinalG1`

3. **Ejecutar este script SQL:**

```sql
-- Verificar si la columna existe
IF NOT EXISTS (
    SELECT 1 
  FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'Cuotas' 
    AND COLUMN_NAME = 'FechaVencimiento'
)
BEGIN
    ALTER TABLE [Cuotas]
    ADD [FechaVencimiento] DATETIME2 NOT NULL DEFAULT GETUTCDATE();
    
    PRINT '? Columna FechaVencimiento agregada exitosamente';
END
ELSE
BEGIN
    PRINT '? La columna FechaVencimiento ya existe';
END;

-- Verificar el resultado
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Cuotas'
AND COLUMN_NAME = 'FechaVencimiento';
```

---

## ?? Verificar que funciona

Después de aplicar la migración:

```powershell
cd "C:\Users\hugoc\OneDrive\Desktop\ProyectoFinalG1"
dotnet build
```

Debería compilar sin errores.

---

## ?? Checklist

- [ ] Visual Studio detenido
- [ ] Migración aplicada (EF o SQL)
- [ ] Base de datos actualizada
- [ ] Build exitoso
- [ ] Columna `FechaVencimiento` visible en tabla `Cuotas`

---

## ?? Si sigue dando error

Si después de aplicar la migración sigue dando el mismo error:

1. **Limpiar caché:**
```powershell
dotnet clean
dotnet build
```

2. **Regenerar migraciones:**
```powershell
# Ver migraciones actuales
dotnet ef migrations list -p Datos -s ProyectoFinalG1

# Si la migración está pero no se aplicó:
dotnet ef database update -p Datos -s ProyectoFinalG1
```

3. **Verificar BD:**
```sql
-- Ver todas las tablas
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE='BASE TABLE';

-- Ver estructura de Cuotas
EXEC sp_help 'Cuotas';
```

---

**Archivo de migración SQL:** `Migraciones\AgregarFechaVencimientoACuota.sql`

