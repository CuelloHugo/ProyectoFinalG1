# Guía de Plazo y Mora para el Frontend

> **?? IMPORTANTE**: Desde el 2025, el backend calcula y envía la mora de **TODAS las cuotas vencidas**, no solo de una. Cada cuota tiene su propia mora individual.

## ?? Cambio Principal

### Antes
- Solo se mostraba la mora de la primera cuota vencida
- La mora total era incierta

### Ahora ?
- **Cada cuota vencida calcula su propia mora independientemente**
- **La mora se suma para todas las cuotas vencidas**
- **El analista ve toda la información desglosada**

---

## Campos de Plazo Según Tipo de Pago

El backend ahora envía toda la información necesaria para mostrar correctamente el plazo según el tipo de préstamo.

### Campos Disponibles en `PrestamoDetalleDto`

| Campo | Descripción | Ejemplo |
|-------|-------------|---------|
| `tipoPago` | Tipo de pago: Diario, Semanal, Quincenal, Mensual | `"Mensual"` |
| `numeroCuotas` | Número total de cuotas | `10` |
| `plazoFormateado` | Plazo con unidad correcta | `"10 meses"` / `"10 días"` |
| `plazoConEtiqueta` | Con etiqueta "Plazo:" | `"Plazo: 10 meses"` |
| `plazoTexto` | Solo el texto del plazo | `"10 meses"` |
| `unidadPlazo` | Unidad singular | `"mes"` / `"día"` |
| `unidadPlazoPlural` | Unidad plural | `"meses"` / `"días"` |
| `tipoPagoDescripcion` | Descripción completa | `"Pago Mensual"` |
| `frecuenciaPago` | Frecuencia de pago | `"Cada 30 días"` |
| `cuotaSegunTipo` | Etiqueta de cuota | `"Cuota Mensual"` |

---

## ?? Campos de Mora (NOVO)

### A Nivel de Préstamo

| Campo | Descripción | Ejemplo |
|-------|-------------|---------|
| `montoMora` | **Suma de mora de TODAS las cuotas vencidas** | `150.00` |
| `montoMoraFormateado` | Formateado | `"RD$ 150.00"` |
| `diasEnMora` | Días desde la primera cuota vencida | `7` |
| `cuotasEnMora` | **Cantidad de cuotas con mora** | `3` |
| `tieneMora` | Indica si hay mora | `true` |
| `etiquetaMora` | Etiqueta según tipo | `"Mora Diaria (5%)"` |
| `descripcionMora` | Cómo se aplica | `"Se cobra 5% por cada día de atraso"` |

### Por Cada Cuota (en PlanPagos)

| Campo | Descripción | Ejemplo |
|-------|-------------|---------|
| `montoMoraAcumulada` | **Mora individual de esta cuota** | `50.00` |
| `moraFormateada` | Formateado | `"RD$ 50.00"` |
| `tipoPago` | Tipo de pago | `"Diario"` |
| `tasaMora` | Tasa de mora | `0.05` |
| `periodosEnMora` | Períodos vencidos | `3` |
| `tipoPeriodoMora` | Tipo de período | `"días"` |
| `descripcionMora` | **Descripción individual** | `"3 días de mora"` |
| `estaVencida` | Si está vencida | `true` |

---

## ?? Ejemplo de Respuesta Completa

```json
{
  "id": 15,
  "estado": "Activo",
  "tipoPago": "Diario",
  "plazoFormateado": "10 días",
  
  // ? MORA A NIVEL DE PRÉSTAMO
  "montoMora": 75.00,
  "montoMoraFormateado": "RD$ 75.00",
  "diasEnMora": 7,
  "cuotasEnMora": 3,
  "tieneMora": true,
  "etiquetaMora": "Mora Diaria (5%)",
  "descripcionMora": "Se cobra 5% por cada día de atraso",
  
  "planPagos": [
    {
      "numeroCuota": 1,
      "estado": "Pagada",
      "montoTotal": 100.00,
   "montoMoraAcumulada": 0.00,
      "moraFormateada": "RD$ 0.00"
    },
    {
      "numeroCuota": 2,
      "estado": "Pagada",
      "montoTotal": 100.00,
      "montoMoraAcumulada": 0.00,
      "moraFormateada": "RD$ 0.00"
    },
    {
"numeroCuota": 3,
   "estado": "Atrasada",
      "montoTotal": 100.00,
    "montoMoraAcumulada": 25.00,        // ? Mora de cuota 3
      "moraFormateada": "RD$ 25.00",
"periodosEnMora": 3,
      "tipoPeriodoMora": "días",
      "descripcionMora": "3 días de mora",
   "estaVencida": true
  },
    {
      "numeroCuota": 4,
    "estado": "Atrasada",
      "montoTotal": 100.00,
      "montoMoraAcumulada": 20.00,        // ? Mora de cuota 4
      "moraFormateada": "RD$ 20.00",
      "periodosEnMora": 2,
      "tipoPeriodoMora": "días",
      "descripcionMora": "2 días de mora",
      "estaVencida": true
    },
    {
      "numeroCuota": 5,
      "estado": "Atrasada",
      "montoTotal": 100.00,
      "montoMoraAcumulada": 30.00,   // ? Mora de cuota 5
  "moraFormateada": "RD$ 30.00",
      "periodosEnMora": 3,
      "tipoPeriodoMora": "días",
      "descripcionMora": "3 días de mora",
      "estaVencida": true
    }
  ]
}
```

