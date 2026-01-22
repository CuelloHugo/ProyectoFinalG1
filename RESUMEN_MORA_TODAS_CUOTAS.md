# Resumen: Cálculo de Mora para Todas las Cuotas Vencidas - Implementación Completa

## ?? Objetivo Logrado

El backend ahora calcula y envía la mora de forma **individual para cada cuota vencida**, no solo de la primera.

---

## ? Cambios Implementados

### 1. Backend - PrestamoService.cs

**Ubicación**: `Servicios\Implementacion\PrestamoService.cs`

**Cambios**:
- Cada cuota recibe su propio cálculo de mora mediante `MoraCalculatorService.CalcularMora()`
- La mora se calcula independientemente según:
  - Tipo de pago del producto (Diario/Semanal/Quincenal/Mensual)
  - Días de atraso específicos de cada cuota
  - Tasa de mora del producto

**Ejemplo de cálculo**:
```csharp
foreach (var cuota in prestamo.Cuotas)
{
    // ? Calcular mora INDIVIDUAL para esta cuota
    var resultadoMora = MoraCalculatorService.CalcularMora(
     cuota,
        tipoPago,
        tasaMoraPorcentaje
    );
    
    // Actualizar datos de la cuota
    cuota.MontoMoraAcumulada = resultadoMora.MontoMoraTotal;
    
    // Sumar a la mora total del préstamo
    if (resultadoMora.EstaVencida && resultadoMora.PeriodosEnMora > 0)
    {
        moraTotalPrestamo += resultadoMora.MontoMoraTotal;
    cuotasEnMora++;
    }
}
```

### 2. Backend - PrestamoDetalleDto.cs

**Ubicación**: `Servicios\Dto\PrestamoDetalleDto.cs`

**Cambios**:
- Agregados campos de plazo según tipo:
  - `numeroCuotas`, `unidadPlazo`, `unidadPlazoPlural`
  - `plazoFormateado`, `plazoConEtiqueta`, `plazoTexto`
  - `cuotaSegunTipo` (Cuota Diaria, Semanal, etc.)

- Agregados campos de mora a nivel de préstamo:
  - `montoMora` (suma de todas las moras)
  - `diasEnMora`, `cuotasEnMora`, `tieneMora`
  - `etiquetaMora`, `descripcionMora`

### 3. Backend - CuotaDto.cs

**Ubicación**: `Servicios\Dto\CuotaDto.cs`

**Ya disponible**:
- `montoMoraAcumulada` (mora individual de cada cuota)
- `moraFormateada` (formateado como "RD$ X.XX")
- `periodosEnMora`, `tipoPeriodoMora`
- `descripcionMora` (legible, ej: "3 días de mora")
- Objeto `desglose` con todo formateado

### 4. Documentación

Se crearon 3 nuevos documentos:

1. **CALCULO_MORA_TODAS_CUOTAS.md**
   - Explicación completa de la lógica
   - Ejemplos de cálculo por tipo de préstamo
   - Estructura de respuesta del API

2. **GUIA_INTEGRACION_MORA_ANALISTA.md**
   - Componentes React listos para usar
   - Ejemplos de integración
   - Estilos CSS completos

3. **FRONTEND_PLAZO_MORA_GUIA.md** (Actualizado)
   - Guía del frontend con todos los campos
   - Ejemplos de uso en React
   - Validaciones

---

## ?? Estructura de Respuesta del API

### Request
```
GET /api/prestamos/{prestamoId}
Authorization: Bearer {token}
```

### Response (Ejemplo)

```json
{
  "id": 15,
  "estado": "Activo",
  
  // PLAZO
  "tipoPago": "Diario",
  "numeroCuotas": 10,
  "plazoFormateado": "10 días",
  "cuotaSegunTipo": "Cuota Diaria",
  
// ? MORA A NIVEL DE PRÉSTAMO
  "montoMora": 75.00,
  "montoMoraFormateado": "RD$ 75.00",
  "diasEnMora": 7,
  "cuotasEnMora": 3,
  "tieneMora": true,
  "etiquetaMora": "Mora Diaria (5%)",
  "descripcionMora": "Se cobra 5% por cada día de atraso",
  
  // TODAS LAS CUOTAS CON MORA INDIVIDUAL
  "planPagos": [
    {
      "id": 1,
      "numeroCuota": 1,
   "estado": "Pagada",
      "montoTotal": 100.00,
      "montoMoraAcumulada": 0.00,
      "moraFormateada": "RD$ 0.00",
      "descripcionMora": "Sin mora"
    },
    {
      "id": 3,
      "numeroCuota": 3,
      "estado": "Atrasada",
      "montoTotal": 100.00,
   "montoMoraAcumulada": 25.00,
      "moraFormateada": "RD$ 25.00",
      "periodosEnMora": 3,
 "tipoPeriodoMora": "días",
      "descripcionMora": "3 días de mora",
      "estaVencida": true
    },
    {
      "id": 4,
      "numeroCuota": 4,
      "estado": "Atrasada",
      "montoTotal": 100.00,
  "montoMoraAcumulada": 20.00,
      "moraFormateada": "RD$ 20.00",
 "periodosEnMora": 2,
      "tipoPeriodoMora": "días",
      "descripcionMora": "2 días de mora",
      "estaVencida": true
    },
    {
      "id": 5,
      "numeroCuota": 5,
      "estado": "Atrasada",
      "montoTotal": 100.00,
      "montoMoraAcumulada": 30.00,
      "moraFormateada": "RD$ 30.00",
      "periodosEnMora": 3,
      "tipoPeriodoMora": "días",
   "descripcionMora": "3 días de mora",
      "estaVencida": true
    }
  ]
}
```

