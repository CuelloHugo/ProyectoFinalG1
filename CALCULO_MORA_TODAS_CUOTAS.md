# Cálculo y Visualización de Mora en Todas las Cuotas Vencidas

## ?? OBJETIVO

Este documento explica cómo el backend calcula y envía la mora de forma **individual para cada cuota** y de forma **acumulada para todo el préstamo**.

## ?? LÓGICA DE CÁLCULO DE MORA

### Paso 1: Identificar Cuotas Vencidas

```csharp
// Una cuota está vencida cuando:
if (fechaVencimiento < fechaActual && estado != "PAGADA")
{
    // Esta cuota está vencida
}
```

### Paso 2: Calcular Días de Atraso (POR CUOTA)

Para **cada cuota vencida**, se calcula independientemente:

```csharp
// El día de vencimiento NO cuenta como mora
int diasAtraso = (fechaActual - fechaVencimiento).Days;

// Ejemplo:
// Vence: 15 enero
// Hoy: 18 enero
// diasAtraso = 3 días
```

### Paso 3: Convertir a Períodos según Tipo de Pago

El sistema respeta el tipo de producto:

| Tipo | Conversión | Ejemplo |
|------|-----------|---------|
| **Diario** | periodos = diasAtraso | 3 días ? 3 moras |
| **Semanal** | periodos = floor(diasAtraso / 7) | 10 días ? 1 mora |
| **Quincenal** | periodos = floor(diasAtraso / 15) | 20 días ? 1 mora |
| **Mensual** | periodos = floor(diasAtraso / 30) | 45 días ? 1 mora |

### Paso 4: Calcular Mora por Cuota

```csharp
// Fórmula para cada cuota:
decimal moraCuota = cuota.MontoTotal * (tasaMora / 100) * periodos;

// Ejemplo Diario:
// Cuota: RD$ 100
// Tasa de Mora: 5%
// Períodos en Mora: 3 días
// Mora = 100 * 0.05 * 3 = RD$ 15.00

// Ejemplo Mensual:
// Cuota: RD$ 1,000
// Tasa de Mora: 5%
// Períodos en Mora: 1 mes (45 días)
// Mora = 1000 * 0.05 * 1 = RD$ 50.00
```

### Paso 5: Mora Acumulada del Préstamo

```csharp
// Sumar la mora de TODAS las cuotas vencidas:
decimal moraTotalPrestamo = cuota1.Mora + cuota2.Mora + cuota3.Mora + ...;

// NO es solo la primera cuota vencida
// Cada cuota aporta su propia mora
```

## ?? RESPUESTA DEL BACKEND

### Para Cada Cuota

```json
{
  "id": 7,
  "numeroCuota": 7,
  "estado": "Atrasada",
  "fechaVencimiento": "2025-01-15",
  "montoTotal": 100.00,
  "montoPagado": 0.00,
  
  // ? MORA INDIVIDUAL DE ESTA CUOTA
  "montoMoraAcumulada": 15.00,
  "moraFormateada": "RD$ 15.00",
  
  // Detalles del cálculo
  "tipoPago": "Diario",
  "tasaMora": 0.05,
  "periodosEnMora": 3,
  "tipoPeriodoMora": "días",
  "descripcionMora": "3 días de mora",
  
  "saldoPendiente": 100.00,
  "estaVencida": true,
  
  // Desglose completo
  "desglose": {
    "capital": 100.00,
    "interes": 0.00,
    "mora": 15.00,
    "moraFormateada": "RD$ 15.00",
  "saldo": 100.00,
    "tipoPeriodoMora": "días",
    "descripcionMora": "3 días de mora"
  }
}
```

### Para Todo el Préstamo

