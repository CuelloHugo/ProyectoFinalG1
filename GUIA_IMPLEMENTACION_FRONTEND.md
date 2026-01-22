# ?? INSTRUCCIONES PARA FRONTEND - Implementación Lista

**Fecha:** 21 de Enero de 2025  
**Audiencia:** Developers Frontend  
**Duración:** 15 minutos de implementación

---

## ?? PASO 1: Configurar URL Base (2 minutos)

### Localizar archivo de configuración
```
Buscar en tu proyecto:
- src/config/api.config.ts
- src/config/constants.ts
- src/services/api.ts
- O donde guardes la URL base
```

### Actualizar con puerto correcto
```typescript
// ? INCORRECTO (No usar)
export const API_URL = 'http://localhost:5001';

// ? CORRECTO (Usar esto)
export const API_URL = 'https://localhost:7280';

// ? ALTERNATIVA (Si prefieres HTTP)
export const API_URL = 'http://localhost:5280';
```

### Verificar en todo el proyecto
```bash
# Buscar por 5001 y reemplazar
grep -r "5001" src/
grep -r "localhost:5001" src/
# Deberían estar vacías
```

---

## ?? PASO 2: Implementar Flujo Pago Anticipado (10 minutos)

### Archivo: `src/services/pagosService.ts` (o similar)

```typescript
// ? NUEVO: Servicio de Pagos Anticipados

const API_URL = 'https://localhost:7280'; // ? Puerto correcto

export const pagosService = {
  // PASO 1: Calcular pago anticipado
  calcularPagoAnticipado: async (prestamoId: number, token: string) => {
  const response = await fetch(
      `${API_URL}/api/pagos/${prestamoId}/calculo-anticipado`,
      {
        method: 'GET',
        headers: {
        'Authorization': `Bearer ${token}`,
          'Content-Type': 'application/json'
        }
      }
    );

    if (!response.ok) {
      throw new Error(`Error: ${response.statusText}`);
    }

    const data = await response.json();
  
    // ? GUARDAR pagoProvisionalId
    if (data.calculo?.pagoProvisionalId) {
  sessionStorage.setItem(
        'pagoProvisionalId',
        data.calculo.pagoProvisionalId.toString()
      );
      sessionStorage.setItem('prestamoId', prestamoId.toString());
  }

    return data.calculo;
  },

  // PASO 2: Ejecutar pago anticipado (SOLO ANALISTA)
  ejecutarPagoAnticipado: async (
    prestamoId: number,
    pagoProvisionalId: number,
    montoPagado: number,
    metodoPago: string,
    analistaToken: string,
    referencia?: string,
    comentarios?: string
  ) => {
    const response = await fetch(`${API_URL}/api/pagos/pago-anticipado`, {
      method: 'POST',
      headers: {
  'Authorization': `Bearer ${analistaToken}`, // ? Token ANALISTA
  'Content-Type': 'application/json'
      },
      body: JSON.stringify({
        prestamoId,
      pagoProvisionalId,      // ? REQUERIDO (del GET)
        montoPagado,            // ? REQUERIDO
        metodoPago, // ? REQUERIDO
        referencia: referencia || '',
        comentarios: comentarios || ''
      })
    });

    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.message);
    }

    return await response.json();
  }
};
```

---

## ?? PASO 3: Componente React (8 minutos)

### Archivo: `src/components/PagoAnticipadoModal.tsx`

```tsx
import React, { useState } from 'react';
import { pagosService } from '../services/pagosService';

interface Props {
  prestamoId: number;
  clienteToken: string;
  analistaToken: string;
  onClose: () => void;
  onSuccess: (resultado: any) => void;
}

export function PagoAnticipadoModal({
  prestamoId,
  clienteToken,
  analistaToken,
  onClose,
  onSuccess
}: Props) {
  const [paso, setPaso] = useState<'calcular' | 'confirmar' | 'ejecutado'>(
    'calcular'
  );
  const [calculo, setCalculo] = useState<any>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  // PASO 1: Calcular
  const handleCalcular = async () => {
    setLoading(true);
  setError(null);

 try {
      const resultado = await pagosService.calcularPagoAnticipado(
        prestamoId,
 clienteToken
      );

      setCalculo(resultado);
      setPaso('confirmar');
    } catch (err: any) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  // PASO 2: Ejecutar (Analista)
  const handleConfirmar = async () => {
    const pagoProvisionalId = parseInt(
      sessionStorage.getItem('pagoProvisionalId') || '0'
    );

    if (!pagoProvisionalId) {
      setError('Error: pagoProvisionalId no encontrado');
      return;
    }

    setLoading(true);
    setError(null);

    try {
      const resultado = await pagosService.ejecutarPagoAnticipado(
        prestamoId,
        pagoProvisionalId,
        calculo.totalAPagar,
        'Transferencia',
     analistaToken,
`PAG-${Date.now()}`,
     'Pago anticipado desde modal'
      );

      if (resultado.success) {
        setPaso('ejecutado');
        onSuccess(resultado.resultado);
        
        // Limpiar sesión
  sessionStorage.removeItem('pagoProvisionalId');
        sessionStorage.removeItem('prestamoId');
      } else {
        setError(resultado.message);
      }
    } catch (err: any) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="modal">
      <div className="modal-content">
      {paso === 'calcular' && (
          <>
            <h2>Pago Anticipado</h2>
   <p>Haz clic en "Calcular" para ver el desglose del pago</p>

       <button
     onClick={handleCalcular}
      disabled={loading}
           className="btn-primary"
            >
              {loading ? 'Calculando...' : '?? Calcular Pago'}
     </button>
          </>
        )}

        {paso === 'confirmar' && calculo && (
          <>
  <h2>Desglose de Pago Anticipado</h2>

            <div className="desglose">
              <p>
           <strong>Capital Pendiente:</strong>
            {calculo.capitalPendienteFormateado}
      </p>
              <p>
        <strong>Intereses:</strong>
         {calculo.interesPendienteFormateado}
   </p>
      <p>
                <strong>Mora:</strong>
           {calculo.moraPendienteFormateado}
 </p>
              <hr />
              <p>
                <strong>Subtotal:</strong>
      {calculo.subtotalFormateado}
     </p>
        <p>
     <strong>Penalidad ({calculo.porcentajePenalidadFormateado}):</strong>
         {calculo.montoPenalidadFormateado}
         </p>
          <hr />
    <h3>
    <strong>TOTAL A PAGAR:</strong>
      {calculo.totalAPagarFormateado}
  </h3>
       </div>

     {error && <div className="error">{error}</div>}

 <p className="text-small">
?? Pago Provisional ID: {sessionStorage.getItem('pagoProvisionalId')}
          </p>

   <button
    onClick={handleConfirmar}
     disabled={loading}
      className="btn-success"
          >
  {loading ? 'Procesando...' : '? Confirmar Pago (Analista)'}
  </button>

            <button
   onClick={onClose}
         disabled={loading}
           className="btn-cancel"
    >
     ? Cancelar
     </button>
   </>
        )}

        {paso === 'ejecutado' && (
       <>
            <h2>? Pago Ejecutado Correctamente</h2>

            <div className="success-message">
   <p>El préstamo ha sido cerrado exitosamente</p>
              <p>
          <strong>Total pagado:</strong> RD$ {calculo.totalAPagarFormateado}
        </p>
   <p>
<strong>Estado:</strong> COMPLETADO
       </p>
            </div>

            <button onClick={onClose} className="btn-primary">
        Cerrar
          </button>
          </>
    )}
      </div>
    </div>
  );
}
```

