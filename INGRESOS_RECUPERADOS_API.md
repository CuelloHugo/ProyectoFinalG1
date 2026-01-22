# ?? API de Ingresos Recuperados

## Descripción

El backend ahora registra y expone todos los pagos realizados con un desglose detallado de:
- **Capital Recuperado**: Abono al monto principal del préstamo
- **Intereses Cobrados**: Ganancia por intereses
- **Mora Cobrada**: Penalizaciones por atraso

## Endpoints Disponibles

### 1. Resumen del Dashboard (Actualizado)
```
GET /api/dashboard/resumen
Authorization: Bearer {token}
Role: SuperAdmin
```

**Respuesta incluye ahora:**
```json
{
  "success": true,
  "data": {
    // Métricas financieras principales
    "carteraActiva": 50000.00,
    "carteraActivaFormateada": "RD$ 50,000.00",
    "fondoGlobal": 350000.00,
    "fondoGlobalFormateado": "RD$ 350,000.00",
    "totalRecaudado": 25000.00,
    "totalRecaudadoFormateado": "RD$ 25,000.00",
    "gananciasTotales": 5000.00,
    "gananciasTotalesFormateadas": "RD$ 5,000.00",
    "moraTotal": 500.00,
    "moraTotalFormateada": "RD$ 500.00",
    "totalDesembolsado": 100000.00,
    "totalDesembolsadoFormateado": "RD$ 100,000.00",

    // ? NUEVO: Desglose de Ingresos Recuperados
    "capitalRecuperado": 20000.00,
    "capitalRecuperadoFormateado": "RD$ 20,000.00",
    "interesesCobrados": 4500.00,
    "interesesCobradosFormateado": "RD$ 4,500.00",
    "moraCobrada": 500.00,
    "moraCobradaFormateada": "RD$ 500.00",
    "totalIngresosRecuperados": 25000.00,
    "totalIngresosRecuperadosFormateado": "RD$ 25,000.00",
    
    // ? NUEVO: Objeto de desglose para frontend
    "desgloseIngresos": {
      "capital": 20000.00,
      "capitalFormateado": "RD$ 20,000.00",
    "intereses": 4500.00,
 "interesesFormateado": "RD$ 4,500.00",
      "mora": 500.00,
      "moraFormateada": "RD$ 500.00",
      "total": 25000.00,
      "totalFormateado": "RD$ 25,000.00"
    },

    // ? NUEVO: Métricas del día
    "pagosHoy": 1500.00,
    "pagosHoyFormateado": "RD$ 1,500.00",
    "desembolsosHoy": 5000.00,
    "desembolsosHoyFormateado": "RD$ 5,000.00",
    "cuotasPagadasHoy": 3,

    // Contadores existentes
    "prestamosActivos": 10,
    "prestamosCompletados": 5,
    "pendientesDesembolso": 2,
    "solicitudesPendientes": 3,
  "prestamosRechazados": 1,
    "cuotasPagadas": 45,
    "cuotasPendientes": 60,
    "cuotasVencidas": 5,
    
    // ... otros campos
  }
}
```

---

### 2. Historial de Ingresos Recuperados (NUEVO)
```
GET /api/dashboard/ingresos?periodo=mes&limite=100
Authorization: Bearer {token}
Role: SuperAdmin
```

**Parámetros opcionales:**
| Parámetro | Valores | Default |
|-----------|---------|---------|
| periodo | hoy, semana, mes, trimestre, año, todo | mes |
| limite | 1-1000 | 100 |

**Respuesta:**
```json
{
  "success": true,
  "resumen": {
    "periodo": "mes",
  "fechaInicio": "2024-10-24T00:00:00Z",
    "fechaFin": "2024-11-24T12:00:00Z",
    "cantidadPagos": 45,
    
    // Totales por tipo
    "totalCapitalRecuperado": 20000.00,
    "totalCapitalFormateado": "RD$ 20,000.00",
    "totalInteresesCobrados": 4500.00,
    "totalInteresesFormateado": "RD$ 4,500.00",
    "totalMoraCobrada": 500.00,
    "totalMoraFormateado": "RD$ 500.00",
    
    // Gran total
    "totalIngresosRecuperados": 25000.00,
    "totalIngresosFormateado": "RD$ 25,000.00",
    
    // Estadísticas
    "pagosConMora": 5,
    "pagosSinMora": 40,
    "promedioIngresoPorPago": 555.56,
    "promedioFormateado": "RD$ 555.56"
  },
  "pagos": [
    {
      "pagoId": 123,
   "cuotaId": 123,
      "numeroCuota": 3,
      "prestamoId": 15,
      "fechaPago": "2024-11-24T10:30:00Z",
      "fechaPagoFormateada": "24/11/2024 10:30",
      
      // Desglose del pago
  "abonoCapital": 500.00,
      "abonoCapitalFormateado": "RD$ 500.00",
      "abonoInteres": 50.00,
      "abonoInteresFormateado": "RD$ 50.00",
      "montoMora": 25.00,
      "montoMoraFormateado": "RD$ 25.00",
      "totalPagado": 575.00,
      "totalPagadoFormateado": "RD$ 575.00",
      
    // Información del préstamo
      "productoNombre": "Préstamo Diario",
   "tipoPrestamo": "Diario",
      
      // Información del cliente
      "clienteId": 5,
      "clienteNombre": "Juan Pérez",
      "clienteEmail": "juan@email.com",
      
      // Estado
      "estado": "Pagada con Mora",
      "tieneMora": true
    }
  ]
}
```

