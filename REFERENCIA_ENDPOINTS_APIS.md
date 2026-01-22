# ?? REFERENCIA RÁPIDA - ENDPOINTS Y APIs

**Guía rápida para desarrolladores frontend**

---

## ?? ENDPOINTS MODIFICADOS/NUEVOS

### 1?? PRODUCTOS - Eliminación Inteligente

```http
DELETE /api/productos/{id}
Authorization: Bearer {jwt_token}
Roles: SuperAdmin

RESPUESTA SI SE DESACTIVA (400):
{
  "success": true,
  "productoId": 1,
  "nombre": "Préstamo Rápido RD$1,000",
  "estado": "INACTIVO",
  "eliminadoFisicamente": false,
"prestamosActivos": 3,
  "message": "El producto tiene 3 préstamo(s) activo(s) y fue desactivado.",
  "razon": "El producto tiene 3 préstamo(s) activo(s)...",
  "accion": "desactivado"
}

RESPUESTA SI SE ELIMINA (200):
{
  "success": true,
  "productoId": 1,
  "nombre": "Préstamo Rápido RD$1,000",
  "estado": "ELIMINADO",
  "eliminadoFisicamente": true,
  "prestamosActivos": 0,
  "message": "Producto 'Préstamo Rápido RD$1,000' eliminado completamente.",
  "accion": "eliminado"
}
```

---

### 2?? NOTIFICACIONES - Marcar como Leída (NUEVA)

```http
POST /api/notificaciones/{notificacionId}/marcar-leida
Authorization: Bearer {jwt_token}
Content-Type: application/json

BODY:
{
  "usuarioId": 123
}

RESPUESTA (200):
{
  "nuevoConteo": 4
}
```

**Notas**:
- Retorna el nuevo contador de notificaciones NO LEÍDAS
- Si retorna 0, ocultar badge
- Si retorna > 0, actualizar badge

---

### 3?? NOTIFICACIONES - Obtener Conteo (NUEVA)

```http
GET /api/notificaciones/{usuarioId}/conteo-no-leidas
Authorization: Bearer {jwt_token}

RESPUESTA (200):
{
  "conteo": 4
}
```

**Notas**:
- Usar al cargar página para obtener conteo actual
- Si conteo = 0, no mostrar badge
- Si conteo > 0, mostrar badge con el número

---

### 4?? PAGOS - Abono a Capital (EXISTENTE CON MEJORAS)

```http
POST /api/pagos-avanzados/abono-capital
Authorization: Bearer {jwt_token}
Roles: Analista, SuperAdmin
Content-Type: application/json

BODY:
{
  "prestamoId": 123,
  "montoAbono": 5000.00,
  "comentarios": "Abono solicitado por cliente"
}

RESPUESTA (200):
{
  "success": true,
"message": "Abono registrado correctamente. Capital reducido: RD$ 5,000.00",
  "resultado": {
    "prestamoId": 123,
    "montoAbono": 5000.00,
    "abonoAMora": 500.00,
    "abonoAInteres": 1000.00,
 "abonoACapital": 3500.00,
    "penalidad": 0,
    "saldoCapitalAnterior": 20000.00,
"saldoCapitalActual": 16500.00,
    "saldoTotalPendiente": 15000.00,
    "cuotasAfectadas": 3,
    "cuotasPendientes": 2,
    "mensaje": "Abono aplicado a 3 cuota(s).",
    "analistaId": 5,
    "analistaNombre": "Carlos García"
  }
}
```

**NOTIFICACIÓN AUTOMÁTICA**:
```
Título: "?? Abono a Capital Registrado"
Mensaje: "Se ha registrado un abono de RD$ 5,000.00 a tu 
       préstamo #123. Nuevo saldo pendiente: RD$ 15,000.00. 
    Tu capital se ha reducido exitosamente."
```

**Cambios**:
- ? Notificación automática al cliente
- ? Si se completa ? Estado préstamo = "Saldado"
- ? Si se completa ? Cliente habilitado para nuevo préstamo

---

### 5?? PAGOS - Pago Anticipado (EXISTENTE CON MEJORAS)

