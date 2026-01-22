# ?? CONFIGURACIÓN CORRECTA DE PUERTOS - Referencia Rápida

**Fecha:** 21 de Enero de 2025  
**Status:** ? VERIFICADO Y ACTIVO

---

## ? PUERTOS CONFIRMADOS (Backend Ejecutándose)

```
?? HTTP:http://localhost:5280  ? ACTIVO
?? HTTPS: https://localhost:7280 ? ACTIVO
```

**Verificación en consola:**
```
Now listening on: http://localhost:5280
Now listening on: https://localhost:7280
```

---

## ?? CONFIGURACIÓN FRONTEND

### Opción 1: HTTPS (Recomendado)
```typescript
// src/config/api.config.ts o donde tengas la URL base
export const API_URL = 'https://localhost:7280';
```

### Opción 2: HTTP (Alternativo)
```typescript
// src/config/api.config.ts
export const API_URL = 'http://localhost:5280';
```

---

## ?? ENDPOINTS CORRECTOS

### GET - Calcular Pago Anticipado
```typescript
// ? CORRECTO
const url = 'https://localhost:7280/api/pagos/1/calculo-anticipado';

// ? INCORRECTO (No usar)
const url = 'http://localhost:5001/api/pagos/1/calculo-anticipado';
```

### POST - Ejecutar Pago Anticipado
```typescript
// ? CORRECTO
const url = 'https://localhost:7280/api/pagos/pago-anticipado';

// ? INCORRECTO (No usar)
const url = 'http://localhost:5001/api/pagos/pago-anticipado';
```

---

## ?? FLUJO COMPLETO CON PUERTOS CORRECTOS

### Paso 1: Obtener Token
```typescript
const API_URL = 'https://localhost:7280'; // ? Puerto correcto

const response = await fetch(`${API_URL}/api/auth/login`, {
  method: 'POST',
  headers: { 'Content-Type': 'application/json' },
  body: JSON.stringify({
    email: 'cliente@example.com',
    password: 'Password123!'
  })
});

const { token } = await response.json();
```

### Paso 2: Calcular Pago Anticipado
```typescript
const API_URL = 'https://localhost:7280'; // ? Puerto correcto

const response = await fetch(`${API_URL}/api/pagos/1/calculo-anticipado`, {
  method: 'GET',
  headers: { 'Authorization': `Bearer ${token}` }
});

const data = await response.json();
console.log('pagoProvisionalId:', data.calculo.pagoProvisionalId); // Guardar esto
sessionStorage.setItem('pagoProvisionalId', data.calculo.pagoProvisionalId);
```

### Paso 3: Ejecutar Pago (Analista)
```typescript
const API_URL = 'https://localhost:7280'; // ? Puerto correcto
const analistaToken = '...'; // Token de Analista

const pagoProvisionalId = sessionStorage.getItem('pagoProvisionalId');

const response = await fetch(`${API_URL}/api/pagos/pago-anticipado`, {
  method: 'POST',
  headers: {
    'Authorization': `Bearer ${analistaToken}`,
    'Content-Type': 'application/json'
  },
  body: JSON.stringify({
    prestamoId: 1,
    pagoProvisionalId: parseInt(pagoProvisionalId),  // ? REQUERIDO
  montoPagado: 12800.00,               // ? REQUERIDO
    metodoPago: 'Transferencia'     // ? REQUERIDO
  })
});

const resultado = await response.json();
console.log('? Pago ejecutado:', resultado.resultado.estadoPrestamoNuevo);
```

---

## ?? HTTPS vs HTTP

| Aspecto | HTTPS (7280) | HTTP (5280) |
|--------|-------------|-----------|
| **Seguridad** | ? Encriptado | ?? No encriptado |
| **Certificado** | Self-signed (Dev) | N/A |
| **Recomendación** | ? USAR ESTE | Alternativa |
| **Producción** | ? Obligatorio | ? NO usar |

---

## ?? ERRORES COMUNES

### Error: "Cannot GET /api/pagos/1/calculo-anticipado"
```
? Causa: URL incorrecta (5001 en lugar de 7280)
? Solución: Cambiar a https://localhost:7280
```

### Error: "ERR_SSL_SELF_SIGNED_CERT"
```
? Causa: Certificado autofirmado (normal en desarrollo)
? Solución: Ignorar en desarrollo o usar HTTP (5280)
```

### Error: "Network Error" sin más detalles
```
? Causa: Backend no ejecutándose en el puerto correcto
? Solución: Verificar que backend está escuchando en 7280/5280
```

---

## ?? TEST RÁPIDO

### Test 1: Verificar Backend Activo (cURL)
```bash
# HTTPS
curl -k https://localhost:7280/api/pagos/1/saldos \
  -H "Authorization: Bearer {TOKEN}"

# HTTP (si prefieres)
curl http://localhost:5280/api/pagos/1/saldos \
  -H "Authorization: Bearer {TOKEN}"

# ? NO USAR
curl http://localhost:5001/api/pagos/1/saldos
# Respuesta: Cannot GET /api/pagos/1/saldos
```

### Test 2: Verificar desde JavaScript/React
```typescript
const API_URL = 'https://localhost:7280';

fetch(`${API_URL}/api/pagos/1/saldos`, {
  headers: { 'Authorization': `Bearer ${token}` }
})
.then(r => r.json())
.then(data => console.log('? Backend activo:', data.saldos))
.catch(err => console.error('? Error:', err));
```

---

## ?? RESUMEN CONFIGURACIÓN

```
???????????????????????????????????????
?  PUERTOS BACKEND ACTIVOS         ?
???????????????????????????????????????
? HTTP:  http://localhost:5280   ?   ?
? HTTPS: https://localhost:7280  ?   ?
???????????????????????????????????????

USAR EN FRONTEND:
???????????????????????????????????????
? export const API_URL =  ?
?   'https://localhost:7280';  ?    ?
???????????????????????????????????????
```

---

## ?? PRÓXIMOS PASOS

1. **Actualizar configuración frontend**
   ```typescript
   export const API_URL = 'https://localhost:7280'; // NO 5001
   ```

2. **Verificar conexión**
   ```typescript
   fetch(`${API_URL}/api/auth/health`)
 ```

3. **Implementar flujo de pago**
   - Ver: CORRECCIONES_PUERTOS_Y_FLUJO_PAGO.md

---

## ?? REFERENCIAS

- **Backend ejecutándose en:** 5280 (HTTP) y 7280 (HTTPS)
- **Configuración:** `ProyectoFinalG1\Properties\launchSettings.json`
- **Flujo pago:** CORRECCIONES_PUERTOS_Y_FLUJO_PAGO.md
- **Ejemplos:** EJEMPLOS_CURL_PAGO_ANTICIPADO.md

---

**Confirmado y verificado: Backend escuchando correctamente en ambos puertos.**

? Listo para integración con frontend.