**Total mora del préstamo**: 0 + 0 + 25 + 20 + 30 = **RD$ 75.00** ?

---

## ??? Visualización Recomendada

### 1. Card de Mora (Header)

```jsx
{prestamo.tieneMora && (
  <div className="alerta-mora">
    <h3>?? Mora Acumulada</h3>
    <div className="monto">{prestamo.montoMoraFormateado}</div>
    <p>{prestamo.descripcionMora}</p>
    <div className="resumen">
     <span>{prestamo.cuotasEnMora} cuota(s) vencida(s)</span>
      <span>{prestamo.diasEnMora} día(s) de atraso</span>
  </div>
  </div>
)}
```

### 2. Tabla de Cuotas

```jsx
<table>
  <thead>
    <tr>
 <th>#</th>
      <th>Vencimiento</th>
      <th>Capital</th>
      <th>Interés</th>
      <th>Total</th>
      <th>Mora Individual</th>     {/* ? NUEVO */}
      <th>Saldo</th>
   <th>Estado</th>
    </tr>
  </thead>
  <tbody>
    {prestamo.planPagos.map((cuota) => (
      <tr key={cuota.id}>
        <td>{cuota.numeroCuota}</td>
        <td>{cuota.fechaVencimientoFormateada}</td>
        <td>RD$ {cuota.desglose.capitalFormateado}</td>
 <td>RD$ {cuota.desglose.interesFormateado}</td>
     <td>RD$ {cuota.montoTotalFormateado}</td>
        
        {/* ? MORA INDIVIDUAL DE ESTA CUOTA */}
        <td className={cuota.montoMoraAcumulada > 0 ? 'mora' : ''}>
          {cuota.montoMoraAcumulada > 0 ? (
            <>
   <strong>{cuota.moraFormateada}</strong>
      <br/>
              <small>({cuota.descripcionMora})</small>
   </>
   ) : (
   '-'
          )}
        </td>
        
        <td>RD$ {cuota.desglose.saldoFormateado}</td>
        <td>
          <span className={`estado ${cuota.estado.toLowerCase()}`}>
         {cuota.estado}
         {cuota.estaVencida && ' ??'}
          </span>
    </td>
      </tr>
    ))}
  </tbody>
</table>
```

---

## ?? Lógica de Cálculo (Backend)

### Para cada cuota vencida:

```
diasAtraso = hoy - fechaVencimiento

// Según el tipo de pago:
Diario:     periodos = diasAtraso
Semanal:    periodos = floor(diasAtraso / 7)
Quincenal:  periodos = floor(diasAtraso / 15)
Mensual:    periodos = floor(diasAtraso / 30)

// Mora de esta cuota:
mora = montoTotal × (tasaMora / 100) × periodos
```

### Mora total del préstamo:

```
moraTotalPrestamo = ? moraPorCuota (solo cuotas vencidas)
```

---

## ?? Ejemplo de Uso en React

