# Parametrización de Penalidad por Pago Anticipado (%)

## Resumen del Cambio

Se ha implementado la parametrización de la **Penalidad por Pago Anticipado** y **Tasa de Mora** utilizando **valores enteros (0-100)** para mayor claridad y consistencia.

## Formato de Valores

| Valor Almacenado | Interpretación |
|------------------|----------------|
| 5 | 5% |
| 10 | 10% |
| 0 | Sin penalidad |

## Campos en la Base de Datos

### Tabla `ProductosPrestamos`

| Campo | Tipo | Descripción |
|-------|------|-------------|
| `TasaMoraEntero` | INT | Tasa de mora en porcentaje entero (5 = 5%) |
| `TasaMora` | DECIMAL | Tasa de mora en decimal (0.05 = 5%) - Compatibilidad |
| `PenalidadPagoAnticipadoEntero` | INT | Penalidad en porcentaje entero (5 = 5%) |
| `PenalidadPagoAnticipado` | DECIMAL | Penalidad en decimal (0.05 = 5%) - Compatibilidad |

## API Endpoints

### Consultar Producto

```http
GET /api/productos/{id}
```

**Respuesta:**
```json
{
  "success": true,
  "producto": {
    "id": 1,
    "nombre": "Préstamo Rápido RD$ 1,000",
    "tasaMora": 0.05,
    "tasaMoraPorcentaje": 5,
    "tasaMoraFormateada": "5%",
    "penalidadPagoAnticipado": 0.05,
    "penalidadPorcentaje": 5,
    "penalidadPagoAnticipadoFormateada": "5%",
    "penalidadTexto": "5%"
  }
}
```

### Modificar Penalidad

```http
PUT /api/productos/{id}/penalidad
Authorization: Bearer {token}
Content-Type: application/json

{
  "nuevaPenalidad": 5,
  "motivo": "Ajuste de política empresarial"
}
```

**Notas:**
- Acepta valores enteros (5 = 5%) o decimales (0.05 = 5%)
- Se normaliza automáticamente en el backend
- Rango válido: 0 a 50

### Crear/Actualizar Producto

```http
POST /api/productos
PUT /api/productos/{id}
Authorization: Bearer {token}

{
  "nombre": "Nuevo Producto",
  "monto": 5000,
  "cuotas": 6,
  "tipoPago": "Mensual",
  "tasaInteres": 10,
  "tasaMora": 5,
  "penalidadPagoAnticipado": 5
}
```

## Cálculo de Penalidad (Backend)

```csharp
// El backend convierte el valor entero a decimal para cálculos
decimal penalidadDecimal = penalidadPagoAnticipadoEntero / 100m;

// Fórmula de penalidad
decimal penalidad = capitalPendiente * penalidadDecimal;
```

### Ejemplo Práctico

| Parámetro | Valor |
|-----------|-------|
| Penalidad configurada | 5 (= 5%) |
| Capital pendiente | RD$ 10,000 |
| **Penalidad a cobrar** | RD$ 500 |

```
penalidad = 10,000 × (5 / 100) = RD$ 500
```

## Valores Recomendados por Tipo de Préstamo

| Tipo de Pago | Penalidad Recomendada | Razón |
|--------------|----------------------|-------|
| Diario | 3% | Plazo corto, bajo riesgo |
| Semanal | 4% | Plazo medio-corto |
| Quincenal | 5% | Plazo medio |
| Mensual | 6% | Plazo largo, mayor pérdida de intereses |

## Validaciones

- El valor debe ser un número entero entre 0 y 50
- Se rechaza con `400 Bad Request` si el valor es inválido

**Mensaje de error:**
```json
{
  "success": false,
  "message": "La penalidad debe ser un número entero entre 0 y 50"
}
```

## Frontend

El frontend debe:
1. Enviar valores enteros (ej: `5`)
2. Mostrar valores como texto (ej: `"5%"`)
3. NO convertir valores antes de enviar
4. Usar los campos formateados de la respuesta (`penalidadTexto`, `tasaMoraFormateada`)

## Migración Aplicada

La migración `PenalidadEntera` agregó los siguientes campos:
- `TasaMoraEntero` (INT, default 5)
- `PenalidadPagoAnticipadoEntero` (INT, default 5)

Para actualizar productos existentes, ejecutar:
```sql
UPDATE ProductosPrestamos 
SET TasaMoraEntero = CAST(TasaMora * 100 AS INT),
    PenalidadPagoAnticipadoEntero = CAST(PenalidadPagoAnticipado * 100 AS INT)
WHERE TasaMoraEntero = 0;
```
