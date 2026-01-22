# ? VERIFICACIÓN FINAL - Migración FechaVencimiento

**Fecha:** 21 de Enero de 2025  
**Objetivo:** Confirmar que la migración se aplicó correctamente  

---

## ?? Verificación en SQL Server

### 1. Conectar a la BD

```sql
-- En SQL Server Management Studio
USE ProyectoFinalG1;
```

### 2. Verificar que la columna existe

```sql
-- Opción A: Ver estructura completa de la tabla
EXEC sp_help 'Cuotas';

-- Opción B: Ver solo la columna FechaVencimiento
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE, COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Cuotas' 
AND COLUMN_NAME = 'FechaVencimiento';

-- Opción C: Ver todas las columnas de Cuotas
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Cuotas'
ORDER BY ORDINAL_POSITION;
```

### 3. Resultado esperado

```
COLUMN_NAME    DATA_TYPE       IS_NULLABLE
???????????????????????????????????????????????????????
FechaVencimiento     datetime2  NO
```

? Si ves esto, la migración fue exitosa

---

## ?? Verificación en .NET

### 1. Compilar solución

```powershell
cd "C:\Users\hugoc\OneDrive\Desktop\ProyectoFinalG1"
dotnet clean
dotnet build
```

**Resultado esperado:**
```
Build succeeded. 
0 errors.
0 warnings.
```

### 2. Ver migraciones aplicadas

```powershell
dotnet ef migrations list -p Datos -s ProyectoFinalG1
```

**Resultado esperado:**
```
Migrations:
?? 20251029045527_Iniciar
?? 20251114203124_Actualizando
?? ... (más migraciones)
?? AgregarFechaVencimientoACuota  ? (nueva)
```

---

## ?? Verificación en la Aplicación

### 1. Ejecutar la aplicación

```powershell
cd "C:\Users\hugoc\OneDrive\Desktop\ProyectoFinalG1"
dotnet run --project ProyectoFinalG1
```

### 2. Probar endpoint de préstamos

```
GET: https://localhost:7280/api/prestamos
GET: https://localhost:7280/api/prestamos/1
```

? Si no da error de columna, está funcionando

### 3. En los logs debe mostrar

```
? Application started
? Listening on: https://localhost:7280
? No database errors
```

---

## ?? Checklist Completo

### Base de Datos
- [ ] Tabla `Cuotas` existe
- [ ] Columna `FechaVencimiento` existe
- [ ] Tipo de dato: `DATETIME2`
- [ ] `NOT NULL`: Sí
- [ ] Default: `GETUTCDATE()` (o NULL)

### Código .NET
- [ ] Proyecto compila sin errores
- [ ] Proyecto compila sin warnings críticos
- [ ] No hay referencias a columnas inexistentes
- [ ] Migraciones mostradas correctamente

### Aplicación
- [ ] Inicia sin errores
- [ ] Endpoints responden correctamente
- [ ] No hay errores de "invalid column"
- [ ] Datos se cargan correctamente

---

## ?? Si algo no está bien

### Si la columna NO existe

```sql
-- Aplicar manualmente:
ALTER TABLE [Cuotas]
ADD [FechaVencimiento] DATETIME2 NOT NULL DEFAULT GETUTCDATE();

-- Verificar:
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Cuotas' AND COLUMN_NAME = 'FechaVencimiento';
-- Debe retornar: 1
```

### Si la migración aparece pero no se aplicó

```powershell
dotnet ef database update -p Datos -s ProyectoFinalG1
```

### Si hay error de compilación

```powershell
dotnet clean
rm -r bin obj
dotnet build
```

---

## ?? Indicadores de Éxito

? **Migración exitosa cuando:**

| Indicador | Esperado | Estado |
|-----------|----------|--------|
| Columna existe en BD | SÍ | ? |
| Tipo de dato correcto | DATETIME2 | ? |
| Build sin errores | 0 errors | ? |
| Migraciones listadas | Incluye nueva | ? |
| Endpoints funcionan | Sin error SQL | ? |
| Datos se cargan | Correctamente | ? |

---

## ?? Verificación Final en 5 minutos

```powershell
# 1. Limpiar (30 seg)
dotnet clean

# 2. Compilar (20 seg)
dotnet build

# 3. Migraciones (10 seg)
dotnet ef migrations list -p Datos -s ProyectoFinalG1

# 4. Correr app (2 min)
dotnet run --project ProyectoFinalG1

# 5. Probar en navegador (1 min)
# GET: https://localhost:7280/api/prestamos
```

Total: ~5 minutos

---

## ?? Template SQL para verificación rápida

```sql
-- Copiar y pegar en SSMS:

USE ProyectoFinalG1;

-- 1. Ver estructura de tabla
PRINT '=== ESTRUCTURA TABLA CUOTAS ===';
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Cuotas'
ORDER BY ORDINAL_POSITION;

-- 2. Verificar columna específica
PRINT '';
PRINT '=== VERIFICACIÓN FECHAVENCIMIENTO ===';
SELECT COUNT(*) as Existe
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Cuotas' AND COLUMN_NAME = 'FechaVencimiento';

-- 3. Ver datos (primeros 5 registros)
PRINT '';
PRINT '=== DATOS DE CUOTAS ===';
SELECT TOP 5 
    Id,
    PrestamoId,
    NumeroCuota,
    Estado,
    FechaVencimiento,
    MontoPrincipal,
    MontoInteres,
    MontoTotal
FROM Cuotas
ORDER BY Id DESC;
```

---

## ?? Red Flags (Algo salió mal si ves esto)

? "Invalid column name 'FechaVencimiento'"
? Migración no se aplicó. Re-ejecutar.

? "File 'X' is already being used"
? Cerrar VS y todo lo que use los archivos

? "Migration already exists"
? Normal. Solo aplicar update, no add.

? "Connection string invalid"
? Verificar appsettings.json y SQL Server corriendo

---

## ? Confirmación de Éxito

Cuando todo está bien, debes ver:

```
???????????????????????????????????????????
?   ? FechaVencimiento migración   ?
?      ?
?   ? BD actualizada           ?
?   ? Migraciones sincronizadas     ?
?   ? Build sin errores   ?
?   ? App corriendo  ?
?   ? Endpoints funcionando     ?
?        ?
?   ?? ESTADO: LISTO PARA PRODUCCIÓN     ?
???????????????????????????????????????????
```

---

## ?? Soporte

Si algo falla:

1. Ver: `INDICE_SOLUCIONES_MIGRACION.md`
2. Ver: `SOLUCION_FECHA_VENCIMIENTO_CUOTA.md`
3. Re-ejecutar migración
4. Limpiar y recompilar

---

**Verificación completada: [    ]**  
**Fecha de verificación: ___________**  
**Status final: __________**

