# ?? RECIBO DE PAGO - GUÍA DE IMPLEMENTACIÓN

## ?? REGLA PRINCIPAL DE CÁLCULO

El Total Pagado debe calcularse únicamente como la suma de:

```
totalPagado = abonoCapital + abonoInteres + montoMora
```

### ?? VALIDACIÓN CRÍTICA

El valor mostrado como **MONTO PAGADO** en el encabezado **DEBE COINCIDIR EXACTAMENTE** con el Total Pagado del desglose.

---

## ?? ENDPOINTS DISPONIBLES

### 1. Obtener Recibo de una Cuota Pagada
```http
GET /api/prestamos/cuotas/{cuotaId}/recibo
Authorization: Bearer {token}
Roles: Cliente, Analista, SuperAdmin
```

### 2. Pagar Cuota y Obtener Recibo
```http
POST /api/prestamos/{prestamoId}/pagar-cuota-con-recibo
Authorization: Bearer {token}
Roles: Analista

Body:
{
  "montoAPagar": 1160.00,
  "metodoPago": "Efectivo",
  "referencia": "REC-001",
  "comentarios": "Pago en sucursal"
}
```

### 3. Historial de Recibos de un Préstamo
```http
GET /api/prestamos/{prestamoId}/recibos
Authorization: Bearer {token}
Roles: Cliente, Analista, SuperAdmin
```

---

## ?? ESTRUCTURA DEL RECIBO (ReciboPagoDto)

```typescript
interface ReciboPago {
  // Encabezado
  numeroRecibo: string;       // "REC-000001-001-20241120"
  fechaPago: string;          // ISO date
  fechaPagoFormateada: string;// "20/11/2024 14:30:00"
  estadoRecibo: string;   // "VÁLIDO" | "ANULADO"
  
  // Cliente
  clienteId: number;
  clienteNombre: string;
  clienteCedula: string;
  
  // Préstamo
  prestamoId: number;
  productoNombre: string;
  tipoPago: string;           // "Diario" | "Semanal" | "Quincenal" | "Mensual"
  montoOriginalPrestamo: number;
  tasaInteres: number;
  totalCuotas: number;
  
  // Cuota
  cuotaId: number;
  numeroCuota: number;
  fechaVencimiento: string;
  montoCuota: number;
  
  // ???????????????????????????????????????????
  // DESGLOSE DEL PAGO (SECCIÓN CRÍTICA)
  // ???????????????????????????????????????????
  abonoCapital: number;       // Monto aplicado al capital
  abonoInteres: number;// Monto aplicado al interés
  montoMora: number;        // Monto de mora pagado
  totalPagado: number;        // = abonoCapital + abonoInteres + montoMora
  
  // Información de Mora
  tieneMora: boolean;
  diasAtraso: number;
  periodosEnMora: number;
  tipoPeriodoMora: string;    // "días" | "semanas" | "quincenas" | "meses"
  tasaMora: number;           // 0.05 = 5%
  descripcionMora: string;    // "2 semanas de mora"
  
  // Saldo después del pago
  cuotasPagadas: number;
  cuotasRestantes: number;
  saldoPendiente: number;
  porcentajeAvance: number;
  prestamoFinalizado: boolean;
  estadoPrestamo: string;
  
  // Analista que procesó
  analistaId?: number;
  analistaNombre: string;
  metodoPago: string;
  referenciaPago?: string;
  comentarios?: string;
  
  // ???????????????????????????????????????????
  // VALIDACIÓN DE CONSISTENCIA
  // ???????????????????????????????????????????
  esConsistente: boolean;     // true si totalPagado = suma del desglose
  mensajeValidacion: string;  // "? Recibo válido - Totales coinciden"
  totalCalculado: number;     // Suma calculada del desglose
  
  // Formateados para UI
  abonoCapitalFormateado: string;
abonoInteresFormateado: string;
  montoMoraFormateado: string;
  totalPagadoFormateado: string;
  
  // Desglose estructurado
  desglose: {
    capital: number;
    capitalFormateado: string;
    interes: number;
    interesFormateado: string;
    mora: number;
    moraFormateada: string;
    etiquetaMora: string;     // "Mora / Recargo 5% Semanal:"
    totalPagado: number;
    totalPagadoFormateado: string;
    esConsistente: boolean;
  };
  
  // Info de mora estructurada (solo si hay mora)
  informacionMora?: {
    diasAtraso: number;
    periodosEnMora: number;
    tipoPeriodoMora: string;
    tasaAplicada: number;
 tasaAplicadaFormateada: string;
 montoMora: number;
    montoMoraFormateado: string;
    descripcion: string;
  };
}
```

---

## ?? EJEMPLO DE UI PARA RECIBO

