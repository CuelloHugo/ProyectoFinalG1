# Guía de Integración: Mora por Cuota en el Dashboard del Analista

## ?? Objetivo

Asegurar que el analista visualice correctamente:
- La mora **individual** de cada cuota vencida
- La mora **total acumulada** del préstamo
- El desglose **detallado** de cómo se calcula

---

## ?? API Response Structure

### GET `/api/prestamos/{prestamoId}`

```json
{
  "id": 15,
  "estado": "Activo",
  "tipoPago": "Diario",
  "numeroCuotas": 10,
  "plazoFormateado": "10 días",
  
  // ? MORA A NIVEL DE PRÉSTAMO
  "montoMora": 75.00,
  "montoMoraFormateado": "RD$ 75.00",
  "diasEnMora": 7,
  "cuotasEnMora": 3,
  "tieneMora": true,
  "etiquetaMora": "Mora Diaria (5%)",
  "descripcionMora": "Se cobra 5% por cada día de atraso",
  
  // Todas las cuotas con mora individual
  "planPagos": [
    {
      "id": 1,
      "numeroCuota": 1,
      "estado": "Pagada",
      "fechaVencimiento": "2024-11-15T00:00:00Z",
      "montoTotal": 100.00,
      "montoPagado": 100.00,
      
      // ? MORA INDIVIDUAL (cuota pagada = sin mora)
      "montoMoraAcumulada": 0.00,
      "moraFormateada": "RD$ 0.00",
      "periodosEnMora": 0,
      "tipoPeriodoMora": "ninguno",
      "descripcionMora": "Sin mora",
      
      "estaVencida": false,
      "saldoPendiente": 0.00
    },
    {
      "id": 3,
      "numeroCuota": 3,
      "estado": "Atrasada",
      "fechaVencimiento": "2025-01-09T00:00:00Z",
      "montoTotal": 100.00,
   "montoPagado": 0.00,
      
      // ? MORA INDIVIDUAL (cuota vencida = con mora)
      "montoMoraAcumulada": 25.00,
"moraFormateada": "RD$ 25.00",
   "periodosEnMora": 3,
      "tipoPeriodoMora": "días",
      "descripcionMora": "3 días de mora",
      
      "estaVencida": true,
      "saldoPendiente": 100.00,
      
      // Desglose completo
      "desglose": {
    "capital": 100.00,
        "capitalFormateado": "RD$ 100.00",
        "interes": 0.00,
        "interesFormateado": "RD$ 0.00",
        "etiquetaMora": "Mora / Recargo 5% Diario:",
        "mora": 25.00,
        "moraFormateada": "RD$ 25.00",
   "saldo": 100.00,
     "saldoFormateado": "RD$ 100.00",
        "tipoPago": "Diario",
        "tasaMora": 0.05,
        "periodosEnMora": 3,
  "tipoPeriodoMora": "días",
        "descripcionMora": "3 días de mora"
      }
    },
    {
      "id": 4,
  "numeroCuota": 4,
      "estado": "Atrasada",
      "fechaVencimiento": "2025-01-10T00:00:00Z",
    "montoTotal": 100.00,
 "montoPagado": 0.00,
      
      // ? MORA INDIVIDUAL
      "montoMoraAcumulada": 20.00,
   "moraFormateada": "RD$ 20.00",
      "periodosEnMora": 2,
      "tipoPeriodoMora": "días",
      "descripcionMora": "2 días de mora",
      
      "estaVencida": true,
      "saldoPendiente": 100.00
    },
    {
      "id": 5,
      "numeroCuota": 5,
      "estado": "Atrasada",
"fechaVencimiento": "2025-01-11T00:00:00Z",
      "montoTotal": 100.00,
      "montoPagado": 0.00,
      
      // ? MORA INDIVIDUAL
      "montoMoraAcumulada": 30.00,
      "moraFormateada": "RD$ 30.00",
 "periodosEnMora": 3,
      "tipoPeriodoMora": "días",
      "descripcionMora": "3 días de mora",
      
 "estaVencida": true,
      "saldoPendiente": 100.00
    }
  ]
}
```

---

## ??? Implementación React

### 1. Hook para Obtener Datos del Préstamo

```javascript
// hooks/usePrestamo.js
import { useState, useEffect } from 'react';
import api from '../services/api';

export const usePrestamo = (prestamoId) => {
  const [prestamo, setPrestamo] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  
  useEffect(() => {
    const fetchPrestamo = async () => {
      try {
   const response = await api.get(`/api/prestamos/${prestamoId}`);
     setPrestamo(response.data);
      } catch (err) {
        setError(err.message);
      } finally {
        setLoading(false);
      }
    };
    
    fetchPrestamo();
  }, [prestamoId]);
  
  return { prestamo, loading, error };
};
```

