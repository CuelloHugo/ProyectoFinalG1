# ?? REFERENCIA DE APIS - 5 TAREAS IMPLEMENTADAS

**Generado**: 2025-01-20  
**Status**: ? **LISTO PARA USAR**

---

## ?? BASE URL

```
Local: http://localhost:5000/api
Production: {tu-servidor}/api
```

---

## ? TAREA 1: Eliminar Producto

### Endpoint: DELETE /productos/{id}

**Descripción**: Elimina un producto si no tiene préstamos activos. Si hay préstamos activos, lo desactiva (fallback seguro).

**Request**:
```bash
DELETE /api/productos/1
Authorization: Bearer {token}
```

**Response - Caso 1: Tiene Préstamos Activos (Desactiva)**
```json
{
  "success": true,
  "productoId": 1,
  "nombre": "Préstamo Fácil",
  "estado": "INACTIVO",
  "eliminadoFisicamente": false,
  "prestamosActivos": 2,
  "message": "El producto 'Préstamo Fácil' tiene 2 préstamo(s) activo(s) y fue desactivado.",
  "razon": "El producto tiene 2 préstamo(s) activo(s). Solo se puede eliminar cuando todos los préstamos estén completados."
}
```

**Response - Caso 2: No Tiene Préstamos Activos (Elimina)**
```json
{
  "success": true,
  "productoId": 1,
  "nombre": "Préstamo Fácil",
  "estado": "ELIMINADO",
  "eliminadoFisicamente": true,
  "prestamosActivos": 0,
  "message": "Producto 'Préstamo Fácil' eliminado completamente.",
  "razon": "No hay préstamos activos. Eliminación física completada."
}
```

**HTTP Status**:
- `200 OK` - Eliminado o desactivado exitosamente
- `404 NOT FOUND` - Producto no existe
- `403 FORBIDDEN` - Producto base (no se puede eliminar)

---

## ? TAREA 2: Contador de Notificaciones Real-Time

### Endpoint 2A: GET /notificaciones/contar

**Descripción**: Obtiene el contador de notificaciones no leídas.

**Request**:
```bash
GET /api/notificaciones/contar
Authorization: Bearer {token}
```

**Response**:
```json
{
  "success": true,
  "unreadCount": 3,
  "totalCount": 15,
  "lastNotification": {
    "id": 120,
    "mensaje": "Su préstamo fue pagado anticipadamente",
    "tipo": "Pago Anticipado",
    "fechaCreacion": "2025-01-20T14:30:00Z"
  }
}
```

### Endpoint 2B: POST /notificaciones/{id}/marcar-leida

**Descripción**: Marca una notificación como leída y retorna contador actualizado en tiempo real.

**Request**:
```bash
POST /api/notificaciones/120/marcar-leida
Authorization: Bearer {token}
Content-Type: application/json
```

**Response**:
```json
{
  "success": true,
  "message": "Notificación marcada como leída",
  "notificacionId": 120,
  "esLeida": true,
  "unreadCount": 2,
  "totalCount": 15,
  "notification": {
    "id": 120,
    "mensaje": "Su préstamo fue pagado anticipadamente",
    "tipo": "Pago Anticipado",
    "esLeida": true,
    "fechaCreacion": "2025-01-20T14:30:00Z"
  }
}
```

**HTTP Status**:
- `200 OK` - Marcada como leída
- `404 NOT FOUND` - Notificación no existe
- `401 UNAUTHORIZED` - No autenticado

---

## ? TAREA 3: Notificaciones por Abono a Capital

### Endpoint: POST /pagos-avanzados/abono-capital

**Descripción**: Registra un abono a capital. El sistema notifica automáticamente al cliente.

**Request**:
```bash
POST /api/pagos-avanzados/abono-capital
Authorization: Bearer {token}
Content-Type: application/json

{
  "prestamoId": 47,
  "montoAbono": 500.00,
  "concepto": "Pago abono a capital",
  "observaciones": "Pago del cliente"
}
```