```json
{
  "id": 15,
  "estado": "Activo",
  
  // ? MORA TOTAL ACUMULADA DE TODAS LAS CUOTAS VENCIDAS
  "montoMora": 75.00,        // Suma de todas las moras individuales
  "montoMoraFormateado": "RD$ 75.00",
  
  "diasEnMora": 7,         // Días desde la primera cuota vencida
  "cuotasEnMora": 3,      // Número de cuotas con mora
  "tieneMora": true,
  
  // Descripción general
  "etiquetaMora": "Mora Diaria (5%)",
  "descripcionMora": "Se cobra 5% por cada día de atraso",
  
  // Todas las cuotas con sus moras individuales
  "planPagos": [
    {
    "numeroCuota": 1,
      "estado": "Pagada",
      "montoMoraAcumulada": 0.00
    },
    {
      "numeroCuota": 2,
      "estado": "Pagada",
      "montoMoraAcumulada": 0.00
    },
    {
      "numeroCuota": 3,
      "estado": "Atrasada",
      "montoMoraAcumulada": 25.00    // ? Mora de esta cuota
    },
    {
      "numeroCuota": 4,
      "estado": "Atrasada",
      "montoMoraAcumulada": 20.00    // ? Mora de esta cuota
    },
    {
      "numeroCuota": 5,
      "estado": "Atrasada",
      "montoMoraAcumulada": 30.00    // ? Mora de esta cuota
 },
  // Total mora visible arriba: 75.00 (25 + 20 + 30)
  ]
}
```

## ??? VISUALIZACIÓN EN EL FRONTEND

### Tabla de Cuotas con Mora Individual

```
Cuota | Vencimiento | Capital | Interés | Total  | Mora  | Saldo   | Estado
------|-------------|---------|---------|--------|-----------|---------|--------
1     | 15/11/2024  | 100.00  | 10.00   | 110.00 | RD$ 0.00  | 0.00    | Pagada
2     | 12/12/2024  | 100.00  | 10.00   | 110.00 | RD$ 0.00  | 0.00    | Pagada
3     | 09/01/2025  | 100.00  | 10.00   | 110.00 | RD$ 25.00 | 110.00  | Atrasada ??
4     | 06/02/2025  | 100.00  | 10.00 | 110.00 | RD$ 20.00 | 110.00  | Atrasada ??
5     | 06/03/2025  | 100.00  | 10.00   | 110.00 | RD$ 30.00 | 110.00  | Atrasada ??
6     | 03/04/2025  | 100.00  | 10.00   | 110.00 | RD$ 0.00  | 110.00  | Pendiente

TOTAL MORA DEL PRÉSTAMO: RD$ 75.00 (25 + 20 + 30)
```

### Card Informativo

```
???????????????????????????????????????????
? ESTADO DEL PRÉSTAMO #15       ?
???????????????????????????????????????????
? Tipo: Préstamo Diario         ?
? Plazo: 10 días  ?
? Monto: RD$ 1,000.00   ?
???????????????????????????????????????????
? Cuotas Pagadas: 2 de 6   ?
? Progreso: 33.3%     ?
???????????????????????????????????????????
? ?? MORA ACUMULADA: RD$ 75.00         ?
?   • Cuota 3: RD$ 25.00 (3 días)          ?
?   • Cuota 4: RD$ 20.00 (2 días)          ?
?   • Cuota 5: RD$ 30.00 (3 días)          ?
???????????????????????????????????????????
? Saldo Total Pendiente: RD$ 330.00        ?
? Total a Pagar: RD$ 405.00 (inc. mora)   ?
???????????????????????????????????????????
```

## ?? IMPLEMENTACIÓN EN EL BACKEND

### Método: GetLoanDetailsAsync

