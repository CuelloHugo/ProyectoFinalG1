# ?? Documentación de Endpoints - Flujo de Pago Anticipado

**Versión:** 1.0  
**Fecha:** 21 de Enero de 2025  
**Base URL:** `http://localhost:5001/api/pagos`  
**.NET Version:** 9.0  
**C# Version:** 13.0

---

## ?? Tabla de Contenidos

1. [Resumen General](#resumen-general)
2. [Flujo Completo](#flujo-completo)
3. [Endpoints Disponibles](#endpoints-disponibles)
4. [Códigos de Error](#códigos-de-error)
5. [Ejemplos de Uso](#ejemplos-de-uso)
6. [Integración Frontend](#integración-frontend)

---

## ?? Resumen General

El sistema de **Pago Anticipado** permite a clientes y analistas:
- Calcular el monto total a pagar (capital + intereses + mora + penalidad)
- Almacenar temporalmente el cálculo en BD (Pago provisional)
- Confirmar y ejecutar el pago definitivo
- Cerrar automáticamente el préstamo y marcar cuotas como pagadas
- Notificar al cliente

**Flujo:** Cliente solicita ? Backend calcula y guarda provisional ? Analista confirma ? Pago ejecutado

---

## ?? Flujo Completo

```
????????????????????????????????????????????????????????????????
? 1. CLIENTE/ANALISTA SOLICITA CÁLCULO    ?
?    GET /api/pagos/{prestamoId}/calculo-anticipado  ?
?    ? Autenticado (Bearer Token)         ?
????????????????????????????????????????????????????????????????
              ?
????????????????????????????????????????????????????????????????
? 2. BACKEND CALCULA Y ALMACENA PROVISIONAL        ?
?    • Calcula: Capital + Intereses + Mora + Penalidad        ?
?    • Crea Pago (Estado = "PROVISIONAL") en BD    ?
?    • Retorna PagoProvisionalId + desglose            ?
????????????????????????????????????????????????????????????????
          ?
????????????????????????????????????????????????????????????????
? 3. FRONTEND MUESTRA MODAL      ?
?    • Desglose: Capital | Intereses | Mora | Penalidad  ?
?    • Total a pagar        ?
?    • Botón "Confirmar Pago" ?
????????????????????????????????????????????????????????????????
          ?
????????????????????????????????????????????????????????????????
? 4. ANALISTA CONFIRMA Y EJECUTA        ?
?    POST /api/pagos/pago-anticipado    ?
?    Envía: { PagoProvisionalId, MontoPagado, MetodoPago }   ?
????????????????????????????????????????????????????????????????
            ?
????????????????????????????????????????????????????????????????
? 5. BACKEND EJECUTA EN TRANSACCIÓN        ?
?    • Convierte provisional ? COMPLETADO          ?
?    • Marca todas cuotas ? PAGADA         ?
?    • Limpia mora acumulada      ?
?    • Cierra préstamo (Estado = COMPLETADO)         ?
?    • Notifica cliente         ?
?    • Retorna resumen ejecutado        ?
????????????????????????????????????????????????????????????????
        ?
????????????????????????????????????????????????????????????????
? 6. FRONTEND ACTUALIZA UI         ?
?    • Cierra modal            ?
?  • Recarga saldos/estado del préstamo        ?
? • Muestra confirmación al cliente            ?
????????????????????????????????????????????????????????????????
```

---

## ?? Endpoints Disponibles

### 1?? Calcular Pago Anticipado (GET)

**Endpoint:**
```
GET /api/pagos/{prestamoId}/calculo-anticipado
```

**Descripción:**
Calcula el monto total a pagar (sin ejecutar) y almacena un registro provisional en BD.

**Headers:**
```
Authorization: Bearer {token_jwt}
Content-Type: application/json
```

**Parámetros:**
| Parámetro | Tipo | Requerido | Descripción |
|-----------|------|-----------|-------------|
| `prestamoId` | int | ? | ID del préstamo |

**Response (200 OK):**
```json
{
  "success": true,
  "saldos": {
    "prestamoId": 1,
    "estadoPrestamo": "Activo",
    "productoNombre": "Préstamo Mensual RD$ 20,000",
    "tipoPago": "Mensual",
    "montoAprobado": 20000.00,
    "tasaInteres": 18.0,
    "clienteId": 1,
  "clienteNombre": "Juan Pérez",
    "clienteEmail": "juan@example.com",
    "capitalTotal": 20000.00,
    "interesTotal": 3600.00,
    "saldoCapitalPendiente": 10000.00,
    "saldoInteresPendiente": 1800.00,
    "saldoMoraPendiente": 500.00,
    "totalPagado": 10000.00,
    "totalCuotas": 6,
    "cuotasPagadas": 3,
    "cuotasPendientes": 3,
 "cuotasVencidas": 1,
    "porcentajePenalidad": 5,
    "cuotas": [
      {
        "cuotaId": 1,
     "numeroCuota": 1,
        "montoCapitalOriginal": 3333.33,
        "montoInteresOriginal": 600.00,
     "montoTotalOriginal": 3933.33,
        "saldoCapital": 3333.33,
      "saldoInteres": 600.00,
        "saldoMora": 100.00,
   "montoPagado": 0.00,
   "estado": "Pendiente",
        "estaVencida": true,
        "diasMora": 15,
        "fechaVencimiento": "2025-02-01T00:00:00",
      "fechaPago": null
      }
 ]
  }
}
```

**Response (404 Not Found):**
```json
{
  "success": false,
  "message": "Préstamo no encontrado."
}
```

---

### 2?? Calcular Desglose de Pago Anticipado (GET - Específico)

**Endpoint:**
```
GET /api/pagos/{prestamoId}/calculo-anticipado
```

**Descripción:**
Retorna solo el cálculo del pago anticipado con desglose de montos.

**Response (200 OK):**
```json
{
  "success": true,
  "puedeRealizarPago": true,
  "calculo": {
    "prestamoId": 1,
    "estadoPrestamo": "Activo",
    "productoNombre": "Préstamo Mensual RD$ 20,000",
    "clienteNombre": "Juan Pérez",
    "capitalPendiente": 10000.00,
    "interesPendiente": 1800.00,
    "moraPendiente": 500.00,
    "porcentajePenalidad": 5,
    "montoPenalidad": 500.00,
    "cuotasPagadas": 3,
    "cuotasPendientes": 3,
    "totalCuotas": 6,
    "ahorroIntereses": 0.00,
    "puedeRealizarPago": true,
    "mensaje": "Cálculo generado y guardado (provisional)",
    "fechaCalculo": "2025-01-21T15:30:00Z",
    "pagoProvisionalId": 42,
    "pagoProvisionalMonto": 12800.00,
    "subtotal": 12300.00,
    "totalAPagar": 12800.00,
    "capitalPendienteFormateado": "RD$ 10,000.00",
    "interesPendienteFormateado": "RD$ 1,800.00",
    "moraPendienteFormateado": "RD$ 500.00",
    "subtotalFormateado": "RD$ 12,300.00",
    "porcentajePenalidadFormateado": "5%",
  "montoPenalidadFormateado": "RD$ 500.00",
    "totalAPagarFormateado": "RD$ 12,800.00",
    "ahorroInteresesFormateado": "RD$ 0.00",
    "fechaCalculoFormateada": "21/01/2025 15:30"
  }
}
```

**Validaciones:**
- ? Cliente puede ver solo sus préstamos
- ? Analista/SuperAdmin pueden ver cualquier préstamo
- ? Préstamo debe estar en estado "Activo"
- ? Debe haber saldo pendiente

---

### 3?? Ejecutar Pago Anticipado (POST)

**Endpoint:**
```
POST /api/pagos/pago-anticipado
```

**Descripción:**
Ejecuta el pago anticipado y cierra el préstamo. **Solo Analistas/SuperAdmin pueden confirmar.**

**Headers:**
```
Authorization: Bearer {token_jwt}
Content-Type: application/json
```

**Request Body:**
```json
{
  "prestamoId": 1,
  "metodoPago": "Transferencia",
  "referencia": "TRF-123456",
  "comentarios": "Pago anticipado solicitado por cliente",
  "montoPagado": 12800.00,
  "pagoProvisionalId": 42
}
```

| Campo | Tipo | Requerido | Descripción |
|-------|------|-----------|-------------|
| `prestamoId` | int | ? | ID del préstamo |
| `metodoPago` | string | ? | Método de pago (Efectivo, Transferencia, Cheque) |
| `referencia` | string | ?? | Referencia del pago (opcional pero recomendado) |
| `comentarios` | string | ? | Comentarios adicionales |
| `montoPagado` | decimal | ? | Monto recibido del cliente |
| `pagoProvisionalId` | int | ?? | ID del pago provisional (si existe) |

**Response (200 OK):**
```json
{
  "success": true,
  "message": "Pago anticipado registrado y préstamo completado.",
  "resultado": {
    "prestamoId": 1,
    "tipoPago": "PAGO_ANTICIPADO",
    "capitalPagado": 10000.00,
    "interesPagado": 1800.00,
    "moraPagada": 500.00,
    "penalidadPagada": 500.00,
    "estadoPrestamoAnterior": "Activo",
    "estadoPrestamoNuevo": "COMPLETADO",
    "cuotasCanceladas": 3,
    "fechaCierre": "2025-01-21T15:30:00Z",
    "montoPagado": 12800.00,
  "totalPagado": 12800.00,
    "analistaId": 5,
    "analistaNombre": "Carlos López",
    "mensaje": "Pago anticipado registrado y préstamo completado.",
  "capitalPagadoFormateado": "RD$ 10,000.00",
    "interesPagadoFormateado": "RD$ 1,800.00",
    "moraPagadaFormateado": "RD$ 500.00",
    "penalidadPagadaFormateado": "RD$ 500.00",
    "totalPagadoFormateado": "RD$ 12,800.00",
    "fechaPagoFormateada": "21/01/2025 15:30",
    "prestamoActualizado": {
      "prestamoId": 1,
      "estado": "COMPLETADO",
    "fechaCierre": "2025-01-21T15:30:00Z",
      "saldoPendiente": 0.00,
    "cuotasPendientes": 0,
      "totalCuotas": 6
    }
  }
}
```

**Response (400 Bad Request):**
```json
{
  "success": false,
  "message": "El monto recibido (RD$ 12,000.00) no cubre el total a pagar RD$ 12,800.00 (capital + penalidad)."
}
```

**Response (404 Not Found):**
```json
{
  "success": false,
  "message": "Préstamo no encontrado."
}
```

**Response (409 Conflict):**
```json
{
  "success": false,
  "message": "El pago provisional ya fue procesado o no es válido."
}
```

---

### 4?? Obtener Saldos del Préstamo (GET)

**Endpoint:**
```
GET /api/pagos/{prestamoId}/saldos
```

**Descripción:**
Obtiene información detallada de saldos pendientes del préstamo.

**Response (200 OK):**
```json
{
  "success": true,
  "saldos": {
    "prestamoId": 1,
    "estadoPrestamo": "Activo",
    "productoNombre": "Préstamo Mensual RD$ 20,000",
    "tipoPago": "Mensual",
    "montoAprobado": 20000.00,
    "tasaInteres": 18.0,
    "clienteId": 1,
    "clienteNombre": "Juan Pérez",
    "clienteEmail": "juan@example.com",
    "capitalTotal": 20000.00,
    "interesTotal": 3600.00,
    "saldoCapitalPendiente": 10000.00,
    "saldoInteresPendiente": 1800.00,
    "saldoMoraPendiente": 500.00,
    "totalPagado": 10000.00,
    "totalCuotas": 6,
    "cuotasPagadas": 3,
    "cuotasPendientes": 3,
    "cuotasVencidas": 1,
"porcentajePenalidad": 5,
  "cuotas": [...]
  }
}
```

---

### 5?? Obtener Opciones de Pago (GET)

**Endpoint:**
```
GET /api/pagos/{prestamoId}/opciones
```

**Descripción:**
Devuelve las opciones de pago disponibles para un préstamo (pago de cuota, abono a capital, pago anticipado).

**Response (200 OK):**
```json
{
  "success": true,
  "prestamoId": 1,
  "estadoPrestamo": "Activo",
  "opciones": {
    "pagoCuota": {
      "disponible": true,
      "descripcion": "Pago de cuota regular",
      "proximaCuota": {
    "cuotaId": 4,
        "numeroCuota": 4,
 "saldoCapital": 3333.33,
        "saldoInteres": 600.00,
      "saldoMora": 0.00,
        "saldoTotal": 3933.33
      },
      "montoSugerido": 3933.33
    },
    "abonoCapital": {
      "disponible": true,
  "descripcion": "Abono adicional al capital pendiente",
      "saldoCapitalPendiente": 10000.00,
      "nota": "El abono se aplica primero a mora, luego a intereses, y finalmente a capital"
    },
    "pagoAnticipado": {
      "disponible": true,
      "descripcion": "Cancelación total del préstamo con penalidad",
      "capitalPendiente": 10000.00,
      "interesPendiente": 1800.00,
      "moraPendiente": 500.00,
      "penalidad": 500.00,
      "porcentajePenalidad": "5%",
"totalAPagar": 12800.00,
      "totalAPagarFormateado": "RD$ 12,800.00"
    }
  }
}
```

---

## ?? Códigos de Error

| Código | Significado | Causa | Solución |
|--------|-------------|-------|----------|
| **200** | OK | Operación exitosa | N/A |
| **400** | Bad Request | Validación fallida (monto insuficiente, falta datos) | Verificar datos enviados |
| **401** | Unauthorized | Token JWT inválido o expirado | Reautenticarse |
| **403** | Forbidden | Usuario sin permisos (ej: Cliente intenta confirmar pago) | Usar cuenta con rol Analista |
| **404** | Not Found | Préstamo no existe | Verificar ID del préstamo |
| **409** | Conflict | Estado inválido (pago provisional ya procesado) | Recalcular el pago |
| **500** | Server Error | Error interno del servidor | Contactar al administrador |

---

## ?? Ejemplos de Uso

### Ejemplo 1: Cliente Solicita Cálculo

**JavaScript/React:**
```javascript
// 1. Solicitar cálculo
const token = localStorage.getItem('token');
const response = await fetch(`/api/pagos/1/calculo-anticipado`, {
  method: 'GET',
  headers: {
    'Authorization': `Bearer ${token}`,
    'Content-Type': 'application/json'
  }
});

const data = await response.json();
const { pagoProvisionalId, calculo } = data;

console.log(`Total a pagar: RD$ ${calculo.totalAPagar}`);
console.log(`Capital: RD$ ${calculo.capitalPendiente}`);
console.log(`Penalidad (5%): RD$ ${calculo.montoPenalidad}`);

// Guardar pagoProvisionalId para la confirmación
sessionStorage.setItem('pagoProvisionalId', pagoProvisionalId);
```

### Ejemplo 2: Analista Confirma el Pago

```javascript
// 2. Confirmar pago
const pagoProvisionalId = sessionStorage.getItem('pagoProvisionalId');
const response = await fetch('/api/pagos/pago-anticipado', {
  method: 'POST',
  headers: {
    'Authorization': `Bearer ${token}`,
    'Content-Type': 'application/json'
  },
  body: JSON.stringify({
 prestamoId: 1,
    pagoProvisionalId: parseInt(pagoProvisionalId),
    montoPagado: 12800.00,
    metodoPago: 'Transferencia',
    referencia: 'TRF-20250121-001',
    comentarios: 'Pago anticipado ejecutado'
  })
});

const resultado = await response.json();

if (resultado.success) {
  console.log('? Pago ejecutado correctamente');
  console.log(`Préstamo cerrado: ${resultado.resultado.prestamoActualizado.estado}`);
  console.log(`Total pagado: RD$ ${resultado.resultado.totalPagado}`);
  
  // Recargar saldos
  await cargarSaldosPrestamo(1);
} else {
  console.error('? Error:', resultado.message);
}
```

---

## ?? Integración Frontend

### Modal de Confirmación React

```jsx
import React, { useState } from 'react';

function PagoAnticipadoModal({ prestamoId, onClose, onSuccess }) {
  const [calculo, setCalculo] = useState(null);
  const [loading, setLoading] = useState(false);
  const [pagoProvisionalId, setPagoProvisionalId] = useState(null);

  // Paso 1: Calcular
  const handleCalcular = async () => {
    setLoading(true);
    try {
      const token = localStorage.getItem('token');
 const res = await fetch(`/api/pagos/${prestamoId}/calculo-anticipado`, {
     headers: { 'Authorization': `Bearer ${token}` }
      });
      const data = await res.json();
      setCalculo(data.calculo);
      setPagoProvisionalId(data.calculo.pagoProvisionalId);
    } catch (err) {
      console.error('Error:', err);
    } finally {
      setLoading(false);
    }
  };

  // Paso 2: Confirmar
  const handleConfirmar = async () => {
    setLoading(true);
    try {
      const token = localStorage.getItem('token');
const res = await fetch('/api/pagos/pago-anticipado', {
        method: 'POST',
  headers: {
          'Authorization': `Bearer ${token}`,
          'Content-Type': 'application/json'
        },
        body: JSON.stringify({
   prestamoId,
          pagoProvisionalId,
          montoPagado: calculo.totalAPagar,
          metodoPago: 'Transferencia',
   referencia: `PAGO-${Date.now()}`
        })
  });

      const data = await res.json();

      if (data.success) {
        onSuccess(data.resultado);
  onClose();
   } else {
        alert(`Error: ${data.message}`);
 }
    } catch (err) {
      console.error('Error:', err);
      alert('Error al procesar pago');
  } finally {
      setLoading(false);
    }
  };

  if (!calculo) {
 return (
      <div className="modal">
        <h2>Pago Anticipado</h2>
        <button onClick={handleCalcular} disabled={loading}>
        {loading ? 'Calculando...' : 'Calcular Monto'}
     </button>
    </div>
    );
  }

  return (
    <div className="modal">
      <h2>Desglose de Pago Anticipado</h2>
      
      <div className="desglose">
        <p>Capital Pendiente: <strong>{calculo.capitalPendienteFormateado}</strong></p>
        <p>Intereses: <strong>{calculo.interesPendienteFormateado}</strong></p>
   <p>Mora: <strong>{calculo.moraPendienteFormateado}</strong></p>
        <hr />
        <p>Subtotal: <strong>{calculo.subtotalFormateado}</strong></p>
        <p>Penalidad ({calculo.porcentajePenalidadFormateado}): <strong>{calculo.montoPenalidadFormateado}</strong></p>
     <hr />
        <h3>TOTAL A PAGAR: <strong className="primary">{calculo.totalAPagarFormateado}</strong></h3>
      </div>

      <button onClick={handleConfirmar} disabled={loading} className="btn-primary">
        {loading ? 'Procesando...' : 'Confirmar Pago'}
      </button>
      <button onClick={onClose} disabled={loading}>Cancelar</button>
    </div>
  );
}

export default PagoAnticipadoModal;
```

---

## ?? Resumen de Autorizaciones

| Endpoint | GET | POST | Rol Requerido | Validaciones |
|----------|-----|------|---------------|--------------|
| `/calculo-anticipado` | ? | - | Analista, SuperAdmin, Cliente (su préstamo) | Préstamo activo |
| `/pago-anticipado` | - | ? | Analista, SuperAdmin | Monto ? Total, Pago provisional válido |
| `/saldos` | ? | - | Analista, SuperAdmin, Cliente (su préstamo) | Préstamo existe |
| `/opciones` | ? | - | Todos (autenticado) | Préstamo existe |

---

## ?? Seguridad

? **Validaciones Implementadas:**
- JWT token requerido en todos los endpoints
- Validación de propiedad del préstamo para clientes
- Verificación de rol (Analista para confirmación)
- Transacción atómica (rollback en error)
- Validación de monto mínimo
- Estado del pago provisional verificado

? **Protecciones:**
- Un cliente NO puede confirmar su propio pago
- Un pago provisional NO puede procesarse dos veces
- Saldo debe ser 0 después de cierre
- Auditoría registrada en cada operación

---

## ?? Notas Importantes

1. **PagoProvisionalId:** Se crea automáticamente al calcular y se usa para confirmar
2. **Estado PROVISIONAL:** Se cambia a COMPLETADO cuando se ejecuta el pago
3. **Cuotas:** Todas quedan marcadas como "Pagada" tras cierre
4. **Notificación:** Se envía automáticamente al cliente
5. **Transacción:** Todo ocurre en una transacción DB, rollback en error

---

**Última actualización:** 21 de Enero de 2025  
**Responsable:** Backend Team
