# ?? Guía Frontend - Desglose de Cuotas por Tipo de Préstamo

## Descripción

El backend calcula automáticamente las moras según el tipo de préstamo. El frontend **SOLO consume** los valores calculados, **NO debe realizar cálculos de mora**.

---

## ?? Reglas de Cálculo de Mora (Solo Informativo)

| Tipo Préstamo | Período de Mora | Fórmula | Ejemplo (Cuota RD$400, 5%, 16 días atraso) |
|---------------|-----------------|---------|---------------------------------------------|
| **Diario**    | 1 día           | `cuota × 0.05 × días`                       | 16 días = 16 moras = RD$320                |
| **Semanal**   | 7 días          | `cuota × 0.05 × ?días/7?`                  | 16 días = 2 semanas = RD$40                |
| **Quincenal** | 15 días         | `cuota × 0.05 × ?días/15?`                 | 16 días = 1 quincena = RD$20               |
| **Mensual**   | 30 días         | `cuota × 0.05 × ?días/30?`                 | 16 días = 0 meses = RD$0                   |

> ?? **IMPORTANTE**: El frontend NO debe calcular estos valores. Solo mostrar lo que envía el backend.

---

## ?? Endpoints que Devuelven el Desglose

### 1. Obtener Préstamos del Cliente
```http
GET /api/prestamos/mis-prestamos
Authorization: Bearer {token}
```

### 2. Obtener Detalle de un Préstamo
```http
GET /api/prestamos/{prestamoId}/detalle
Authorization: Bearer {token}
```

### 3. Obtener Cuotas de un Préstamo
```http
GET /api/prestamos/{prestamoId}/cuotas
Authorization: Bearer {token}
```

### 4. Obtener Detalle de Mora
```http
GET /api/prestamos/{prestamoId}/detalle-mora
Authorization: Bearer {token}
```

---

## ?? Estructura de Respuesta por Cuota

Cada cuota incluye todos los valores calculados por el backend:

```json
{
  "id": 1,
  "numeroCuota": 1,
  "estado": "Atrasada",
  "fechaVencimiento": "2026-01-10T00:00:00Z",
  "fechaVencimientoFormateada": "10 ene 2026",
  "montoPrincipal": 100.00,
  "montoInteres": 10.00,
  "montoTotal": 110.00,
  "montoMoraAcumulada": 5.50,
  "montoPagado": 0.00,
  
  "tipoPago": "Diario",
  "tasaMora": 0.05,
  "saldoPendiente": 900.00,
  "periodosEnMora": 1,
  "tipoPeriodoMora": "días",
  "descripcionMora": "1 día de mora",
  
  "capitalFormateado": "RD$ 100.00",
  "interesFormateado": "RD$ 10.00",
  "etiquetaMora": "Mora / Recargo 5% Diario:",
  "moraFormateada": "RD$ 5.50",
  "saldoFormateado": "RD$ 900.00",
  "montoTotalFormateado": "RD$ 110.00",
  "totalAPagar": 115.50,
  "totalAPagarFormateado": "RD$ 115.50",
  
  "desglose": {
    "capital": 100.00,
    "capitalFormateado": "RD$ 100.00",
    "interes": 10.00,
    "interesFormateado": "RD$ 10.00",
    "etiquetaMora": "Mora / Recargo 5% Diario:",
    "mora": 5.50,
    "moraFormateada": "RD$ 5.50",
    "saldo": 900.00,
    "saldoFormateado": "RD$ 900.00",
    "tipoPago": "Diario",
    "tasaMora": 0.05,
    "periodosEnMora": 1,
    "tipoPeriodoMora": "días",
    "descripcionMora": "1 día de mora"
  }
}
```

---

## ?? Respuesta de Detalle de Mora