### 2. Componente: Tarjeta de Mora (Header)

```jsx
// components/TarjetaMora.jsx
import React from 'react';
import './TarjetaMora.css';

const TarjetaMora = ({ prestamo }) => {
  if (!prestamo?.tieneMora) {
    return (
      <div className="tarjeta tarjeta-sin-mora">
     <p>? Sin mora - Todas las cuotas al día</p>
      </div>
    );
  }
  
  return (
    <div className="tarjeta tarjeta-mora">
      <div className="header">
        <h3>?? Mora Acumulada</h3>
        <span className="badge">{prestamo.cuotasEnMora} cuota(s)</span>
      </div>
      
   <div className="monto">
        <span className="label">Total Mora:</span>
        <span className="valor">{prestamo.montoMoraFormateado}</span>
      </div>
      
      <div className="descripcion">
    <p>
          <strong>{prestamo.etiquetaMora}</strong><br/>
     {prestamo.descripcionMora}
        </p>
    </div>
      
      <div className="resumen">
  <div className="item">
          <span className="label">Cuotas Vencidas:</span>
    <span className="valor">{prestamo.cuotasEnMora}</span>
        </div>
        <div className="item">
          <span className="label">Días en Mora:</span>
          <span className="valor">{prestamo.diasEnMora}</span>
        </div>
      </div>
    </div>
  );
};

export default TarjetaMora;
```

```css
/* components/TarjetaMora.css */
.tarjeta {
  border-radius: 8px;
  padding: 16px;
  margin-bottom: 16px;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
}

.tarjeta-sin-mora {
  background-color: #d4edda;
  border-left: 4px solid #28a745;
  color: #155724;
}

.tarjeta-mora {
  background-color: #fff3cd;
  border-left: 4px solid #ffc107;
  color: #856404;
}

.tarjeta h3 {
  margin: 0 0 12px 0;
  font-size: 18px;
}

.badge {
  background-color: #ff5722;
  color: white;
  padding: 4px 8px;
  border-radius: 12px;
  font-size: 12px;
  margin-left: 8px;
}

.monto {
  margin: 12px 0;
  display: flex;
  justify-content: space-between;
  font-size: 18px;
  font-weight: bold;
}

.valor {
  color: #d32f2f;
  font-size: 24px;
}

.descripcion p {
  margin: 8px 0;
  font-size: 14px;
}

.resumen {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 12px;
margin-top: 12px;
}

.resumen .item {
  display: flex;
  justify-content: space-between;
}

.resumen .label {
  font-weight: 600;
}
```

### 3. Tabla de Cuotas con Mora Individual

```jsx
// components/TablaCuotasConMora.jsx
import React from 'react';
import './TablaCuotasConMora.css';

const TablaCuotasConMora = ({ cuotas }) => {
  return (
    <div className="tabla-container">
      <h3>Plan de Pagos</h3>
      
      <table className="tabla-cuotas">
        <thead>
       <tr>
            <th style={{ width: '5%' }}>#</th>
       <th style={{ width: '15%' }}>Vencimiento</th>
            <th style={{ width: '12%' }}>Capital</th>
            <th style={{ width: '12%' }}>Interés</th>
            <th style={{ width: '12%' }}>Total</th>
   <th style={{ width: '15%' }}>Mora Individual</th>
        <th style={{ width: '12%' }}>Saldo</th>
    <th style={{ width: '15%' }}>Estado</th>
          </tr>
        </thead>
        
     <tbody>
          {cuotas?.map((cuota) => (
            <tr 
  key={cuota.id}
      className={`fila-cuota ${cuota.estaVencida ? 'vencida' : ''} ${cuota.estado.toLowerCase()}`}
        title={cuota.estaVencida ? cuota.descripcionMora : ''}
       >
       <td className="numero">{cuota.numeroCuota}</td>
              
    <td className="fecha">
  {new Date(cuota.fechaVencimiento).toLocaleDateString('es-ES')}
  </td>
     
    <td className="monto">
           RD$ {cuota.desglose?.capitalFormateado || '0.00'}
        </td>
        
    <td className="monto">
 RD$ {cuota.desglose?.interesFormateado || '0.00'}
       </td>
    
   <td className="monto">
      RD$ {cuota.montoTotalFormateado}
              </td>
              
  {/* ? MORA INDIVIDUAL DE ESTA CUOTA */}
  <td className="mora">
              {cuota.montoMoraAcumulada > 0 ? (
       <div className="mora-contenido">
           <div className="mora-monto">
     {cuota.moraFormateada}
           </div>
 <div className="mora-detalle">
   {cuota.descripcionMora}
             </div>
      </div>
     ) : (
              <span className="sin-mora">-</span>
       )}
              </td>
      
       <td className="monto">
  RD$ {cuota.desglose?.saldoFormateado || '0.00'}
              </td>
              
  <td className={`estado estado-${cuota.estado.toLowerCase()}`}>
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

export default TablaCuotasConMora;
```