---

### 3. Resumen Diario de Ingresos (NUEVO)
```
GET /api/dashboard/ingresos-diarios?dias=30
Authorization: Bearer {token}
Role: SuperAdmin
```

**Parámetros opcionales:**
| Parámetro | Descripción | Default |
|-----------|-------------|---------|
| dias | Cantidad de días hacia atrás | 30 |

**Respuesta:**
```json
{
  "success": true,
  "resumen": {
    "dias": 30,
"fechaInicio": "2024-10-25T00:00:00Z",
    "fechaFin": "2024-11-24T00:00:00Z",
    "totalDiasConPagos": 22,
    "totalPagos": 45,
    "totalCapital": 20000.00,
  "totalCapitalFormateado": "RD$ 20,000.00",
    "totalInteres": 4500.00,
    "totalInteresFormateado": "RD$ 4,500.00",
    "totalMora": 500.00,
    "totalMoraFormateado": "RD$ 500.00",
    "totalIngresos": 25000.00,
    "totalIngresosFormateado": "RD$ 25,000.00",
    "promedioDiario": 1136.36,
    "promedioDiarioFormateado": "RD$ 1,136.36"
  },
  "ingresosDiarios": [
    {
      "fecha": "2024-11-24T00:00:00Z",
      "fechaFormateada": "24/11/2024",
      "cantidadPagos": 5,
      "capital": 2500.00,
      "capitalFormateado": "RD$ 2,500.00",
      "interes": 500.00,
      "interesFormateado": "RD$ 500.00",
      "mora": 50.00,
    "moraFormateado": "RD$ 50.00",
      "total": 3050.00,
      "totalFormateado": "RD$ 3,050.00"
    },
    // ... más días
  ]
}
```

---

## Uso en React

### Ejemplo: Dashboard con Desglose de Ingresos

```jsx
import { useState, useEffect } from 'react';

const DashboardIngresos = () => {
  const [resumen, setResumen] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    fetchResumen();
  }, []);

  const fetchResumen = async () => {
    try {
      const response = await fetch('/api/dashboard/resumen', {
        headers: { 'Authorization': `Bearer ${token}` }
 });
      const data = await response.json();
      if (data.success) {
        setResumen(data.data);
   }
    } catch (error) {
      console.error('Error:', error);
    } finally {
      setLoading(false);
    }
  };

  if (loading) return <div>Cargando...</div>;

  return (
    <div className="dashboard">
      {/* Tarjeta Principal de Ingresos */}
      <div className="card">
  <h2>?? Total Ingresos Recuperados</h2>
        <h1>{resumen.totalIngresosRecuperadosFormateado}</h1>
 
      {/* Desglose */}
        <div className="desglose">
   <div className="item">
            <span>Capital:</span>
    <span>{resumen.desgloseIngresos.capitalFormateado}</span>
     </div>
       <div className="item">
       <span>Intereses:</span>
            <span>{resumen.desgloseIngresos.interesesFormateado}</span>
          </div>
        <div className="item">
            <span>Mora:</span>
            <span>{resumen.desgloseIngresos.moraFormateada}</span>
    </div>
        </div>
      </div>

    {/* Métricas del Día */}
      <div className="card">
        <h3>?? Hoy</h3>
        <p>Pagos recibidos: {resumen.pagosHoyFormateado}</p>
   <p>Cuotas pagadas: {resumen.cuotasPagadasHoy}</p>
      <p>Desembolsos: {resumen.desembolsosHoyFormateado}</p>
      </div>
    </div>
  );
};
```

### Ejemplo: Tabla de Historial de Pagos