```html
<!-- Componente React/Vue -->
<div class="recibo-container">
  <!-- ENCABEZADO -->
  <header class="recibo-header">
    <h2>?? RECIBO DE PAGO</h2>
    <div class="recibo-numero">{{ recibo.numeroRecibo }}</div>
    <div class="recibo-fecha">{{ recibo.fechaPagoFormateada }}</div>
    <span class="estado-badge" :class="recibo.estadoRecibo">
      {{ recibo.estadoRecibo }}
    </span>
  </header>

  <!-- INFORMACIÓN DEL CLIENTE -->
  <section class="cliente-info">
    <h3>Cliente</h3>
    <p><strong>Nombre:</strong> {{ recibo.clienteNombre }}</p>
    <p><strong>Cédula:</strong> {{ recibo.clienteCedula }}</p>
  </section>

  <!-- INFORMACIÓN DEL PRÉSTAMO -->
  <section class="prestamo-info">
    <h3>Préstamo #{{ recibo.prestamoId }}</h3>
    <p><strong>Producto:</strong> {{ recibo.productoNombre }}</p>
    <p><strong>Tipo:</strong> {{ recibo.tipoPago }}</p>
 <p><strong>Monto Original:</strong> {{ recibo.montoOriginalPrestamoFormateado }}</p>
  </section>

  <!-- DESGLOSE DEL PAGO (CRÍTICO) -->
  <section class="desglose-pago">
    <h3>?? DESGLOSE DEL PAGO</h3>
    <table class="desglose-table">
      <tr>
  <td>Abono a Capital:</td>
        <td class="monto">{{ recibo.abonoCapitalFormateado }}</td>
      </tr>
      <tr>
        <td>Abono a Interés:</td>
    <td class="monto">{{ recibo.abonoInteresFormateado }}</td>
      </tr>
      <tr v-if="recibo.tieneMora" class="mora-row">
        <td>{{ recibo.desglose.etiquetaMora }}</td>
    <td class="monto mora">{{ recibo.montoMoraFormateado }}</td>
  </tr>
      <tr class="total-row">
        <td><strong>TOTAL PAGADO:</strong></td>
        <td class="monto total">{{ recibo.totalPagadoFormateado }}</td>
      </tr>
    </table>
    
    <!-- VALIDACIÓN DE CONSISTENCIA -->
    <div class="validacion" :class="{ error: !recibo.esConsistente }">
      {{ recibo.mensajeValidacion }}
    </div>
  </section>

  <!-- INFORMACIÓN DE MORA (si aplica) -->
  <section v-if="recibo.informacionMora" class="mora-info">
    <h3>?? Información de Mora</h3>
    <p><strong>Días de atraso:</strong> {{ recibo.informacionMora.diasAtraso }}</p>
    <p><strong>Períodos en mora:</strong> {{ recibo.informacionMora.periodosEnMora }} {{ recibo.informacionMora.tipoPeriodoMora }}</p>
    <p><strong>Tasa aplicada:</strong> {{ recibo.informacionMora.tasaAplicadaFormateada }}</p>
    <p><strong>Monto mora:</strong> {{ recibo.informacionMora.montoMoraFormateado }}</p>
  </section>

  <!-- ESTADO DEL PRÉSTAMO -->
<section class="estado-prestamo">
  <h3>?? Estado del Préstamo</h3>
    <p><strong>Cuota:</strong> {{ recibo.progresoCuotas }}</p>
    <p><strong>Avance:</strong> {{ recibo.porcentajeAvanceFormateado }}</p>
    <p><strong>{{ recibo.cuotasRestantesTexto }}</strong></p>
    <p v-if="recibo.prestamoFinalizado" class="finalizado">
      ?? ¡PRÉSTAMO COMPLETADO!
    </p>
  </section>

  <!-- PIE DE RECIBO -->
  <footer class="recibo-footer">
    <p><strong>Procesado por:</strong> {{ recibo.analistaNombre }}</p>
    <p><strong>Método de pago:</strong> {{ recibo.metodoPago }}</p>
    <p v-if="recibo.referenciaPago"><strong>Referencia:</strong> {{ recibo.referenciaPago }}</p>
  </footer>
</div>
```

---

## ?? EJEMPLO DE CONSUMO EN REACT

```typescript
// Hook para obtener recibo
const useRecibo = (cuotaId: number) => {
  const [recibo, setRecibo] = useState<ReciboPago | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const fetchRecibo = async () => {
      try {
        const response = await fetch(`/api/prestamos/cuotas/${cuotaId}/recibo`, {
   headers: {
       'Authorization': `Bearer ${token}`
          }
        });
        
        const data = await response.json();
        
  if (data.success) {
          // Validar consistencia antes de mostrar
          if (!data.recibo.esConsistente) {
    console.error('?? Inconsistencia detectada:', data.validacion);
}
          setRecibo(data.recibo);
        } else {
          setError(data.message);
        }
  } catch (err) {
        setError('Error al cargar recibo');
 } finally {
     setLoading(false);
      }
    };

    fetchRecibo();
}, [cuotaId]);

  return { recibo, loading, error };
};

// Componente de Pago con Recibo
const PagarCuotaConRecibo = ({ prestamoId }) => {
  const [recibo, setRecibo] = useState(null);
  
  const procesarPago = async (datos) => {
    const response = await fetch(`/api/prestamos/${prestamoId}/pagar-cuota-con-recibo`, {
      method: 'POST',
      headers: {
      'Content-Type': 'application/json',
    'Authorization': `Bearer ${token}`
      },
      body: JSON.stringify(datos)
    });
    
  const result = await response.json();
    
    if (result.success) {
   // Verificar consistencia
      if (!result.recibo.esConsistente) {
        alert(`?? Advertencia: ${result.recibo.mensajeValidacion}`);
  }
      setRecibo(result.recibo);
    }
  };
  
  return (
    <div>
      {recibo && (
        <ReciboComponent 
          recibo={recibo} 
          onPrint={() => window.print()}
        />
      )}
    </div>
  );
};
```