```css
/* components/TablaCuotasConMora.css */
.tabla-container {
  margin: 20px 0;
}

.tabla-container h3 {
  margin-bottom: 12px;
  font-size: 16px;
}

.tabla-cuotas {
  width: 100%;
  border-collapse: collapse;
  font-size: 13px;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
}

.tabla-cuotas thead {
  background-color: #f5f5f5;
  font-weight: 600;
}

.tabla-cuotas thead th {
  padding: 12px 8px;
  text-align: left;
  border-bottom: 2px solid #ddd;
}

.tabla-cuotas tbody tr {
  border-bottom: 1px solid #eee;
  transition: background-color 0.2s;
}

.tabla-cuotas tbody tr:hover {
  background-color: #f9f9f9;
}

/* Fila vencida */
.tabla-cuotas tr.vencida {
  background-color: #fffaeb;
}

.tabla-cuotas tr.vencida:hover {
  background-color: #fff5d6;
}

.tabla-cuotas td {
  padding: 10px 8px;
}

.tabla-cuotas .numero {
  font-weight: bold;
  text-align: center;
}

.tabla-cuotas .fecha {
  text-align: center;
  white-space: nowrap;
}

.tabla-cuotas .monto {
  text-align: right;
  font-family: 'Courier New', monospace;
}

/* Celda de Mora */
.tabla-cuotas .mora {
  font-weight: 600;
  text-align: center;
}

.mora-contenido {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 4px;
}

.mora-monto {
  color: #d32f2f;
  font-size: 14px;
  font-weight: bold;
}

.mora-detalle {
  font-size: 11px;
  color: #666;
  white-space: nowrap;
}

.sin-mora {
  color: #999;
font-weight: normal;
}

/* Estado */
.tabla-cuotas .estado {
text-align: center;
  padding: 6px 8px;
  border-radius: 4px;
font-size: 12px;
  font-weight: 600;
}

.estado-pagada {
  background-color: #d4edda;
  color: #155724;
}

.estado-atrasada {
  background-color: #f8d7da;
  color: #721c24;
}

.estado-pendiente {
  background-color: #e7f3ff;
  color: #004085;
}

.estado-parcial {
  background-color: #fff3cd;
  color: #856404;
}
```

### 4. Modal para Detalles de Mora de una Cuota