```jsx
const HistorialIngresos = () => {
  const [data, setData] = useState({ resumen: null, pagos: [] });
  const [periodo, setPeriodo] = useState('mes');

  const fetchIngresos = async () => {
    const response = await fetch(`/api/dashboard/ingresos?periodo=${periodo}`, {
      headers: { 'Authorization': `Bearer ${token}` }
    });
    const result = await response.json();
    if (result.success) {
    setData(result);
    }
  };

  return (
    <div>
      {/* Filtro de período */}
      <select value={periodo} onChange={e => setPeriodo(e.target.value)}>
      <option value="hoy">Hoy</option>
  <option value="semana">Esta Semana</option>
        <option value="mes">Este Mes</option>
        <option value="trimestre">Trimestre</option>
     <option value="año">Este Año</option>
        <option value="todo">Todo</option>
    </select>

      {/* Resumen */}
      {data.resumen && (
  <div className="resumen">
    <p>Total: {data.resumen.totalIngresosFormateado}</p>
          <p>Capital: {data.resumen.totalCapitalFormateado}</p>
     <p>Intereses: {data.resumen.totalInteresesFormateado}</p>
          <p>Mora: {data.resumen.totalMoraFormateado}</p>
        </div>
      )}

  {/* Tabla de pagos */}
      <table>
        <thead>
   <tr>
         <th>Fecha</th>
    <th>Cliente</th>
       <th>Préstamo</th>
        <th>Cuota</th>
 <th>Capital</th>
            <th>Interés</th>
    <th>Mora</th>
          <th>Total</th>
      </tr>
        </thead>
        <tbody>
          {data.pagos.map(pago => (
            <tr key={pago.pagoId}>
  <td>{pago.fechaPagoFormateada}</td>
 <td>{pago.clienteNombre}</td>
          <td>#{pago.prestamoId}</td>
    <td>#{pago.numeroCuota}</td>
       <td>{pago.abonoCapitalFormateado}</td>
              <td>{pago.abonoInteresFormateado}</td>
           <td className={pago.tieneMora ? 'text-red' : ''}>
    {pago.montoMoraFormateado}
    </td>
              <td><strong>{pago.totalPagadoFormateado}</strong></td>
        </tr>
     ))}
        </tbody>
 </table>
    </div>
  );
};
```

---

## Flujo Completo de Registro de Pagos

```
???????????????????????????????????????????????????????????????????
?       PROCESO DE PAGO DE CUOTA                 ?
???????????????????????????????????????????????????????????????????
?         ?
?   1. Cliente llega a sucursal   ?
?     ?     ?
?   2. Analista procesa pago        ?
?    POST /api/prestamos/{id}/pagar-cuota       ?
?       ?            ?
?   3. Sistema registra:    ?
?    ??? MontoPrincipal (Capital)       ?
?      ??? MontoInteres (Interés)  ?
?      ??? MontoMoraAcumulada (si aplica)      ?
?      ??? MontoPagado (Total = Capital + Interés + Mora)         ?
?      ??? FechaPagoReal (Timestamp)       ?
? ??? Estado: "Pagada" o "Pagada con Mora"            ?
?        ?          ?
?   4. Dashboard refleja automáticamente:            ?
?      ??? TotalIngresosRecuperados ? Suma de MontoPagado     ?
?      ??? CapitalRecuperado ? Suma de MontoPrincipal           ?
?      ??? InteresesCobrados ? Suma de MontoInteres               ?
?      ??? MoraCobrada ? Suma de MontoMoraAcumulada  ?
?      ??? PagosHoy ? Pagos del día actual           ?
?        ?
???????????????????????????????????????????????????????????????????
```

---

## Campos Calculados

| Campo | Fórmula |
|-------|---------|
| TotalIngresosRecuperados | CapitalRecuperado + InteresesCobrados + MoraCobrada |
| CapitalRecuperado | SUM(cuotas.MontoPrincipal) WHERE estado IN ('Pagada', 'Pagada con Mora') |
| InteresesCobrados | SUM(cuotas.MontoInteres) WHERE estado IN ('Pagada', 'Pagada con Mora') |
| MoraCobrada | SUM(cuotas.MontoMoraAcumulada) WHERE estado = 'Pagada con Mora' |
| BalanceNeto | TotalRecaudado - TotalDesembolsado |

---

## Notas Importantes

1. **Los pagos se registran automáticamente** cuando el analista procesa una cuota.
2. **El desglose es en tiempo real** - cada consulta al dashboard muestra datos actualizados.
3. **El historial es consultable por período** - permite análisis financiero por fechas.
4. **Compatible con todos los tipos de préstamo** - Diario, Semanal, Quincenal, Mensual.
