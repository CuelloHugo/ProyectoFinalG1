# ? REFERENCIA RÁPIDA - Pago Anticipado Completo

**Fecha:** 21 de Enero de 2025  
**Status:** ? LISTO PARA PRODUCCIÓN

---

## ?? EN 60 SEGUNDOS

### Backend Puertos ?
```
HTTP:  http://localhost:5280
HTTPS: https://localhost:7280 (USAR ESTE)
```

### Frontend Configuración
```typescript
export const API_URL = 'https://localhost:7280';
```

### Flujo Pago Anticipado
```
1. GET /api/pagos/{id}/calculo-anticipado
   ? Guardar: pagoProvisionalId
   
2. POST /api/pagos/pago-anticipado
   Body: { pagoProvisionalId, montoPagado, metodoPago }
   ? Resultado: Préstamo COMPLETADO
```

---

## ?? CAMPOS REQUERIDOS

### GET Request
```
URL: https://localhost:7280/api/pagos/1/calculo-anticipado
Headers:
  - Authorization: Bearer {TOKEN}
  - Content-Type: application/json

Response: { pagoProvisionalId, totalAPagar, ... }
```

### POST Request
```
URL: https://localhost:7280/api/pagos/pago-anticipado
Headers:
  - Authorization: Bearer {TOKEN_ANALISTA}
  - Content-Type: application/json

Body:
{
  "prestamoId": 1,        ? REQUERIDO
  "pagoProvisionalId": 42,            ? REQUERIDO (del GET)
  "montoPagado": 12800.00,      ? REQUERIDO
  "metodoPago": "Transferencia",      ? REQUERIDO
  "referencia": "TRF-123",            ? Opcional
  "comentarios": "..."        ? Opcional
}

Response: { estadoPrestamoNuevo: "COMPLETADO", ... }
```

---

## ?? CÓDIGO REACT (Copiar/Pegar)

```jsx
import React, { useState } from 'react';

const API_URL = 'https://localhost:7280';

export function PagoAnticipado() {
  const [pagoProvisionalId, setPagoProvisionalId] = useState(null);
  const [calculo, setCalculo] = useState(null);
  const [loading, setLoading] = useState(false);

  // Paso 1: Calcular
  const calcular = async (prestamoId, token) => {
    setLoading(true);
    const res = await fetch(
      `${API_URL}/api/pagos/${prestamoId}/calculo-anticipado`,
      { headers: { 'Authorization': `Bearer ${token}` } }
    );
  const data = await res.json();
    
    setCalculo(data.calculo);
    setPagoProvisionalId(data.calculo.pagoProvisionalId); // ? Guardar
    setLoading(false);
  };

  // Paso 2: Ejecutar (Analista)
  const ejecutar = async (prestamoId, analistaToken) => {
    if (!pagoProvisionalId) {
      alert('Primero calcula el pago');
   return;
  }

    setLoading(true);
const res = await fetch(`${API_URL}/api/pagos/pago-anticipado`, {
      method: 'POST',
      headers: {
        'Authorization': `Bearer ${analistaToken}`, // Token ANALISTA
        'Content-Type': 'application/json'
      },
    body: JSON.stringify({
        prestamoId,
        pagoProvisionalId,      // ? Del GET
        montoPagado: calculo.totalAPagar, // ? Requerido
     metodoPago: 'Transferencia'    // ? Requerido
      })
  });

    const data = await res.json();
    if (data.success) {
      console.log('? Pago ejecutado');
      console.log('Estado:', data.resultado.estadoPrestamoNuevo);
  }
    setLoading(false);
  };

  return (
    <div>
    <button onClick={() => calcular(1, 'cliente-token')} disabled={loading}>
        {loading ? 'Calculando...' : 'Calcular Pago'}
      </button>

      {calculo && (
        <div>
          <h3>Desglose</h3>
   <p>Capital: {calculo.capitalPendienteFormateado}</p>
          <p>Penalidad: {calculo.montoPenalidadFormateado}</p>
       <p><strong>Total: {calculo.totalAPagarFormateado}</strong></p>
 
          <button onClick={() => ejecutar(1, 'analista-token')} disabled={loading}>
         {loading ? 'Procesando...' : 'Confirmar (Analista)'}
          </button>
</div>
      )}
    </div>
  );
}
```

---

## ?? PUNTOS CLAVE

? **Puerto:** `7280` (NO 5001)  
? **Protocolo:** HTTPS (NO HTTP básico)  
? **pagoProvisionalId:** GUARDAR del GET  
? **montoPagado:** REQUERIDO en POST  
? **Analista:** Solo puede confirmar  

---

## ?? TESTS

### cURL - Calcular
```bash
curl https://localhost:7280/api/pagos/1/calculo-anticipado \
  -H "Authorization: Bearer {TOKEN}" \
  -H "Content-Type: application/json"
```

### cURL - Ejecutar
```bash
curl -X POST https://localhost:7280/api/pagos/pago-anticipado \
  -H "Authorization: Bearer {TOKEN_ANALISTA}" \
  -H "Content-Type: application/json" \
-d '{
    "prestamoId": 1,
    "pagoProvisionalId": 42,
 "montoPagado": 12800,
"metodoPago": "Transferencia"
  }'
```

---

## ?? DOCUMENTACIÓN COMPLETA

| Documento | Tiempo |
|-----------|--------|
| PUERTOS_BACKEND_VERIFICADOS.md | 2 min |
| CORRECCIONES_PUERTOS_Y_FLUJO_PAGO.md | 10 min |
| DOCUMENTACION_ENDPOINTS_PAGO_ANTICIPADO.md | 20 min |

---

**Todo listo. Implementa el flujo y ¡funciona!** ?