```jsx
// components/ModalDetallesMora.jsx
import React from 'react';
import './ModalDetallesMora.css';

const ModalDetallesMora = ({ cuota, onClose }) => {
  if (!cuota) return null;
  
  const moraInfo = {
    capital: cuota.desglose?.capital || 0,
    interes: cuota.desglose?.interes || 0,
    mora: cuota.montoMoraAcumulada || 0,
    saldo: cuota.desglose?.saldo || 0,
  };
  
  const totalAPagar = moraInfo.capital + moraInfo.interes + moraInfo.mora;
  
  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal-contenido" onClick={e => e.stopPropagation()}>
        <button className="btn-cerrar" onClick={onClose}>?</button>
        
   <h2>Detalles de Mora - Cuota #{cuota.numeroCuota}</h2>
  
    {/* Información de Vencimiento */}
     <div className="seccion">
          <h3>Vencimiento</h3>
          <div className="fila">
    <span className="label">Fecha de Vencimiento:</span>
            <span className="valor">
 {new Date(cuota.fechaVencimiento).toLocaleDateString('es-ES')}
            </span>
          </div>
          <div className="fila">
    <span className="label">Estado:</span>
    <span className={`estado-badge estado-${cuota.estado.toLowerCase()}`}>
    {cuota.estado}
         </span>
       </div>
        </div>
    
        {/* Desglose de Montos */}
        <div className="seccion">
 <h3>Desglose</h3>
          <div className="tabla-desglose">
            <div className="fila-desglose">
          <span className="concepto">Capital:</span>
      <span className="monto">RD$ {moraInfo.capital.toFixed(2)}</span>
            </div>
<div className="fila-desglose">
       <span className="concepto">Interés:</span>
   <span className="monto">RD$ {moraInfo.interes.toFixed(2)}</span>
            </div>
            <div className="fila-desglose separador">
   <span className="concepto subtotal">Subtotal:</span>
              <span className="monto subtotal">
RD$ {(moraInfo.capital + moraInfo.interes).toFixed(2)}
         </span>
            </div>
</div>
   </div>
        
  {/* Información de Mora */}
        {cuota.montoMoraAcumulada > 0 && (
     <div className="seccion">
    <h3>?? Mora Acumulada</h3>
    <div className="info-mora">
              <p className="etiqueta">{cuota.desglose?.etiquetaMora}</p>
              <div className="monto-mora">
   {cuota.moraFormateada}
   </div>
      <div className="detalles-mora">
  <div className="fila">
<span className="label">Tipo de Préstamo:</span>
     <span className="valor">{cuota.tipoPago}</span>
         </div>
<div className="fila">
       <span className="label">Tasa de Mora:</span>
      <span className="valor">{(cuota.tasaMora * 100).toFixed(1)}%</span>
              </div>
        <div className="fila">
     <span className="label">Períodos en Mora:</span>
        <span className="valor">
         {cuota.periodosEnMora} {cuota.tipoPeriodoMora}
       </span>
    </div>
     <div className="fila">
             <span className="label">Descripción:</span>
         <span className="valor">{cuota.descripcionMora}</span>
                </div>
          </div>
    <div className="explicacion">
     <strong>Cálculo:</strong><br/>
        RD$ {moraInfo.capital.toFixed(2)} × {(cuota.tasaMora * 100).toFixed(1)}% × {cuota.periodosEnMora} 
       {cuota.tipoPeriodoMora.charAt(0).toUpperCase() + cuota.tipoPeriodoMora.slice(1)} = 
         RD$ {moraInfo.mora.toFixed(2)}
              </div>
            </div>
          </div>
        )}
        
        {/* Total a Pagar */}
    <div className="seccion total">
          <div className="fila-total">
     <span className="concepto">Total a Pagar:</span>
  <span className="monto-total">RD$ {totalAPagar.toFixed(2)}</span>
       </div>
 </div>
        
      <button className="btn-cerrar-modal" onClick={onClose}>
          Cerrar
        </button>
      </div>
 </div>
  );
};

export default ModalDetallesMora;
```

```css
/* components/ModalDetallesMora.css */
.modal-overlay {
position: fixed;
  top: 0;
  left: 0;
right: 0;
  bottom: 0;
  background-color: rgba(0, 0, 0, 0.5);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 1000;
}

.modal-contenido {
  background: white;
  border-radius: 8px;
  padding: 24px;
  max-width: 600px;
  width: 90%;
  max-height: 80vh;
  overflow-y: auto;
  box-shadow: 0 4px 20px rgba(0, 0, 0, 0.15);
  position: relative;
}

.btn-cerrar {
  position: absolute;
  top: 12px;
  right: 12px;
  background: none;
  border: none;
  font-size: 24px;
  cursor: pointer;
  color: #999;
}

.btn-cerrar:hover {
  color: #333;
}

.modal-contenido h2 {
  margin: 0 0 24px 0;
font-size: 20px;
  color: #333;
}

.seccion {
  margin-bottom: 24px;
  padding-bottom: 16px;
  border-bottom: 1px solid #eee;
}

.seccion h3 {
  margin: 0 0 12px 0;
  font-size: 14px;
  font-weight: 600;
  color: #666;
  text-transform: uppercase;
  letter-spacing: 0.5px;
}

.seccion.total {
  border: none;
  padding: 16px;
  background-color: #f5f5f5;
  border-radius: 8px;
  margin: 20px 0;
}

.fila {
  display: flex;
  justify-content: space-between;
  padding: 8px 0;
  font-size: 14px;
}

.label {
  font-weight: 600;
  color: #666;
}

.valor {
  color: #333;
}

.tabla-desglose {
  background-color: #f9f9f9;
  border-radius: 4px;
padding: 12px;
}

.fila-desglose {
  display: flex;
  justify-content: space-between;
  padding: 8px 0;
  font-size: 14px;
}

.fila-desglose.separador {
  border-top: 1px solid #ddd;
  padding-top: 12px;
  margin-top: 8px;
  font-weight: 600;
}

.concepto {
  color: #666;
}

.monto {
  font-family: 'Courier New', monospace;
  color: #333;
font-weight: 500;
}

.info-mora {
  background-color: #fffaeb;
border-left: 4px solid #ffc107;
  padding: 16px;
  border-radius: 4px;
}

.etiqueta {
  margin: 0 0 12px 0;
  font-weight: 600;
  color: #856404;
}

.monto-mora {
  font-size: 28px;
  font-weight: bold;
  color: #d32f2f;
  margin-bottom: 16px;
}

.detalles-mora {
  background-color: rgba(255, 255, 255, 0.5);
  padding: 12px;
  border-radius: 4px;
  margin-bottom: 12px;
}

.explicacion {
  background-color: rgba(255, 255, 255, 0.7);
  padding: 12px;
  border-radius: 4px;
  font-size: 12px;
  line-height: 1.6;
  color: #666;
  font-family: 'Courier New', monospace;
}

.fila-total {
  display: flex;
  justify-content: space-between;
  align-items: center;
  font-size: 16px;
}

.concepto {
  font-weight: 600;
  color: #333;
}

.monto-total {
  font-size: 24px;
  font-weight: bold;
  color: #1976d2;
  font-family: 'Courier New', monospace;
}

.btn-cerrar-modal {
  width: 100%;
  padding: 12px;
  background-color: #f0f0f0;
  border: 1px solid #ddd;
  border-radius: 4px;
  cursor: pointer;
  font-size: 14px;
  font-weight: 600;
  margin-top: 12px;
}

.btn-cerrar-modal:hover {
  background-color: #e0e0e0;
}
```