```jsx
import React, { useState, useEffect } from 'react';
import api from '../services/api';

const DashboardPrestamo = ({ prestamoId }) => {
  const [prestamo, setPrestamo] = useState(null);
  
  useEffect(() => {
    const fetchPrestamo = async () => {
      const response = await api.get(`/api/prestamos/${prestamoId}`);
      setPrestamo(response.data);
 };
    fetchPrestamo();
  }, [prestamoId]);
  
  if (!prestamo) return <div>Cargando...</div>;

  return (
    <div>
      <h1>Préstamo #{prestamo.id}</h1>
      
      {/* Información General */}
      <div className="info-grid">
        <div className="card">
  <h3>Plazo</h3>
          <p>{prestamo.plazoFormateado}</p>  {/* "10 días", "6 meses", etc. */}
        </div>
        <div className="card">
       <h3>Monto</h3>
          <p>{prestamo.montoAprobadoFormateado}</p>
    </div>
   </div>
      
      {/* ? ALERTA DE MORA */}
      {prestamo.tieneMora && (
        <div className="alerta-mora">
         <h3>?? Mora Acumulada: {prestamo.montoMoraFormateado}</h3>
        <p>{prestamo.descripcionMora}</p>
      <p>Cuotas vencidas: {prestamo.cuotasEnMora} | Días: {prestamo.diasEnMora}</p>
        </div>
      )}
      
      {/* TABLA CON MORA INDIVIDUAL */}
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
            <tr key={cuota.id} className={cuota.estaVencida ? 'vencida' : ''}>
   <td>{cuota.numeroCuota}</td>
      <td>{new Date(cuota.fechaVencimiento).toLocaleDateString()}</td>
       <td>RD$ {cuota.montoPrincipal.toFixed(2)}</td>
              <td>RD$ {cuota.montoInteres.toFixed(2)}</td>
       <td>RD$ {cuota.montoTotal.toFixed(2)}</td>
 
    {/* MORA INDIVIDUAL */}
  <td className={cuota.montoMoraAcumulada > 0 ? 'mora' : ''}>
    {cuota.montoMoraAcumulada > 0 ? (
     <div>
            <strong>{cuota.moraFormateada}</strong>
       <small> ({cuota.descripcionMora})</small>
      </div>
            ) : (
             '-'
    )}
              </td>
              
         <td>RD$ {cuota.saldoPendiente.toFixed(2)}</td>
        <td className={`estado-${cuota.estado.toLowerCase()}`}>
           {cuota.estado}
  {cuota.estaVencida && ' ??'}
    </td>
      </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
};

export default DashboardPrestamo;
```

---

## ? Ejemplos por Tipo de Préstamo

### Préstamo Diario (10 cuotas)
```json
{
  "tipoPago": "Diario",
  "numeroCuotas": 10,
  "plazoFormateado": "10 días",
  "cuotaSegunTipo": "Cuota Diaria",
  "montoMora": 75.00,
  "cuotasEnMora": 3
}
```

### Préstamo Semanal (6 cuotas)
```json
{
  "tipoPago": "Semanal",
  "numeroCuotas": 6,
  "plazoFormateado": "6 semanas",
  "cuotaSegunTipo": "Cuota Semanal",
  "montoMora": 30.00,
  "cuotasEnMora": 2
}
```

### Préstamo Quincenal (4 cuotas)
```json
{
  "tipoPago": "Quincenal",
  "numeroCuotas": 4,
  "plazoFormateado": "4 quincenas",
  "cuotaSegunTipo": "Cuota Quincenal",
  "montoMora": 50.00,
  "cuotasEnMora": 1
}
```

### Préstamo Mensual (10 cuotas)
```json
{
  "tipoPago": "Mensual",
  "numeroCuotas": 10,
  "plazoFormateado": "10 meses",
  "cuotaSegunTipo": "Cuota Mensual",
  "montoMora": 100.00,
  "cuotasEnMora": 2
}
```

---

## Resumen de Cambios Importantes

1. **? Cada cuota tiene `montoMoraAcumulada`** (su mora individual)
2. **? El préstamo tiene `montoMora`** (suma de todas las moras)
3. **? `cuotasEnMora`** cuenta cuántas cuotas tienen mora
4. **? `descripcionMora` por cuota** es individual y legible
5. **? Los plazos se muestran correctamente**: días, semanas, quincenas o meses
6. **? La mora es dinámica**: se recalcula siempre

---

## ?? Próximos Pasos para el Frontend

1. Actualizar tabla de cuotas para mostrar `montoMoraAcumulada`
2. Crear card visible con `montoMora` total
3. Mostrar `descripcionMora` al pasar el mouse
4. Usar `plazoFormateado` en lugar de mostrar "meses" fijo
5. Verificar que `cuotasEnMora` se usa en alertas
