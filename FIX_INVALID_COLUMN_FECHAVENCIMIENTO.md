# ? FIX: Error "Invalid column name 'FechaVencimiento'"

**Problema:** La base de datos no tiene la columna `FechaVencimiento` en la tabla `Cuotas`

**Status:** ?? REQUIERE MIGRACIÓN

---

## ?? SOLUCIÓN INMEDIATA

### Paso 1: Detener Visual Studio
- Guardar todos los cambios
- Cerrar Visual Studio completamente
- Esperar 5 segundos para que libere los archivos

### Paso 2: Ejecutar Script Automático

**Opción A: PowerShell (RECOMENDADO)**
```powershell
cd "C:\Users\hugoc\OneDrive\Desktop\ProyectoFinalG1"
.\AplicarMigracionFechaVencimiento.ps1
```

**Opción B: Comandos manuales**
```powershell
cd "C:\Users\hugoc\OneDrive\Desktop\ProyectoFinalG1"
dotnet ef migrations add AgregarFechaVencimientoACuota -p Datos -s ProyectoFinalG1
dotnet ef database update -p Datos -s ProyectoFinalG1
```

**Opción C: SQL directo**
```sql
-- Ejecutar en SQL Server Management Studio
ALTER TABLE [Cuotas]
ADD [FechaVencimiento] DATETIME2 NOT NULL DEFAULT GETUTCDATE();
```

### Paso 3: Verificar
```powershell
cd "C:\Users\hugoc\OneDrive\Desktop\ProyectoFinalG1"
dotnet build
```

? Debe compilar sin errores

---

## ?? Resumen de cambios

| Item | Antes | Después |
|------|-------|---------|
| Tabla `Cuotas` | Sin columna `FechaVencimiento` | ? Con `FechaVencimiento` |
| Tipo de datos | N/A | `DATETIME2 NOT NULL` |
| Valor por defecto | N/A | `GETUTCDATE()` |

---

## ?? Validar en BD

**SQL Server Management Studio:**
```sql
-- Conectar a: ProyectoFinalG1
USE ProyectoFinalG1;

-- Ver estructura de Cuotas
EXEC sp_help 'Cuotas';

-- O:
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Cuotas'
ORDER BY ORDINAL_POSITION;
```

**Esperado:**
```
COLUMN_NAME    DATA_TYPE       IS_NULLABLE
?????????????????????????????????????????????????????????
Id   int             NO
PrestamoId    int             NO
NumeroCuota    int             NO
Estado      nvarchar(50)    NO
FechaVencimiento        datetime2 NO  ?
FechaPagoReal               datetime2       YES
MontoPrincipal     decimal(18,2)   NO
MontoInteres        decimal(18,2)   NO
MontoTotal     decimal(18,2) NO
...
```

---

## ?? Archivos creados

```
Migraciones\
?? AgregarFechaVencimientoACuota.sql (script SQL)
?? 
AplicarMigracionFechaVencimiento.ps1 (script PowerShell)
```

---

## ?? Si hay problemas

**Error: "Already exists"**
```
La migración ya existe, solo aplicar update:
dotnet ef database update -p Datos -s ProyectoFinalG1
```

**Error: "Lock file"**
```
Reiniciar máquina o:
dotnet clean
taskkill /F /IM dotnet.exe
dotnet build
```

**Error: "Connection timeout"**
```
Verificar que SQL Server está corriendo:
- Services: SQL Server (MSSQLSERVER)
- Port: 1433 (default)
```

---

## ? Checklist

- [ ] Visual Studio cerrado
- [ ] Migración aplicada
- [ ] `dotnet build` sin errores
- [ ] Columna visible en BD
- [ ] Aplicación corriendo

---

**Tiempo estimado:** 2-3 minutos

**Riesgo:** BAJO (solo agrega columna, no altera datos existentes)