```http
POST /api/pagos-avanzados/pago-anticipado
Authorization: Bearer {jwt_token}
Roles: Analista, SuperAdmin
Content-Type: application/json

BODY:
{
  "prestamoId": 123,
  "confirmarPago": true
}

RESPUESTA (200):
{
  "success": true,
  "message": "Pago anticipado ejecutado correctamente.",
  "resultado": {
    "prestamoId": 123,
    "capitalPagado": 20000.00,
    "interesPagado": 2800.00,
    "moraPagada": 500.00,
    "penalidadPagada": 300.00,
    "totalPagado": 23600.00,
    "estadoPrestamoAnterior": "Activo",
    "estadoPrestamoNuevo": "PagadoAnticipado",
    "cuotasCanceladas": 6,
  "analistaId": 5,
    "analistaNombre": "Carlos García",
    "mensaje": "Prestamo cancelado. Se aplicaron 6 cuotas y penalidad del 5%."
  }
}
```

**NOTIFICACIÓN AUTOMÁTICA**:
```
Título: "? Préstamo Cancelado Anticipadamente"
Mensaje: "¡Felicidades! Tu préstamo #123 ha sido cancelado 
 anticipadamente. Total pagado: RD$ 23,600.00 
          (incluye penalidad: RD$ 300.00). 
    Ya puedes solicitar un nuevo préstamo desde cero."
```

**Cambios**:
- ? Notificación automática al cliente
- ? Todas cuotas marcadas como PAGADAS
- ? Préstamo marcado como "PagadoAnticipado"
- ? Cliente habilitado para nuevo préstamo automáticamente

---

## ?? FLUJOS AUTOMÁTICOS

### Cuando Cliente Completa Abono

```
Cliente paga abono
    ?
Analista registra abono
    ?
Sistema calcula: Mora ? Interés ? Capital
    ?
Sistema verifica: ¿Todas cuotas pagadas?
    ?
SI:
  ?? Marca préstamo = "Saldado"
  ?? Marca préstamo = "Finalizado" ? AUTOMÁTICO
  ?? Envía notificación al cliente
  ?? Cliente ya puede solicitar otro préstamo
  ?? Auditoría registra todo
```

---

### Cuando Cliente Paga Anticipadamente

```
Cliente solicita pago anticipado
    ?
Analista executa pago
    ?
Sistema calcula:
  ?? Saldo total pendiente
  ?? Penalidad por pago anticipado
  ?? Total a pagar = Saldo + Penalidad
  ?
Sistema marca:
  ?? Todas cuotas = "Pagadas"
  ?? Préstamo = "PagadoAnticipado"
  ?? Préstamo = "Finalizado" ? AUTOMÁTICO
  ?? Auditoría registra todo
  ?
Sistema notifica:
  ?? Envía notificación especial al cliente
  ?? Incluye: Total + Penalidad
  ?? Menciona: "Ya puedes solicitar nuevo préstamo"
  ?? Cliente ve confirmación en panel
```

---

## ?? EJEMPLOS PRÁCTICOS

### JavaScript/React

```javascript
// 1. Marcar notificación como leída
async function marcarNotificacionLeida(notificacionId, usuarioId) {
const response = await fetch(
    `/api/notificaciones/${notificacionId}/marcar-leida`,
  {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
 'Authorization': `Bearer ${token}`
      },
      body: JSON.stringify({ usuarioId })
    }
  );
  
  const data = await response.json();
  console.log('Nuevo conteo:', data.nuevoConteo);
  
  // Actualizar badge
  if (data.nuevoConteo === 0) {
    badge.style.display = 'none';
  } else {
    badge.textContent = data.nuevoConteo;
  }
}

// 2. Obtener conteo de notificaciones
async function obtenerConteoNotificaciones(usuarioId) {
  const response = await fetch(
    `/api/notificaciones/${usuarioId}/conteo-no-leidas`,
    {
      headers: { 'Authorization': `Bearer ${token}` }
    }
  );
  
  const data = await response.json();
return data.conteo; // 0, 1, 2, etc.
}

// 3. Registrar abono a capital
async function registrarAbono(prestamoId, monto) {
  const response = await fetch('/api/pagos-avanzados/abono-capital', {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      'Authorization': `Bearer ${token}`
    },
    body: JSON.stringify({
      prestamoId,
      montoAbono: monto,
      comentarios: 'Abono registrado'
    })
  });
  
  const data = await response.json();
  if (data.success) {
    console.log('Abono registrado:', data.resultado);
    // Cliente recibe notificación automáticamente
  }
}

// 4. Ejecutar pago anticipado
async function ejecutarPagoAnticipado(prestamoId) {
  const response = await fetch('/api/pagos-avanzados/pago-anticipado', {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      'Authorization': `Bearer ${token}`
    },
    body: JSON.stringify({
      prestamoId,
      confirmarPago: true
    })
  });
  
  const data = await response.json();
  if (data.success) {
    console.log('Pago ejecutado:', data.resultado);
    // Cliente recibe notificación automáticamente
 // Cliente ya puede solicitar nuevo préstamo
  }
}

// 5. Eliminar producto
async function eliminarProducto(productoId) {
  const response = await fetch(`/api/productos/${productoId}`, {
    method: 'DELETE',
    headers: { 'Authorization': `Bearer ${token}` }
  });
  
  const data = await response.json();
  if (data.success) {
    if (data.eliminadoFisicamente) {
 console.log('Producto eliminado completamente');
    } else {
      console.log('Producto desactivado porque tiene préstamos activos');
      console.log(`Préstamos activos: ${data.prestamosActivos}`);
    }
  }
}
```