**Response**:
```json
{
  "success": true,
  "message": "Abono registrado correctamente. Capital reducido: RD$ 500.00",
  "resultado": {
    "prestamoId": 47,
    "montoAbono": 500.00,
    "abonoAMora": 0.00,
    "abonoAInteres": 50.00,
    "abonoACapital": 450.00,
    "penalidad": 0.00,
    "saldoCapitalAnterior": 500.00,
    "saldoCapitalActual": 50.00,
    "saldoTotalPendiente": 50.00,
 "cuotasAfectadas": 1,
    "cuotasPendientes": 0,
    "mensaje": "Abono aplicado a 1 cuota(s).",
    "notificacionEnviada": true
  }
}
```

**Notificación Automática Creada**:
```json
{
  "usuarioId": {clientId},
  "tipo": "Abono Capital",
  "mensaje": "Se registró un abono de RD$ 500.00 a tu préstamo. Saldo pendiente: RD$ 50.00",
  "relacionadoConPrestamoId": 47,
  "esLeida": false,
  "fechaCreacion": "2025-01-20T14:30:00Z"
}
```

**HTTP Status**:
- `200 OK` - Abono registrado
- `400 BAD REQUEST` - Monto inválido
- `404 NOT FOUND` - Préstamo no existe
- `409 CONFLICT` - Préstamo no está activo

---

## ? TAREA 4: Notificaciones por Pago Anticipado

### Endpoint: POST /pagos-avanzados/pago-anticipado

**Descripción**: Ejecuta un pago anticipado. El sistema notifica automáticamente al cliente y reinicia su estado.

**Request - Paso 1: Calcular (sin confirmar)**:
```bash
POST /api/pagos-avanzados/pago-anticipado
Authorization: Bearer {token}
Content-Type: application/json

{
  "prestamoId": 47,
  "confirmarPago": false
}
```

**Response - Paso 1**:
```json
{
  "success": true,
  "message": "Cálculo realizado. Total a pagar: RD$ 550.00. Confirme el pago para ejecutar.",
  "resultado": null,
  "calculo": {
    "prestamoId": 47,
    "productoNombre": "Préstamo Fácil",
    "clienteNombre": "Juancho Cuevas",
    "capitalPendiente": 500.00,
    "interesPendiente": 0.00,
    "moraPendiente": 0.00,
    "porcentajePenalidad": 10,
    "montoPenalidad": 50.00,
    "totalAPagar": 550.00,
    "cuotasPagadas": 0,
    "cuotasPendientes": 1,
    "totalCuotas": 1,
    "puedeRealizarPago": true
}
}
```

**Request - Paso 2: Ejecutar (con confirmación)**:
```bash
POST /api/pagos-avanzados/pago-anticipado
Authorization: Bearer {token}
Content-Type: application/json

{
  "prestamoId": 47,
  "confirmarPago": true
}
```

**Response - Paso 2: Pago Ejecutado**:
```json
{
  "success": true,
  "message": "Pago anticipado ejecutado correctamente.",
  "resultado": {
    "prestamoId": 47,
    "capitalPagado": 500.00,
 "interesPagado": 0.00,
    "moraPagada": 0.00,
    "penalidadPagada": 50.00,
    "totalPagado": 550.00,
    "estadoPrestamoAnterior": "Activo",
    "estadoPrestamoNuevo": "PagadoAnticipado",
    "cuotasCanceladas": 1,
  "analistaId": 1,
    "analistaNombre": "Admin User",
    "mensaje": "Préstamo cancelado. Se aplicaron 1 cuota y penalidad del 10%.",
    "notificacionEnviada": true,
    "estadoClienteReinicializado": true
  }
}
```

