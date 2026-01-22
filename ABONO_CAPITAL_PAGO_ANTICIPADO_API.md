# API de Abono a Capital y Pago Anticipado

## Descripcion General

Esta API extiende el sistema de pagos para soportar:
- **Abono a Capital**: Pagos adicionales que reducen el capital pendiente
- **Pago Anticipado**: Cancelacion completa del prestamo con penalidad

## Flujo de Operaciones

```
Cliente (solicita) --> Analista (ejecuta) --> Backend (calcula) --> Cliente (visualiza)
```

### Orden de Aplicacion del Pago (OBLIGATORIO)
1. Mora acumulada
2. Intereses vencidos  
3. Capital vencido de cuotas
4. Abono adicional a capital

---

## Endpoints

### Consultas (Analista/SuperAdmin)

#### GET /api/pagos/{prestamoId}/saldos
Obtiene saldos detallados del prestamo.

**Respuesta:**
```json
{
  "success": true,
  "saldos": {
    "prestamoId": 1,
    "estadoPrestamo": "Activo",
    "productoNombre": "Prestamo Mensual",
    "tipoPago": "Mensual",
    "montoAprobado": 50000.00,
  "montoAprobadoFormateado": "RD$ 50,000.00",
    "tasaInteres": 15.00,
    "clienteId": 5,
    "clienteNombre": "Juan Perez",
    "capitalTotal": 50000.00,
    "interesTotal": 7500.00,
    "saldoCapitalPendiente": 35000.00,
    "saldoInteresPendiente": 5250.00,
    "saldoMoraPendiente": 500.00,
 "saldoTotalPendiente": 40750.00,
    "totalPagado": 16750.00,
    "porcentajePagado": 30.0,
    "porcentajePenalidad": 5,
    "porcentajePenalidadFormateado": "5%",
    "montoPenalidadEstimado": 1750.00,
    "totalPagoAnticipado": 42500.00,
    "cuotas": [
      {
        "cuotaId": 1,
      "numeroCuota": 1,
 "estado": "Pagada",
        "saldoCapital": 0,
        "saldoInteres": 0,
        "saldoMora": 0
      },
  {
        "cuotaId": 2,
        "numeroCuota": 2,
        "estado": "Pendiente",
        "saldoCapital": 5000.00,
        "saldoInteres": 750.00,
    "saldoMora": 100.00,
        "estaVencida": true,
     "diasMora": 5
      }
    ]
  }
}
```

#### GET /api/pagos/{prestamoId}/calculo-anticipado
Calcula el monto para pago anticipado sin ejecutar.

**Respuesta:**
```json
{
  "success": true,
  "puedeRealizarPago": true,
  "calculo": {
    "prestamoId": 1,
    "estadoPrestamo": "Activo",
  "capitalPendiente": 35000.00,
  "interesPendiente": 5250.00,
    "moraPendiente": 500.00,
    "subtotal": 40750.00,
    "porcentajePenalidad": 5,
    "porcentajePenalidadFormateado": "5%",
    "montoPenalidad": 1750.00,
    "totalAPagar": 42500.00,
 "totalAPagarFormateado": "RD$ 42,500.00",
    "cuotasPendientes": 10,
    "ahorroIntereses": 1000.00,
    "mensaje": "Pago anticipado disponible. Penalidad: 5% sobre capital pendiente."
  }
}
```

#### GET /api/pagos/{prestamoId}/opciones
Obtiene todas las opciones de pago disponibles.

**Respuesta:**
```json
{
  "success": true,
  "prestamoId": 1,
  "estadoPrestamo": "Activo",
  "opciones": {
    "pagoCuota": {
      "disponible": true,
      "descripcion": "Pago de cuota regular",
      "proximaCuota": { ... },
"montoSugerido": 5850.00
    },
    "abonoCapital": {
  "disponible": true,
 "descripcion": "Abono adicional al capital pendiente",
      "saldoCapitalPendiente": 35000.00,
      "nota": "El abono se aplica primero a mora, luego a intereses, y finalmente a capital"
  },
    "pagoAnticipado": {
      "disponible": true,
   "descripcion": "Cancelacion total del prestamo con penalidad",
      "capitalPendiente": 35000.00,
  "interesPendiente": 5250.00,
 "moraPendiente": 500.00,
      "penalidad": 1750.00,
      "porcentajePenalidad": "5%",
      "totalAPagar": 42500.00,
      "totalAPagarFormateado": "RD$ 42,500.00"
    }
  }
}
```

---

### Operaciones (Solo Analistas)

#### POST /api/pagos/abono-capital
Registra un abono a capital.

**Request:**
```json
{
  "prestamoId": 1,
  "montoAbono": 5000.00,
  "metodoPago": "Efectivo",
  "referencia": "REC-001",
  "comentarios": "Abono parcial del cliente"
}
```

