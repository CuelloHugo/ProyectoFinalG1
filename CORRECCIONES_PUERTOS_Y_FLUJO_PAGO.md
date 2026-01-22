# ?? CORRECCIONES DE CONFIGURACIÓN - Puertos y Flujo de Pago

**Fecha:** 21 de Enero de 2025  
**Status:** ? ACTUALIZADO

---

## ?? Problemas Identificados

### 1. Puertos Incorrectos
```
? Frontend intenta: http://localhost:5001 (INCORRECTO)
? Backend real: https://localhost:7280 o http://localhost:5280
```

### 2. Flujo Incompleto de Pago Provisional
```
? Cliente no guarda pagoProvisionalId del cálculo
? POST no envía pagoProvisionalId
? POST no requiere montoPagado
```

### 3. Validaciones Faltantes
```
? Endpoint POST acepta cliente (debería ser solo Analista)
? Campos montoPagado y pagoProvisionalId no son requeridos
```

---

## ? SOLUCIONES IMPLEMENTADAS

### 1. Backend - launchSettings.json (YA CORRECTO)
```json
{
  "profiles": {
    "https": {
      "environmentVariables": {
 "ASPNETCORE_URLs": "https://localhost:7280;http://localhost:5280"
      },
      "applicationUrl": "https://localhost:7280;http://localhost:5280"
    }
  }
}
```

**Puertos Disponibles:**
- HTTPS: `https://localhost:7280` ? (Usar este)
- HTTP: `http://localhost:5280` ? (Alternativo)

---

### 2. Frontend - Configurar URL Correcta

**Archivo:** `src/config/api.config.ts` (o donde tengas la URL base)

```typescript
// ? INCORRECTO
export const API_URL = 'http://localhost:5001';

// ? CORRECTO
export const API_URL = 'https://localhost:7280';
// O alternativa HTTP:
// export const API_URL = 'http://localhost:5280';
```

---

## ?? FLUJO CORRECTO DE PAGO ANTICIPADO

### Paso 1: Frontend Calcula Pago (GET)

```typescript
// 1?? CALCULAR (sin guardar pagoProvisionalId aún)
const response = await fetch('https://localhost:7280/api/pagos/1/calculo-anticipado', {
  method: 'GET',
  headers: {
    'Authorization': `Bearer ${token}`,
 'Content-Type': 'application/json'
  }
});

const data = await response.json();

// Respuesta esperada:
// {
//   "success": true,
//   "calculo": {
//     "pagoProvisionalId": 42,
//     "totalAPagar": 12800.00,
//     "capitalPendiente": 10000.00,
//     "montoPenalidad": 500.00
//   }
// }

// 2?? GUARDAR pagoProvisionalId (IMPORTANTE!)
const pagoProvisionalId = data.calculo.pagoProvisionalId;
sessionStorage.setItem('pagoProvisionalId', pagoProvisionalId);
sessionStorage.setItem('prestamoId', '1');
```

### Paso 2: Frontend Muestra Modal

```typescript
// 3?? MOSTRAR DESGLOSE EN MODAL
<Modal visible={true}>
  <h2>Pago Anticipado</h2>
  
  <div className="desglose">
    <p>Capital: {data.calculo.capitalPendienteFormateado}</p>
    <p>Intereses: {data.calculo.interesPendienteFormateado}</p>
    <p>Mora: {data.calculo.moraPendienteFormateado}</p>
    <hr />
    <p>Penalidad (5%): {data.calculo.montoPenalidadFormateado}</p>
    <h3>TOTAL: {data.calculo.totalAPagarFormateado}</h3>
  </div>
  
  <Button onClick={handleConfirmarPago}>Confirmar Pago</Button>
</Modal>
```

### Paso 3: Analista Confirma (POST)

```typescript
// 4?? EJECUTAR PAGO (POST) - SOLO ANALISTA
const handleConfirmarPago = async () => {
  // Obtener datos guardados
  const pagoProvisionalId = sessionStorage.getItem('pagoProvisionalId');
  const prestamoId = sessionStorage.getItem('prestamoId');
  
  // Validar datos
  if (!pagoProvisionalId) {
    alert('Error: pagoProvisionalId no encontrado. Recalcula el pago.');
    return;
  }
  
  // Body correcto (REQUERIDO):
  const body = {
    prestamoId: parseInt(prestamoId),
 pagoProvisionalId: parseInt(pagoProvisionalId),  // ? REQUERIDO
    montoPagado: 12800.00,       // ? REQUERIDO
    metodoPago: 'Transferencia',   // ? REQUERIDO
    referencia: `TRF-${Date.now()}`,   // Opcional
    comentarios: 'Pago anticipado ejecutado'// Opcional
  };
  
  // POST
  const response = await fetch('https://localhost:7280/api/pagos/pago-anticipado', {
    method: 'POST',
 headers: {
      'Authorization': `Bearer ${analistaToken}`,  // Token de ANALISTA
      'Content-Type': 'application/json'
    },
    body: JSON.stringify(body)
  });
  
  const resultado = await response.json();
  
  if (resultado.success) {
    console.log('? Pago ejecutado');
    console.log('Estado prefstamo:', resultado.resultado.estadoPrestamoNuevo);
    console.log('Total pagado:', resultado.resultado.totalPagado);
  } else {
    console.error('? Error:', resultado.message);
  }
};
```

---

## ?? Autorizaciones (ACTUALIZADO)

```
GET /calculo-anticipado  ? Analista, SuperAdmin, Cliente (su préstamo)
POST /pago-anticipado    ? ? SOLO Analista, SuperAdmin (NO Cliente)
```

---

## ?? Validaciones en POST (ACTUALIZADO)