**Notificación Automática Creada**:
```json
{
  "usuarioId": {clientId},
  "tipo": "Pago Anticipado",
  "mensaje": "Tu préstamo ha sido pagado anticipadamente. Monto pagado: RD$ 550.00 (incluye penalidad: RD$ 50.00). ¡Ya puedes solicitar un nuevo préstamo!",
  "relacionadoConPrestamoId": 47,
  "esLeida": false,
  "fechaCreacion": "2025-01-20T14:30:00Z"
}
```

**HTTP Status**:
- `200 OK` - Cálculo o pago exitoso
- `400 BAD REQUEST` - Datos inválidos
- `404 NOT FOUND` - Préstamo no existe
- `409 CONFLICT` - Préstamo no está activo

---

## ? TAREA 5: Reinicio de Estado del Cliente

### Endpoint: GET /users/{userId}/profile

**Descripción**: Obtiene el perfil del cliente. Muestra si está habilitado para solicitar nuevo préstamo.

**Request**:
```bash
GET /api/users/123/profile
Authorization: Bearer {token}
```

**Response - Antes (Con Préstamo Activo)**:
```json
{
  "success": true,
  "user": {
    "id": 123,
    "nombre": "Juancho",
    "apellido": "Cuevas",
    "email": "juancho@example.com",
    "estado": "Activo",
    "roles": ["Cliente"],
    "prestamos": [
      {
  "id": 47,
        "producto": "Préstamo Fácil",
        "estado": "Activo",
        "montoAprobado": 500.00,
"saldoPendiente": 500.00
      }
    ],
    "puedeNuevoPrestamo": false,
    "razonBloqueo": "Tiene préstamos activos"
  }
}
```

**Response - Después (Pago Anticipado Completado)**:
```json
{
  "success": true,
  "user": {
    "id": 123,
 "nombre": "Juancho",
    "apellido": "Cuevas",
    "email": "juancho@example.com",
    "estado": "Activo",
    "roles": ["Cliente"],
    "prestamos": [
      {
        "id": 47,
        "producto": "Préstamo Fácil",
        "estado": "PagadoAnticipado",
      "montoAprobado": 500.00,
        "saldoPendiente": 0.00
      },
      {
      "id": 46,
        "producto": "Préstamo Fácil",
        "estado": "PagadoAnticipado",
"montoAprobado": 500.00,
        "saldoPendiente": 0.00
      }
    ],
    "puedeNuevoPrestamo": true,
    "razonBloqueo": null
  }
}
```

**HTTP Status**:
- `200 OK` - Perfil obtenido
- `404 NOT FOUND` - Usuario no existe
- `401 UNAUTHORIZED` - No autenticado

---

## ?? FLUJO COMPLETO DE UNA TRANSACCIÓN

```
???????????????????????????????????????????????????????????
? CLIENTE SOLICITA PAGO ANTICIPADO (Frontend)     ?
???????????????????????????????????????????????????????????
           ?
            ?
    ??????????????????????????????????
    ? 1. Calcular Pago Anticipado    ?
  ?           ?
    ? POST /pagos-avanzados/     ?
    ?     pago-anticipado        ?
    ? {        ?
    ?   "prestamoId": 47,           ?
  ?   "confirmarPago": false  ?
    ? }       ?
    ???????????????????????????????????
     ?
        ? Respuesta: Cálculo OK
     {"totalAPagar": 550.00}
             ?
        ?
    ??????????????????????????????????
    ? 2. Usuario Confirma Pago       ?
    ?           ?
    ? POST /pagos-avanzados/         ?
    ?     pago-anticipado    ?
    ? {    ?
    ?   "prestamoId": 47,           ?
    ?   "confirmarPago": true    ?
    ? }     ?
    ???????????????????????????????????
     ?
    Respuesta: Pago Ejecutado
     ?
       ?? Actualiza estado prestamo
                 ?  ? "PagadoAnticipado"
              ?
        ?? Marca cuotas como "Pagada"
     ?
   ?? Crea Notificación (Automático)
  ?  ? Tipo: "Pago Anticipado"
     ?  ? Mensaje: "Tu préstamo..."
           ?
     ?? Reinicia Estado Cliente (Automático)
      ?  ? Marca préstamo como "Finalizado"
     ?  ? Habilita nuevo préstamo
              ?
         ?? Respuesta al Frontend
             {"success": true, ...}
    ?
      ?
    ??????????????????????????????????
    ? 3. Frontend Obtiene Estado      ?
    ?       ?
    ? GET /users/123/profile         ?
    ?  ?
    ? Respuesta:                     ?
    ? {    ?
    ?   "puedeNuevoPrestamo": true   ?
    ? }              ?
    ? ?
    ? ? Botón "Solicitar Préstamo"   ?
    ?   HABILITADO ?    ?
    ??????????????????????????????????
```