```json
{
  "success": true,
  "data": {
    "prestamoId": 15,
    "tipoPago": "QUINCENAL",
    "cuotaVencida": 400,
    "periodosEnMora": 2,
    "tasaMora": 0.05,
    "montoMora": 40,
    "totalAdeudado": 440,
    
    "explicacionCalculo": "Préstamo QUINCENAL: Vence cada 15 días. La mora se genera por cada quincena completa (15 días) de atraso.",
    
    "resumen": {
      "totalCuotasPendientes": 6,
      "cuotasEnMora": 2,
      "montoCuotasPendientes": 2400.00,
      "totalMoraAcumulada": 40.00,
      "totalAdeudado": 2440.00
    },
    
    "proximaCuota": {
      "cuotaId": 25,
      "numeroCuota": 3,
      "montoCuota": 400.00,
      "periodosEnMora": 2,
      "tipoPeriodoMora": "quincenas",
      "descripcionMora": "2 quincenas de mora",
      "montoMoraTotal": 40.00,
      "totalAPagar": 440.00
    }
  }
}
```

---

## ??? Etiquetas de Mora por Tipo de Préstamo

| Tipo Préstamo | Etiqueta de Mora |
|---------------|------------------|
| **Diario** | `Mora / Recargo 5% Diario:` |
| **Semanal** | `Mora / Recargo 5% Semanal:` |
| **Quincenal** | `Mora / Recargo 5% Quincenal:` |
| **Mensual** | `Mora / Recargo 5% Mensual:` |

---

## ?? Componente React - Desglose de Cuota

```jsx
const DesgloseCuota = ({ cuota }) => {
  return (
    <div className="desglose-cuota">
      <div className="desglose-item">
        <span className="label">Capital:</span>
        <span className="value">{cuota.capitalFormateado}</span>
      </div>
      
      <div className="desglose-item">
        <span className="label">Interés:</span>
<span className="value">{cuota.interesFormateado}</span>
      </div>
      
      <div className="desglose-item">
     <span className="label">{cuota.etiquetaMora}</span>
        <span className="value">{cuota.moraFormateada}</span>
 </div>
      
      <div className="desglose-item saldo">
        <span className="label">Saldo:</span>
  <span className="value">{cuota.saldoFormateado}</span>
  </div>
    </div>
  );
};
```

---

## ?? Componente React - Tabla de Cuotas

```jsx
const TablaCuotas = ({ cuotas }) => {
  return (
    <table className="tabla-cuotas">
  <thead>
        <tr>
          <th>#</th>
   <th>Vencimiento</th>
          <th>Monto</th>
      <th>Desglose</th>
          <th>Estado</th>
      <th>Acción</th>
        </tr>
      </thead>
      <tbody>
    {cuotas.map((cuota) => (
   <tr key={cuota.id}>
    <td>
     <div className="numero-cuota">
   <strong>{cuota.numeroCuota}</strong>
         <small>de {cuotas.length}</small>
          </div>
   </td>
 
  <td>{cuota.fechaVencimientoFormateada}</td>
            
<td>
       <strong>{cuota.montoTotalFormateado}</strong>
            </td>
            
            <td>
    <DesgloseCuota cuota={cuota} />
            </td>
            
  <td>
              <EstadoCuota estado={cuota.estado} />
        </td>
     
          <td>
   {(cuota.estado === "Pagada" || cuota.estado === "Pagada con Mora") && (
        <button className="btn-recibo">?? Recibo</button>
     )}
            </td>
          </tr>
        ))}
      </tbody>
    </table>
  );
};

const EstadoCuota = ({ estado }) => {
  const config = {
    "Pagada": { icon: "?", class: "pagada", text: "PAGADA" },
    "Pagada con Mora": { icon: "?", class: "pagada-mora", text: "PAGADA" },
    "Pendiente": { icon: "?", class: "pendiente", text: "Pendiente" },
    "Atrasada": { icon: "??", class: "atrasada", text: "Atrasada" },
  };
  
  const { icon, class: className, text } = config[estado] || config["Pendiente"];
  
  return (
    <span className={`estado ${className}`}>
      {icon} {text}
    </span>
  );
};
```

---

## ?? CSS Sugerido