---

## ?? PASO 4: Usar Componente (2 minutos)

### En tu página de préstamos:

```tsx
import { PagoAnticipadoModal } from './components/PagoAnticipadoModal';
import { useState } from 'react';

export function DetallePrestamo() {
  const [showModal, setShowModal] = useState(false);
  const clienteToken = localStorage.getItem('token') || '';
  const analistaToken = localStorage.getItem('analistaToken') || '';

  return (
<div>
    <h1>Detalle del Préstamo</h1>

 {/* Botón para abrir modal */}
      <button
        onClick={() => setShowModal(true)}
        className="btn-pago-anticipado"
      >
        ?? Pago Anticipado
      </button>

      {/* Modal */}
      {showModal && (
        <PagoAnticipadoModal
  prestamoId={1}
   clienteToken={clienteToken}
   analistaToken={analistaToken}
     onClose={() => setShowModal(false)}
        onSuccess={(resultado) => {
            console.log('? Pago ejecutado:', resultado);
            // Aquí recargar saldos o lo que necesites
          setShowModal(false);
          }}
     />
      )}
    </div>
  );
}
```

---

## ? CHECKLIST DE IMPLEMENTACIÓN

- [ ] Actualicé URL base a `https://localhost:7280`
- [ ] Créé `pagosService.ts` con ambas funciones
- [ ] Créé componente `PagoAnticipadoModal.tsx`
- [ ] Integré el botón en la página de préstamos
- [ ] Probé el flujo completo
- [ ] Verifiqué que `pagoProvisionalId` se guarda
- [ ] Verifiqué que POST incluye ambos IDs
- [ ] Probé con token de Analista

---

## ?? TESTING

### Test 1: Verificar conexión
```typescript
// En la consola
fetch('https://localhost:7280/api/pagos/1/saldos', {
headers: { 'Authorization': `Bearer ${token}` }
})
.then(r => r.json())
.then(d => console.log('? Conectado:', d))
.catch(e => console.error('? Error:', e));
```

### Test 2: Verificar guardado de pagoProvisionalId
```typescript
// Después de calcular
console.log('pagoProvisionalId:', 
  sessionStorage.getItem('pagoProvisionalId'));
// Debe mostrar un número, ej: 42
```

### Test 3: Verificar POST
```bash
curl -X POST https://localhost:7280/api/pagos/pago-anticipado \
  -H "Authorization: Bearer {ANALISTA_TOKEN}" \
  -H "Content-Type: application/json" \
-d '{
    "prestamoId": 1,
  "pagoProvisionalId": 42,
    "montoPagado": 12800,
    "metodoPago": "Transferencia"
  }'
```

---

## ?? TROUBLESHOOTING

| Error | Causa | Solución |
|-------|-------|----------|
| **Cannot reach server** | Puerto incorrecto | Cambiar a `7280` |
| **pagoProvisionalId undefined** | No se guardó del GET | Verificar que GET devuelve |
| **montoPagado is required** | No se envía en POST | Incluir en JSON body |
| **Unauthorized** | Token incorrecto | Verificar token Analista |
| **400 Bad Request** | Algún campo inválido | Verificar types de datos |

---

## ?? DOCUMENTACIÓN DE REFERENCIA

- **REFERENCIA_RAPIDA_PAGO_ANTICIPADO.md** - Código listo para copiar
- **PUERTOS_BACKEND_VERIFICADOS.md** - Configuración de puertos
- **DOCUMENTACION_ENDPOINTS_PAGO_ANTICIPADO.md** - APIs completas

---

## ?? PRÓXIMOS PASOS

1. ? Copiar código anterior
2. ? Actualizar URL base
3. ? Crear componente modal
4. ? Integrar en página
5. ? Testing y validación
6. ? Deploy a producción

---

**¡Listo para implementar! El backend está esperando en `https://localhost:7280` ?**