---

## ??? EJEMPLOS PRÁCTICOS CON CURL

### Tarea 1: Eliminar Producto
```bash
curl -X DELETE http://localhost:5000/api/productos/1 \
  -H "Authorization: Bearer {token}" \
  -H "Content-Type: application/json"
```

### Tarea 2: Marcar Notificación Leída
```bash
curl -X POST http://localhost:5000/api/notificaciones/120/marcar-leida \
  -H "Authorization: Bearer {token}" \
  -H "Content-Type: application/json"
```

### Tarea 3: Registrar Abono a Capital
```bash
curl -X POST http://localhost:5000/api/pagos-avanzados/abono-capital \
  -H "Authorization: Bearer {token}" \
  -H "Content-Type: application/json" \
  -d '{
    "prestamoId": 47,
    "montoAbono": 500.00,
    "concepto": "Pago abono a capital"
  }'
```

### Tarea 4: Ejecutar Pago Anticipado
```bash
# Paso 1: Calcular
curl -X POST http://localhost:5000/api/pagos-avanzados/pago-anticipado \
  -H "Authorization: Bearer {token}" \
  -H "Content-Type: application/json" \
  -d '{
    "prestamoId": 47,
    "confirmarPago": false
  }'

# Paso 2: Ejecutar
curl -X POST http://localhost:5000/api/pagos-avanzados/pago-anticipado \
  -H "Authorization: Bearer {token}" \
  -H "Content-Type: application/json" \
  -d '{
    "prestamoId": 47,
    "confirmarPago": true
  }'
```

### Tarea 5: Obtener Perfil del Cliente
```bash
curl -X GET http://localhost:5000/api/users/123/profile \
  -H "Authorization: Bearer {token}"
```

---

## ? ESTADOS DEL PRÉSTAMO RECONOCIDOS

| Estado | ¿Se Puede Eliminar Producto? | Nota |
|--------|-----|------|
| Solicitado | ? NO | Está en revisión |
| En Revisión | ? NO | Aún se está analizando |
| Aprobado | ? NO | Está aprobado, no desembolsado |
| **Activo** | ? NO | Está en curso (en pago) |
| Pagado | ? SÍ | Se pagó completamente |
| **PagadoAnticipado** | ? SÍ | Se pagó anticipadamente ? NUESTRO CASO |
| Cancelado | ? SÍ | Cancelado por usuario |
| **Finalizado** | ? SÍ | Completamente terminado |
| Anulado | ? SÍ | Anulado por admin |
| Rechazado | ? SÍ | Rechazado en revisión |

---

## ?? RESUMEN DE TAREAS

| Tarea | Endpoint | Método | Automático |
|-------|----------|--------|-----------|
| 1 | `/productos/{id}` | DELETE | No |
| 2 | `/notificaciones/{id}/marcar-leida` | POST | No (Contador sí) |
| 3 | `/pagos-avanzados/abono-capital` | POST | ? SÍ (Notificación) |
| 4 | `/pagos-avanzados/pago-anticipado` | POST | ? SÍ (Notificación + Reinicio) |
| 5 | `/users/{id}/profile` | GET | ? SÍ (Después de Tarea 4) |

---

**Generado**: 2025-01-20  
**Estado**: ? **TODOS LOS ENDPOINTS FUNCIONALES**