```csharp
// Validaciones que hace el backend ahora:

? pagoProvisionalId es requerido
? pagoProvisionalId debe ser > 0
? pagoProvisionalId debe existir en BD
? montoPagado es requerido
? montoPagado debe ser > 0
? montoPagado debe ser >= totalAPagar
? Solo Analista/SuperAdmin pueden confirmar
? Pago provisional debe ser PROVISIONAL
? Pago provisional debe corresponder a mismo préstamo
```

---

## ?? Ejemplo Completo React

```jsx
import React, { useState } from 'react';

const API_URL = 'https://localhost:7280';

function PagoAnticipadoFlow({ prestamoId, token, analistaToken }) {
  const [calculo, setCalculo] = useState(null);
  const [pagoProvisionalId, setPagoProvisionalId] = useState(null);
  const [loading, setLoading] = useState(false);

  // Paso 1: Calcular
  const handleCalcular = async () => {
    setLoading(true);
    try {
      const res = await fetch(
        `${API_URL}/api/pagos/${prestamoId}/calculo-anticipado`,
   {
          headers: { 'Authorization': `Bearer ${token}` }
        }
      );
      const data = await res.json();
      
      if (data.success) {
        setCalculo(data.calculo);
      setPagoProvisionalId(data.calculo.pagoProvisionalId);
        console.log('? Pago provisional creado:', data.calculo.pagoProvisionalId);
      } else {
        alert('Error: ' + data.message);
      }
 } catch (err) {
      console.error('Error al calcular:', err);
    } finally {
      setLoading(false);
    }
  };

  // Paso 2: Confirmar (Solo Analista)
  const handleConfirmar = async () => {
    if (!pagoProvisionalId) {
      alert('Primero calcula el pago');
 return;
    }

    setLoading(true);
    try {
      const res = await fetch(`${API_URL}/api/pagos/pago-anticipado`, {
        method: 'POST',
 headers: {
          'Authorization': `Bearer ${analistaToken}`,  // Token de ANALISTA
          'Content-Type': 'application/json'
        },
        body: JSON.stringify({
   prestamoId: parseInt(prestamoId),
          pagoProvisionalId: pagoProvisionalId,      // REQUERIDO
          montoPagado: calculo.totalAPagar,       // REQUERIDO
          metodoPago: 'Transferencia',
          referencia: `TRF-${Date.now()}`
        })
      });

    const data = await res.json();
      
      if (data.success) {
    console.log('? Pago ejecutado correctamente');
console.log('Estado:', data.resultado.estadoPrestamoNuevo);
        console.log('Total:', data.resultado.totalPagado);
      } else {
        alert('? Error: ' + data.message);
   }
 } catch (err) {
      console.error('Error al ejecutar:', err);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div>
   <button onClick={handleCalcular} disabled={loading}>
        {loading ? 'Calculando...' : 'Calcular Pago Anticipado'}
    </button>

      {calculo && (
        <div>
          <h3>Desglose</h3>
  <p>Capital: {calculo.capitalPendienteFormateado}</p>
          <p>Penalidad: {calculo.montoPenalidadFormateado}</p>
        <p><strong>Total: {calculo.totalAPagarFormateado}</strong></p>
       <p>Pago Provisional ID: {pagoProvisionalId}</p>

          <button onClick={handleConfirmar} disabled={loading}>
         {loading ? 'Procesando...' : 'Confirmar Pago (Analista)'}
          </button>
        </div>
      )}
    </div>
  );
}

export default PagoAnticipadoFlow;
```

---

## ? Checklist de Correcciones

- [x] Backend puertos correctos (7280, 5280)
- [x] POST requiere pagoProvisionalId
- [x] POST requiere montoPagado
- [x] POST restricción a Analista/SuperAdmin
- [x] GET devuelve pagoProvisionalId
- [x] DTOs validados correctamente
- [x] Logging mejorado
- [x] Flujo completo documentado

---

## ?? Test Rápido

### 1. Calcular (GET)
```bash
curl -X GET https://localhost:7280/api/pagos/1/calculo-anticipado \
  -H "Authorization: Bearer {TOKEN_CLIENTE}"
```

**Respuesta esperada:**
```json
{
  "success": true,
  "calculo": {
    "pagoProvisionalId": 42,
    "totalAPagar": 12800.00
  }
}
```

### 2. Ejecutar (POST)
```bash
curl -X POST https://localhost:7280/api/pagos/pago-anticipado \
  -H "Authorization: Bearer {TOKEN_ANALISTA}" \
  -H "Content-Type: application/json" \
  -d '{
    "prestamoId": 1,
    "pagoProvisionalId": 42,
    "montoPagado": 12800.00,
    "metodoPago": "Transferencia"
  }'
```

**Respuesta esperada:**
```json
{
  "success": true,
  "resultado": {
    "estadoPrestamoNuevo": "COMPLETADO",
    "totalPagado": 12800.00
  }
}
```

---

## ?? URLs Correctas

| Componente | Puerto | URL |
|-----------|--------|-----|
| Backend HTTPS | 7280 | `https://localhost:7280` ? |
| Backend HTTP | 5280 | `http://localhost:5280` ? |
| Frontend | 3000 | `http://localhost:3000` ? |

---

## ?? Cambios en Backend

### PagosAvanzadosController.cs
- ? Cambiar autorización de POST a `[Authorize(Roles = "Analista,SuperAdmin,Administrador")]`
- ? Validar pagoProvisionalId
- ? Validar montoPagado
- ? Mejor logging

### PagosAvanzadosDto.cs
- ? Hacer pagoProvisionalId requerido
- ? Hacer montoPagado requerido
- ? Agregar Range validator

---

**Todas las correcciones están implementadas. El sistema está listo.**