---

## ?? CÓDIGOS HTTP

| Código | Significado | Ejemplo |
|--------|-----------|---------|
| **200** | Éxito | Abono registrado correctamente |
| **201** | Creado | Notificación creada |
| **400** | Error cliente | Producto tiene préstamos activos |
| **401** | No autenticado | JWT inválido o expirado |
| **403** | No autorizado | Rol insuficiente |
| **404** | No encontrado | Producto no existe |
| **500** | Error servidor | Error inesperado en BD |

---

## ?? AUTORIZACIÓN

### Por Role

```
SuperAdmin:
  ? Puede todo

Analista:
  ? POST /api/pagos-avanzados/abono-capital
  ? POST /api/pagos-avanzados/pago-anticipado
  ? DELETE /api/productos

Cliente:
  ? Acceso a estos endpoints (solo notificaciones propias)
```

### Por JWT

Todos los endpoints requieren:
```
Authorization: Bearer {token}
```

El token debe incluir:
- `sub` (usuario ID)
- `role` (rol del usuario)
- `email` (email)

---

## ?? VALIDACIONES

### Errores Comunes

```
? "El producto tiene X préstamo(s) activo(s)"
   ? Intento de eliminar producto con préstamos en:
      Activo, Solicitado, En Revisión, Aprobado

? "Solo se pueden realizar abonos en préstamos Activos"
   ? Intento abono en préstamo no Activo

? "El monto del abono excede el saldo pendiente"
   ? Monto > Saldo total

? "Aún hay X cuota(s) sin pagar"
   ? Intento pago anticipado con cuotas pendientes

? "Usuario no autenticado"
   ? JWT inválido o expirado
```

---

## ?? FLUJO TÍPICO EN REACT

```javascript
// 1. Cargar notificaciones al iniciar
useEffect(() => {
  obtenerConteoNotificaciones(usuarioId)
    .then(conteo => {
      if (conteo > 0) {
        setBadge(conteo);
    }
    });
}, [usuarioId]);

// 2. Cuando usuario abre notificación
const handleAbrirNotificacion = (notificacionId) => {
  marcarNotificacionLeida(notificacionId, usuarioId)
    .then(nuevoConteo => {
      setBadge(nuevoConteo); // Actualiza badge
    });
};

// 3. Cuando analista registra abono
const handleRegistrarAbono = async (prestamoId, monto) => {
  await registrarAbono(prestamoId, monto);
  // Cliente recibe notificación automáticamente
  mostrarMensaje('Abono registrado');
};

// 4. Cuando analista ejecuta pago anticipado
const handlePagoAnticipado = async (prestamoId) => {
  const resultado = await ejecutarPagoAnticipado(prestamoId);
  if (resultado.success) {
    // Cliente recibe notificación automáticamente
    // Cliente ya puede solicitar nuevo préstamo
  mostrarMensaje('Pago anticipado ejecutado');
  }
};
```

---

## ?? SOPORTE

**¿Endpoint no funciona?**
1. Verifica `Authorization` header
2. Verifica `Content-Type: application/json`
3. Verifica rol autorizado
4. Revisa respuesta de error

**¿Notificación no llega?**
1. Verifica `prestamoId` es válido
2. Verifica `usuarioId` es cliente
3. Revisa logs backend

**¿Contador no se actualiza?**
1. Verifica POST retorna `nuevoConteo`
2. Actualiza badge en frontend
3. Recarga página si es necesario

---

**Última actualización**: 2025-01-20  
**Versión**: 1.0  
**Status**: ? Listo para usar