**Respuesta:**
```json
{
  "success": true,
  "message": "Abono registrado correctamente. Capital reducido: RD$ 4,500.00",
  "resultado": {
    "prestamoId": 1,
    "tipoPago": "ABONO_CAPITAL",
    "montoAbono": 5000.00,
"abonoAMora": 100.00,
    "abonoAInteres": 400.00,
    "abonoACapital": 4500.00,
    "penalidad": 0,
    "saldoCapitalAnterior": 35000.00,
    "saldoCapitalActual": 30500.00,
    "capitalReducido": 4500.00,
"saldoTotalPendiente": 35750.00,
    "cuotasAfectadas": 1,
    "cuotasPendientes": 9,
    "fechaPago": "2024-01-15T10:30:00Z",
    "analistaId": 3,
"analistaNombre": "Maria Gonzalez"
  }
}
```

#### POST /api/pagos/pago-anticipado
Ejecuta un pago anticipado completo.

**Request (solo calcular):**
```json
{
  "prestamoId": 1,
  "metodoPago": "Transferencia",
  "referencia": "TRF-12345",
  "confirmarPago": false
}
```

**Request (ejecutar pago):**
```json
{
  "prestamoId": 1,
  "metodoPago": "Transferencia",
  "referencia": "TRF-12345",
  "confirmarPago": true,
  "comentarios": "Pago anticipado solicitado por el cliente"
}
```

**Respuesta (pago ejecutado):**
```json
{
  "success": true,
  "message": "Pago anticipado ejecutado correctamente.",
  "resultado": {
    "prestamoId": 1,
 "tipoPago": "PAGO_ANTICIPADO",
    "capitalPagado": 35000.00,
    "interesPagado": 5250.00,
 "moraPagada": 500.00,
    "penalidadPagada": 1750.00,
    "totalPagado": 42500.00,
    "totalPagadoFormateado": "RD$ 42,500.00",
    "estadoPrestamoAnterior": "Activo",
    "estadoPrestamoNuevo": "PagadoAnticipado",
    "cuotasCanceladas": 10,
    "fechaPago": "2024-01-15T10:30:00Z",
    "analistaId": 3,
    "analistaNombre": "Maria Gonzalez",
    "mensaje": "Prestamo cancelado. Se aplicaron 10 cuotas y penalidad del 5%."
  }
}
```

---

## Validaciones

### Abono a Capital
- El prestamo debe estar en estado "Activo"
- El monto debe ser mayor a 0
- El monto no puede exceder el saldo total pendiente
- No se permite en prestamos cancelados/saldados

### Pago Anticipado
- El prestamo debe estar en estado "Activo"
- Debe haber cuotas pendientes
- La penalidad se calcula sobre el capital pendiente
- Todas las cuotas se marcan como pagadas

---

## Penalidad por Pago Anticipado

| Tipo Prestamo | Penalidad |
|---------------|-----------|
| Diario        | 3%|
| Semanal       | 4%        |
| Quincenal     | 5%        |
| Mensual       | 6%        |

La penalidad se configura por producto y se calcula:
```
penalidad = capitalPendiente * (porcentajePenalidad / 100)
```

---

## Integracion React

```jsx
// Obtener opciones de pago
const { data: opciones } = await api.get(`/api/pagos/${prestamoId}/opciones`);

// Registrar abono
const abonoResponse = await api.post('/api/pagos/abono-capital', {
  prestamoId: 1,
  montoAbono: 5000,
  metodoPago: 'Efectivo'
});

// Calcular pago anticipado (sin ejecutar)
const calculoResponse = await api.post('/api/pagos/pago-anticipado', {
  prestamoId: 1,
  confirmarPago: false
});

// Ejecutar pago anticipado
const pagoResponse = await api.post('/api/pagos/pago-anticipado', {
  prestamoId: 1,
  metodoPago: 'Transferencia',
  referencia: 'TRF-12345',
  confirmarPago: true
});
```

---

## Trazabilidad

Cada operacion registra:
- Prestamo ID
- Cliente ID y nombre
- Analista ID y nombre
- Tipo de pago (CUOTA, ABONO_CAPITAL, PAGO_ANTICIPADO)
- Desglose: Monto recibido, mora, intereses, capital, penalidad
- Fecha y hora
- Estado anterior y nuevo del prestamo

---

## Notificaciones

El sistema envia notificaciones automaticas al cliente:

**Abono a Capital:**
> "Se ha registrado un abono de RD$ 5,000.00 a tu prestamo #1. Nuevo saldo: RD$ 35,750.00"

**Pago Anticipado:**
> "Tu prestamo #1 ha sido cancelado anticipadamente. Total pagado: RD$ 42,500.00 (incluye penalidad de RD$ 1,750.00)"