```csharp
public async Task<PrestamoDetalleDto?> GetLoanDetailsAsync(int prestamoId)
{
    var prestamo = await _context.Prestamos
        .Include(p => p.Cuotas)
  .Include(p => p.ProductoPrestamo)
        .FirstOrDefaultAsync(p => p.Id == prestamoId);
    
    // Información del préstamo
    string tipoPago = prestamo.ProductoPrestamo?.TipoPago ?? "Mensual";
    decimal tasaMora = prestamo.ProductoPrestamo?.TasaMora ?? 0.05m;
    decimal tasaMoraPorcentaje = tasaMora * 100;
    
    // Calcular mora para CADA cuota
    decimal moraTotalPrestamo = 0;
    int cuotasEnMora = 0;
    
    foreach (var cuota in prestamo.Cuotas)
    {
        // ? CALCULAR MORA INDIVIDUAL PARA ESTA CUOTA
     var resultadoMora = MoraCalculatorService.CalcularMora(
     cuota, 
            tipoPago, 
   tasaMoraPorcentaje
        );
     
        // Actualizar datos de la cuota
        cuota.MontoMoraAcumulada = resultadoMora.MontoMoraTotal;
cuota.EstaVencida = resultadoMora.EstaVencida;
    
 // Sumar a la mora total del préstamo
        if (resultadoMora.EstaVencida && resultadoMora.PeriodosEnMora > 0)
        {
       moraTotalPrestamo += resultadoMora.MontoMoraTotal;
            cuotasEnMora++;
        }
    }
    
    // Crear DTO con información completa
    var dto = new PrestamoDetalleDto
    {
     // ...datos del préstamo...
        MontoMora = moraTotalPrestamo,          // ? Total
        CuotasEnMora = cuotasEnMora,           // ? Contador
        
        // Cada cuota con su mora individual
        PlanPagos = prestamo.Cuotas.Select(c => new CuotaDto
        {
    // ...datos de cuota...
            MontoMoraAcumulada = resultadoMora.MontoMoraTotal,  // ? Mora individual
        TipoPeriodoMora = resultadoMora.TipoPeriodoMora,
         DescripcionMora = resultadoMora.DescripcionMora
        }).ToList()
    };
    
    return dto;
}
```

## ?? EJEMPLOS DE CÁLCULO

### Ejemplo 1: Préstamo Diario

```
Producto: Diario (vence cada 1 día)
Tasa de Mora: 5%

Cuota 1: RD$ 100 | Vence: 15/01 | Hoy: 18/01 | 3 días de atraso
  ? Períodos: 3 días
  ? Mora: 100 × 0.05 × 3 = RD$ 15.00

Cuota 2: RD$ 100 | Vence: 16/01 | Hoy: 18/01 | 2 días de atraso
  ? Períodos: 2 días
  ? Mora: 100 × 0.05 × 2 = RD$ 10.00

Cuota 3: RD$ 100 | Vence: 17/01 | Hoy: 18/01 | 1 día de atraso
  ? Períodos: 1 día
  ? Mora: 100 × 0.05 × 1 = RD$ 5.00

TOTAL MORA: RD$ 15.00 + RD$ 10.00 + RD$ 5.00 = RD$ 30.00
```

### Ejemplo 2: Préstamo Mensual

```
Producto: Mensual (vence cada 30 días)
Tasa de Mora: 5%

Cuota 1: RD$ 1,000 | Vence: 15/01 | Hoy: 18/03 | 62 días de atraso
? Períodos: floor(62 / 30) = 2 meses
  ? Mora: 1000 × 0.05 × 2 = RD$ 100.00

Cuota 2: RD$ 1,000 | Vence: 15/02 | Hoy: 18/03 | 31 días de atraso
  ? Períodos: floor(31 / 30) = 1 mes
  ? Mora: 1000 × 0.05 × 1 = RD$ 50.00

Cuota 3: RD$ 1,000 | Vence: 15/03 | Hoy: 18/03 | 3 días de atraso
  ? Períodos: floor(3 / 30) = 0 meses (aún no genera mora)
  ? Mora: 0

TOTAL MORA: RD$ 100.00 + RD$ 50.00 + RD$ 0.00 = RD$ 150.00
```

## ?? COMPONENTE REACT PARA MOSTRAR MORA