---

## ? CHECKLIST DE VALIDACIÓN FRONTEND

1. [ ] El `totalPagado` mostrado coincide con la suma del desglose
2. [ ] Si `esConsistente = false`, mostrar advertencia visible
3. [ ] La mora solo se muestra si `tieneMora = true`
4. [ ] Los montos formateados incluyen símbolo RD$
5. [ ] La etiqueta de mora indica el tipo correcto (diario/semanal/etc)
6. [ ] El progreso muestra cuotas correctamente (ej: "3 de 10")
7. [ ] Si el préstamo finalizó, mostrar celebración

---

## ?? EJEMPLO DE RESPUESTA API

```json
{
  "success": true,
  "message": "? Cuota #3 pagada. Quedan 7 cuotas.",
  "recibo": {
    "numeroRecibo": "REC-000001-003-20241120",
    "fechaPago": "2024-11-20T14:30:00Z",
    "fechaPagoFormateada": "20/11/2024 14:30:00",
    "estadoRecibo": "VÁLIDO",
 
    "clienteId": 5,
    "clienteNombre": "Juan Pérez",
    "clienteCedula": "001-1234567-8",
    
    "prestamoId": 1,
    "productoNombre": "Préstamo Semanal",
    "tipoPago": "Semanal",
    "montoOriginalPrestamo": 3000.00,
    
    "numeroCuota": 3,
    "fechaVencimiento": "2024-11-10",
    "montoCuota": 560.00,
  
    "abonoCapital": 500.00,
    "abonoInteres": 60.00,
    "montoMora": 56.00,
    "totalPagado": 616.00,
  
    "tieneMora": true,
    "diasAtraso": 10,
    "periodosEnMora": 1,
    "tipoPeriodoMora": "semanas",
    "tasaMora": 0.05,
    "descripcionMora": "1 semanas de mora",
    
    "esConsistente": true,
    "mensajeValidacion": "? Recibo válido - Totales coinciden",
    "totalCalculado": 616.00,
    
    "desglose": {
  "capital": 500.00,
 "capitalFormateado": "RD$ 500.00",
      "interes": 60.00,
      "interesFormateado": "RD$ 60.00",
      "mora": 56.00,
      "moraFormateada": "RD$ 56.00",
      "etiquetaMora": "Mora / Recargo 5% Semanal:",
      "totalPagado": 616.00,
      "totalPagadoFormateado": "RD$ 616.00",
      "esConsistente": true
    },
    
    "informacionMora": {
      "diasAtraso": 10,
      "periodosEnMora": 1,
      "tipoPeriodoMora": "semanas",
      "tasaAplicada": 0.05,
      "tasaAplicadaFormateada": "5%",
      "montoMora": 56.00,
      "montoMoraFormateado": "RD$ 56.00",
      "descripcion": "1 semanas de mora"
    }
  },
  "validacion": {
    "esConsistente": true,
    "mensaje": "? Recibo válido - Totales coinciden",
    "totalCalculado": 616.00,
  "totalPagado": 616.00
  }
}
```

---

## ?? PROHIBICIONES

- ? **NO** duplicar el monto de la cuota como mora
- ? **NO** mostrar como Total Pagado un valor distinto a la suma real
- ? **NO** permitir que la mora sustituya el pago base de la cuota
- ? **NO** ignorar el campo `esConsistente`

---

## ?? CSS SUGERIDO

```css
.recibo-container {
  max-width: 400px;
  border: 2px solid #333;
  padding: 20px;
  font-family: 'Courier New', monospace;
}

.desglose-table {
  width: 100%;
  margin: 15px 0;
}

.desglose-table td {
  padding: 8px 0;
  border-bottom: 1px dashed #ccc;
}

.monto {
  text-align: right;
  font-weight: bold;
}

.monto.mora {
  color: #e74c3c;
}

.monto.total {
  font-size: 1.3em;
  color: #27ae60;
}

.total-row {
  border-top: 2px solid #333;
  border-bottom: 2px solid #333;
}

.validacion {
  padding: 10px;
  border-radius: 4px;
  text-align: center;
}

.validacion:not(.error) {
  background: #d4edda;
  color: #155724;
}

.validacion.error {
  background: #f8d7da;
  color: #721c24;
}

.mora-info {
  background: #fff3cd;
  padding: 15px;
  border-radius: 4px;
  margin: 15px 0;
}

.finalizado {
  font-size: 1.5em;
  text-align: center;
  color: #27ae60;
  animation: pulse 1s infinite;
}

@keyframes pulse {
  0%, 100% { transform: scale(1); }
  50% { transform: scale(1.05); }
}
```
