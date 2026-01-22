# ?? ÍNDICE DE SOLUCIONES - FechaVencimiento en Cuotas

**Creado:** 21 de Enero de 2025  
**Error solucionado:** Invalid column name 'FechaVencimiento'  
**Status:** ?? SOLUCIONES LISTAS PARA APLICAR  

---

## ?? Documentación Creada

### 1. **RESUMEN_EJECUTIVO_MIGRACION.md** ? LEER PRIMERO
- Resumen ejecutivo (3 minutos)
- 3 opciones de solución
- Comparativa
- Checklist

**Usar si:** Quieres entender rápidamente qué hacer

---

### 2. **FIX_INVALID_COLUMN_FECHAVENCIMIENTO.md** ? LEER SEGUNDO
- Guía paso a paso
- Detalles de cada opción
- Validación en BD
- Troubleshooting

**Usar si:** Necesitas instrucciones detalladas

---

### 3. **SOLUCION_FECHA_VENCIMIENTO_CUOTA.md**
- Documentación técnica completa
- Soluciones alternativas
- Verificación SQL
- Comandos PowerShell

**Usar si:** Necesitas documentación exhaustiva

---

### 4. **VISUAL_SOLUCION_MIGRACION.txt**
- Diagramas ASCII
- Timeline visual
- Estado actual
- Cambios en BD

**Usar si:** Prefieres visualizar el problema

---

## ?? Archivos Ejecutables

### 5. **AplicarMigracionFechaVencimiento.ps1** ? EJECUTAR ESTO
Ubicación: Raíz del proyecto  
Comando:
```powershell
cd "C:\Users\hugoc\OneDrive\Desktop\ProyectoFinalG1"
.\AplicarMigracionFechaVencimiento.ps1
```

**Qué hace:**
- ? Compila la solución
- ? Crea la migración
- ? Aplica a la BD
- ? Muestra el progreso

**Tiempo:** ~30-40 segundos

---

### 6. **Migraciones/AgregarFechaVencimientoACuota.sql**
Ubicación: Carpeta `Migraciones/`  
Tipo: SQL Script  

**Alternativa si PowerShell no funciona**

```sql
ALTER TABLE [Cuotas]
ADD [FechaVencimiento] DATETIME2 NOT NULL DEFAULT GETUTCDATE();
```

---

## ?? INSTRUCCIONES RÁPIDAS

### Para los que tienen prisa (30 segundos):

```powershell
# 1. Cerrar Visual Studio (todo)

# 2. PowerShell:
cd "C:\Users\hugoc\OneDrive\Desktop\ProyectoFinalG1"
.\AplicarMigracionFechaVencimiento.ps1

# 3. Esperar a que termine
```

### Si PowerShell no funciona:

```powershell
cd "C:\Users\hugoc\OneDrive\Desktop\ProyectoFinalG1"
dotnet ef database update -p Datos -s ProyectoFinalG1
```

### Si nada funciona (usar SQL Server):

```sql
-- En SSMS, BD: ProyectoFinalG1
ALTER TABLE [Cuotas]
ADD [FechaVencimiento] DATETIME2 NOT NULL DEFAULT GETUTCDATE();
```

---

## ?? Estructura de Documentos

```
Raíz del Proyecto (ProyectoFinalG1)
?? ?? RESUMEN_EJECUTIVO_MIGRACION.md    ? LEER PRIMERO
?? ?? FIX_INVALID_COLUMN_FECHAVENCIMIENTO.md  ? GUÍA COMPLETA
?? ?? SOLUCION_FECHA_VENCIMIENTO_CUOTA.md     (alternativa)
?? ?? VISUAL_SOLUCION_MIGRACION.txt            (visual)
?
?? ?? AplicarMigracionFechaVencimiento.ps1     ? EJECUTAR
?
?? ?? Migraciones/
   ?? ?? AgregarFechaVencimientoACuota.sql  (alternativa)
```

---

## ? Checklist Pre-Ejecución

- [ ] Visual Studio cerrado completamente
- [ ] PowerShell abierto en Windows
- [ ] SQL Server ejecutándose (Services)
- [ ] BD `ProyectoFinalG1` existe
- [ ] Conexión a BD verificada

---

## ? Checklist Post-Ejecución

- [ ] PowerShell mostró "? Migración completada exitosamente"
- [ ] `dotnet build` sin errores
- [ ] Columna `FechaVencimiento` existe en `Cuotas`
- [ ] Aplicación inicia sin errores de BD
- [ ] Se pueden consultar préstamos sin error de columna

---

## ?? Troubleshooting Rápido

| Problema | Solución |
|----------|----------|
| "File locked" | Cerrar VS completamente |
| "Connection timeout" | Iniciar SQL Server |
| "Migration exists" | Ejecutar update, no add |
| "Permission denied" | Ejecutar PS como Admin |
| "Column already exists" | Ya está hecho, continuar |

---

## ?? Lectura Recomendada (por caso)

**Si tienes 30 segundos:**
1. RESUMEN_EJECUTIVO_MIGRACION.md
2. Ejecutar PowerShell

**Si tienes 2 minutos:**
1. FIX_INVALID_COLUMN_FECHAVENCIMIENTO.md
2. Ejecutar uno de los scripts

**Si tienes 5+ minutos:**
1. Leer toda la documentación
2. Entender el cambio
3. Ejecutar migración

**Si algo falla:**
1. Leer SOLUCION_FECHA_VENCIMIENTO_CUOTA.md
2. Sección "Troubleshooting"
3. Intentar alternativa

---

## ?? Resultado Final

Después de aplicar la migración:

```sql
-- Tabla Cuotas actualizada:
Cuotas
?? Id (PK)
?? PrestamoId (FK)
?? NumeroCuota
?? Estado
?? FechaVencimiento ? NUEVO
?? FechaPagoReal
?? MontoPrincipal
?? MontoInteres
?? MontoTotal
?? ... resto de columnas
```

---

## ?? Progreso Visual

```
? ANTES:  Invalid column name 'FechaVencimiento'
         ?
??  DURANTE: Ejecutar migración
     ?
? DESPUÉS: Columna existe, aplicación corriendo
```

---

## ?? Referencias

- Proyecto: `ProyectoFinalG1`
- BD: `ProyectoFinalG1`
- Tabla: `Cuotas`
- Columna: `FechaVencimiento`
- Tipo: `DATETIME2 NOT NULL`
- Default: `GETUTCDATE()`

---

**Versión:** 1.0  
**Tiempo de implementación:** ~1 minuto  
**Riesgo:** BAJO (solo agrega columna)  
**Reversible:** SÍ (DROP COLUMN)