```css
.desglose-cuota {
  font-size: 0.875rem;
}

.desglose-cuota .desglose-item {
  display: flex;
  justify-content: space-between;
  padding: 2px 0;
}

.desglose-cuota .label {
  color: #666;
}

.desglose-cuota .value {
  font-weight: 500;
  text-align: right;
}

.desglose-cuota .saldo .value {
  color: #10b981;
  font-weight: 600;
}

.tabla-cuotas {
  width: 100%;
  border-collapse: collapse;
}

.tabla-cuotas th,
.tabla-cuotas td {
  padding: 12px;
  border-bottom: 1px solid #e5e7eb;
  text-align: left;
}

.tabla-cuotas th {
  background-color: #f9fafb;
  font-weight: 600;
  color: #374151;
}

.estado {
  display: inline-flex;
  align-items: center;
  gap: 4px;
  padding: 4px 8px;
  border-radius: 4px;
  font-size: 0.75rem;
  font-weight: 500;
}

.estado.pagada {
  background-color: #d1fae5;
  color: #065f46;
}

.estado.pendiente {
  background-color: #fef3c7;
  color: #92400e;
}

.estado.atrasada {
  background-color: #fee2e2;
  color: #991b1b;
}
```

---

## ?? Ejemplos por Tipo de Préstamo

### Préstamo Diario (16 días de atraso)
```
Capital:               RD$ 100.00
Interés: RD$ 10.00
Mora / Recargo 5% Diario:    RD$ 80.00  (16 días × 5%)
Saldo:       RD$ 900.00
Total a Pagar:        RD$ 190.00
```

### Préstamo Semanal (16 días de atraso)
```
Capital: RD$ 500.00
Interés: RD$ 60.00
Mora / Recargo 5% Semanal:      RD$ 56.00  (2 semanas × 5%)
Saldo:   RD$ 2,500.00
Total a Pagar:       RD$ 616.00
```

### Préstamo Quincenal (16 días de atraso)
```
Capital:      RD$ 500.00
Interés:           RD$ 75.00
Mora / Recargo 5% Quincenal:    RD$ 28.75  (1 quincena × 5%)
Saldo:         RD$ 4,000.00
Total a Pagar:    RD$ 603.75
```

### Préstamo Mensual (16 días de atraso)
```
Capital:           RD$ 1,666.67
Interés:      RD$ 200.00
Mora / Recargo 5% Mensual:      RD$ 0.00   (0 meses completos)
Saldo:   RD$ 8,333.33
Total a Pagar:  RD$ 1,866.67
```

---

## ?? Hook para Obtener Préstamos con Desglose

```javascript
const usePrestamosConDesglose = () => {
  const [prestamos, setPrestamos] = useState([]);
  const [loading, setLoading] = useState(true);
  
  useEffect(() => {
    const fetchPrestamos = async () => {
      try {
  const response = await fetch('/api/prestamos/mis-prestamos', {
          headers: {
            'Authorization': `Bearer ${token}`
          }
        });
const data = await response.json();
  setPrestamos(data);
      } catch (error) {
        console.error('Error:', error);
      } finally {
        setLoading(false);
      }
    };
    
    fetchPrestamos();
  }, []);
  
  return { prestamos, loading };
};
```

---

## ?? Reglas Importantes

1. **El frontend NO calcula mora** - solo muestra valores del backend
2. **La etiqueta de mora cambia** según el tipo de préstamo
3. **El saldo se calcula automáticamente** basado en las cuotas pagadas
4. **La mora se recalcula en tiempo real** al consultar el préstamo
5. **Usar siempre los campos formateados** para mostrar montos
6. **El objeto `desglose`** contiene toda la información necesaria para la UI
7. **La mora máxima** no puede superar el 100% del monto de la cuota
8. **Las moras se acumulan** hasta que el pago sea realizado

---

## ?? Resumen de Campos Importantes

| Campo | Descripción |
|-------|-------------|
| `tipoPago` | Diario, Semanal, Quincenal, Mensual |
| `tasaMora` | Tasa de mora (0.05 = 5%) |
| `periodosEnMora` | Cantidad de períodos vencidos |
| `tipoPeriodoMora` | días, semanas, quincenas, meses |
| `descripcionMora` | Texto legible: "2 semanas de mora" |
| `etiquetaMora` | Etiqueta para UI: "Mora / Recargo 5% Semanal:" |
| `moraFormateada` | Monto formateado: "RD$ 50.00" |
| `totalAPagar` | Cuota + Mora |
| `totalAPagarFormateado` | Total formateado: "RD$ 550.00" |