```jsx
import React from 'react';

const TablaPrestamoConMora = ({ prestamo }) => {
  return (
    <div className="prestamo-info">
      {/* Información General */}
    <h2>{prestamo.descripcionCompleta}</h2>
      
      {/* Alerta de Mora si existe */}
      {prestamo.tieneMora && (
   <div className="alerta-mora">
     <strong>?? Mora Acumulada: {prestamo.montoMoraFormateado}</strong>
          <p>{prestamo.descripcionMora}</p>
  </div>
      )}
      
    {/* Tabla de Cuotas */}
      <table className="tabla-cuotas">
        <thead>
          <tr>
            <th>#</th>
       <th>Vencimiento</th>
       <th>Capital</th>
        <th>Interés</th>
            <th>Total</th>
        <th>Mora Individual</th>
      <th>Saldo</th>
      <th>Estado</th>
       </tr>
  </thead>
      <tbody>
          {prestamo.planPagos.map((cuota) => (
        <tr 
    key={cuota.id}
       className={cuota.estaVencida ? 'vencida' : ''}
            >
           <td>{cuota.numeroCuota}</td>
    <td>{cuota.fechaVencimientoFormateada}</td>
     <td>{cuota.capitalFormateado}</td>
      <td>{cuota.interesFormateado}</td>
              <td>{cuota.montoTotalFormateado}</td>
              
       {/* ? MORA INDIVIDUAL DE ESTA CUOTA */}
   <td>
        {cuota.montoMoraAcumulada > 0 ? (
        <span className="mora-alerta">
{cuota.moraFormateada}
         <br/>
          <small>({cuota.descripcionMora})</small>
       </span>
                ) : (
        <span className="sin-mora">-</span>
          )}
    </td>
         
   <td>{cuota.desglose.saldoFormateado}</td>
    
       <td>
        <span className={`estado ${cuota.estado.toLowerCase()}`}>
          {cuota.estado}
       </span>
           </td>
            </tr>
     ))}
        </tbody>
      </table>
      
 {/* Resumen Total */}
      <div className="resumen-mora">
  <div className="item">
          <label>Total Cuotas Vencidas:</label>
   <span>{prestamo.cuotasEnMora}</span>
    </div>
        <div className="item">
          <label>Mora Total del Préstamo:</label>
          <span className="monto-mora">{prestamo.montoMoraFormateado}</span>
        </div>
      <div className="item">
          <label>Saldo Total Pendiente:</label>
          <span>{prestamo.saldoTotalPendienteFormateado}</span>
     </div>
   <div className="item total">
          <label>Total a Pagar (inc. mora):</label>
  <span>{prestamo.totalAPagarFormateado}</span>
        </div>
      </div>
    </div>
  );
};

export default TablaPrestamoConMora;
```

## ? VALIDACIONES IMPLEMENTADAS

?? **Mora por cuota**: Cada cuota calcula su propia mora independientemente  
?? **Mora acumulada**: Se suma la mora de TODAS las cuotas vencidas  
?? **Respeta tipo de pago**: Diario, Semanal, Quincenal o Mensual  
?? **Dinámica**: Se recalcula cada vez que se consulta el préstamo  
?? **Transparente**: El usuario ve exactamente cuánta mora hay por cuota  
?? **No duplicada**: La mora no se suma múltiples veces  

## ?? FLUJO COMPLETO

```
1. Usuario pide detalle del préstamo
   ?
2. Backend obtiene el préstamo y cuotas
   ?
3. Para CADA cuota:
   a. Verificar si está vencida
   b. Calcular días de atraso
   c. Convertir a períodos según tipo de pago
   d. Calcular mora individual
   ?
4. Sumar mora de todas las cuotas vencidas
   ?
5. Retornar DTO con:
   - Mora individual por cuota
 - Mora total del préstamo
   - Descripción legible por cuota
   ?
6. Frontend muestra tabla con todas las moras visibles
```

## ?? CHECKLIST DE IMPLEMENTACIÓN

- [x] MoraCalculatorService calcula mora por cuota
- [x] PrestamoService obtiene mora para cada cuota
- [x] PrestamoDetalleDto incluye mora total
- [x] CuotaDto incluye mora individual
- [x] PlanPagos devuelve todas las cuotas con sus moras
- [x] Frontend puede mostrar tabla con moras individuales
- [x] Documentación clara para desarrolladores React