### 5. Dashboard Principal

```jsx
// pages/DashboardAnalista.jsx
import React, { useState } from 'react';
import { usePrestamo } from '../hooks/usePrestamo';
import TarjetaMora from '../components/TarjetaMora';
import TablaCuotasConMora from '../components/TablaCuotasConMora';
import ModalDetallesMora from '../components/ModalDetallesMora';

const DashboardAnalista = ({ prestamoId }) => {
  const { prestamo, loading, error } = usePrestamo(prestamoId);
  const [cuotaSeleccionada, setCuotaSeleccionada] = useState(null);
  
  if (loading) return <div>Cargando...</div>;
  if (error) return <div>Error: {error}</div>;
  if (!prestamo) return <div>Préstamo no encontrado</div>;
  
  return (
    <div className="dashboard">
      <h1>Análisis de Préstamo #{prestamo.id}</h1>
      
   {/* Información General */}
      <div className="grid-info">
        <div className="card">
<h3>Monto</h3>
     <p className="valor">{prestamo.montoAprobadoFormateado}</p>
   </div>
        <div className="card">
       <h3>Plazo</h3>
<p className="valor">{prestamo.plazoFormateado}</p>
        </div>
        <div className="card">
          <h3>Tipo de Pago</h3>
          <p className="valor">{prestamo.tipoPagoDescripcion}</p>
   </div>
    <div className="card">
          <h3>Progreso</h3>
          <p className="valor">{prestamo.porcentajeAvanceFormateado}</p>
        </div>
      </div>
      
      {/* Tarjeta de Mora */}
      <TarjetaMora prestamo={prestamo} />
      
      {/* Tabla de Cuotas */}
      <TablaCuotasConMora 
        cuotas={prestamo.planPagos}
   />
      
      {/* Modal de Detalles */}
 {cuotaSeleccionada && (
<ModalDetallesMora 
          cuota={cuotaSeleccionada}
 onClose={() => setCuotaSeleccionada(null)}
   />
      )}
    </div>
  );
};

export default DashboardAnalista;
```

---

## ?? Validación de Datos

Antes de desplegar, verificar que:

- [ ] El API retorna `montoMoraAcumulada` para cada cuota
- [ ] `montoMora` en el préstamo es la suma de todas las moras
- [ ] `cuotasEnMora` conta correctamente cuotas vencidas
- [ ] `descripcionMora` es legible y preciso
- [ ] `periodosEnMora` y `tipoPeriodoMora` son coherentes
- [ ] Las cuotas pagadas tienen `montoMoraAcumulada: 0`
- [ ] Las cuotas no vencidas tienen `montoMoraAcumulada: 0`
- [ ] Solo cuotas vencidas tienen `montoMoraAcumulada > 0`

---

## ?? Resumen

Con esta implementación, el analista verá:

? **Mora individual** en cada cuota vencida  
? **Mora total** del préstamo en un card visible  
? **Descripción clara** de cómo se calcula  
? **Detalles detallados** al hacer clic en una cuota  
? **Información actualizada** dinámicamente  