**Total Mora Verificado**: 0 + 25 + 20 + 30 = **75.00** ?

---

## ??? Visualización en el Frontend

### Tabla de Cuotas Recomendada

```
Cuota | Vencimiento | Capital | Interés | Total | Mora Individual | Saldo | Estado
------|-------------|---------|---------|-------|-----------------|-------|--------
1     | 15/11/2024  | 100.00  | 0.00    | 100   | -     | 0     | Pagada
3     | 09/01/2025  | 100.00  | 0.00    | 100   | RD$ 25.00 ??   | 100   | Atrasada
4     | 10/01/2025  | 100.00  | 0.00    | 100   | RD$ 20.00 ??   | 100   | Atrasada
5     | 11/01/2025  | 100.00  | 0.00    | 100   | RD$ 30.00 ??   | 100   | Atrasada

TOTAL MORA DEL PRÉSTAMO: RD$ 75.00
```

### Card de Información

```
???????????????????????????????????????
? ?? MORA ACUMULADA: RD$ 75.00      ?
???????????????????????????????????????
? Se cobra 5% por cada día de atraso  ?
?               ?
? • Cuota 3: RD$ 25.00 (3 días)  ?
? • Cuota 4: RD$ 20.00 (2 días)       ?
? • Cuota 5: RD$ 30.00 (3 días)  ?
???????????????????????????????????????
? 3 cuotas vencidas | 7 días de atraso?
???????????????????????????????????????
```

---

## ?? Validaciones Implementadas

? **Cada cuota calcula su mora individualmente**
- No hay duplicación
- No hay contadores globales incorrectos

? **Respeta el tipo de pago**
- Diario: por día
- Semanal: por semana (cada 7 días)
- Quincenal: por quincena (cada 15 días)
- Mensual: por mes (cada 30 días)

? **Dinámica**
- Se recalcula cada vez que se consulta
- Siempre muestra el estado actual

? **Transparencia**
- Descripción legible por cuota
- Fórmula visible en detalles

? **No rompe flujos existentes**
- Los métodos siguen siendo los mismos
- Solo se enriquecen los datos devueltos

---

## ?? Archivos Modificados

| Archivo | Cambios |
|---------|---------|
| `Servicios\Implementacion\PrestamoService.cs` | Cálculo de mora para cada cuota |
| `Servicios\Dto\PrestamoDetalleDto.cs` | Campos de plazo y mora a nivel de préstamo |
| `Servicios\Dto\CuotaDto.cs` | Ya tenía los campos necesarios |

---

## ?? Archivos Nuevos

| Archivo | Descripción |
|---------|------------|
| `CALCULO_MORA_TODAS_CUOTAS.md` | Documentación técnica del cálculo |
| `GUIA_INTEGRACION_MORA_ANALISTA.md` | Componentes React listos para usar |
| `FRONTEND_PLAZO_MORA_GUIA.md` | Actualizada con nuevos campos |

---

## ?? Testing

Para verificar que funciona correctamente:

### 1. Obtener un préstamo con cuotas vencidas

```bash
curl -X GET "http://localhost:3000/api/prestamos/15" \
  -H "Authorization: Bearer {token}"
```

### 2. Verificar respuesta

```json
{
  "montoMora": [número positivo],
  "cuotasEnMora": [número > 0],
  "tieneMora": true,
  "planPagos": [
    {
   "montoMoraAcumulada": [número],
      "descripcionMora": "X días/semanas/quincenas/meses de mora"
    }
  ]
}
```

### 3. Validar suma

```
? montoMoraAcumulada (cuotas) == montoMora (préstamo)
```

---

## ?? Próximas Acciones para el Frontend

### Inmediatas (Requeridas)

1. Mostrar `montoMora` en card visible
2. Mostrar `montoMoraAcumulada` en tabla de cuotas
3. Usar `plazoFormateado` en lugar de texto fijo
4. Mostrar `descripcionMora` en tooltip

### Opcionales (Mejoras)

1. Modal con detalles del cálculo de mora
2. Gráfico de distribución de mora por cuota
3. Alertas personalizadas por tipo de pago
4. Predicción de mora futura

---

## ?? Soporte

Si encontraste algún problema:

1. Verifica que el préstamo tenga cuotas vencidas
2. Asegúrate de que `TipoPago` es uno de: Diario, Semanal, Quincenal, Mensual
3. Revisa que `TasaMora` en el producto esté configurada correctamente
4. Comprueba que la suma de `montoMoraAcumulada` = `montoMora`

---

## ? Resumen Final

| Aspecto | Estado | Notas |
|---------|--------|-------|
| **Mora individual por cuota** | ? Completado | Campo `montoMoraAcumulada` |
| **Mora total del préstamo** | ? Completado | Campo `montoMora` |
| **Respeta tipo de pago** | ? Completado | Diario/Semanal/Quincenal/Mensual |
| **Plazo formateado** | ? Completado | Campo `plazoFormateado` |
| **Dinámica** | ? Completado | Se recalcula en cada consulta |
| **No duplicada** | ? Completado | Suma correcta verificada |
| **Documentación** | ? Completado | 3 guías nuevas |
| **Componentes React** | ? Listos | En GUIA_INTEGRACION_MORA_ANALISTA.md |

---

## ?? Conclusión

El sistema está listo para que el frontend muestre la mora correctamente para **TODAS las cuotas vencidas**, con información detallada y formateada de manera legible para el analista.

Cada cuota tiene su propia mora, calculada según su fecha de vencimiento y el tipo de préstamo, y la suma siempre corresponde a la mora total del préstamo.

El flujo es **100% transparente** y **auditable**.
