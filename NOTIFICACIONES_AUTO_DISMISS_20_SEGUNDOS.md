# ?? NOTIFICACIONES CON AUTO-DISMISS (20 SEGUNDOS)

**Generado**: 2025-01-20  
**Status**: ? **IMPLEMENTADO Y COMPILADO**

---

## ?? ¿QUÉ SE IMPLEMENTÓ?

Nuevo sistema de notificaciones con **auto-dismiss dinámico**:

1. **Auto-Dismiss en 20 segundos**: Las notificaciones desaparecen automáticamente
2. **Contador Dinámico**: El contador se reduce mientras las lees
3. **Progreso Visual**: Barra de progreso animada que muestra tiempo restante
4. **Información de Expiración**: Cada notificación sabe cuántos segundos le quedan

---

## ?? FLUJO DE NOTIFICACIONES

```
????????????????????????????????????????
? 1. Notificación creada              ?
?    FechaCreacion = DateTime.UtcNow   ?
????????????????????????????????????????
  ?
            ? (0-20 segundos)
????????????????????????????????????????
? 2. Notificación ACTIVA         ?
?    - Se muestra en la bandeja        ?
?    - Contador incluye esta notif.    ?
?    - Barra de progreso visible      ?
?    - segundosRestantes = 20, 19...1  ?
????????????????????????????????????????
           ?
   ? (20 segundos)
????????????????????????????????????????
? 3. Notificación EXPIRA             ?
?    - Se oculta (auto-dismiss)     ?
?    - Contador se reduce           ?
?    - Desaparece de la bandeja       ?
?    - segundosRestantes = 0        ?
????????????????????????????????????????
```

---

## ?? ENDPOINTS NUEVOS

### 1. Obtener Notificaciones Activas (20 seg)

**Endpoint**:
```
GET /api/notificaciones/activas
```

**Descripción**: Obtiene SOLO notificaciones con menos de 20 segundos

**Request**:
```bash
curl -X GET http://localhost:5000/api/notificaciones/activas \
  -H "Authorization: Bearer {token}"
```

**Response**:
```json
{
  "success": true,
  "count": 3,
  "unreadCount": 2,
  "notificaciones": [
    {
      "id": 150,
      "titulo": "?? Abono a Capital Registrado",
    "mensaje": "Se ha registrado un abono de RD$ 500.00...",
   "leida": false,
      "fechaCreacion": "2025-01-20T14:30:00Z",
      "segundosRestantes": 18,
      "estaActiva": true,
      "porcentajeProgreso": 90,
    "tipo": "Abono",
      "colorIndicador": "info"
    },
    {
      "id": 149,
      "titulo": "? Préstamo Cancelado Anticipadamente",
      "mensaje": "¡Felicidades! Tu préstamo ha sido cancelado...",
      "leida": false,
      "fechaCreacion": "2025-01-20T14:29:50Z",
  "segundosRestantes": 8,
      "estaActiva": true,
      "porcentajeProgreso": 40,
      "tipo": "Pago",
      "colorIndicador": "success"
    }
  ],
  "timestamp": "2025-01-20T14:30:05Z"
}
```

---

### 2. Obtener Contador de Activas

**Endpoint**:
```
GET /api/notificaciones/contar-activas
```

**Descripción**: Solo el número de notificaciones activas (menos de 20 seg)

**Request**:
```bash
curl -X GET http://localhost:5000/api/notificaciones/contar-activas \
  -H "Authorization: Bearer {token}"
```

**Response**:
```json
{
  "success": true,
  "unreadCount": 2,
  "timestamp": "2025-01-20T14:30:05Z",
  "tiempoExpiracion": 20
}
```

---

### 3. Marcar como Leída + Obtener Nuevo Conteo

**Endpoint**:
```
POST /api/notificaciones/{id}/marcar-leida
```

**Descripción**: Marca como leída y retorna el contador ACTUALIZADO

**Request**:
```bash
curl -X POST http://localhost:5000/api/notificaciones/150/marcar-leida \
  -H "Authorization: Bearer {token}"
```

**Response**:
```json
{
  "success": true,
  "message": "Notificación marcada como leída",
  "notificacionId": 150,
  "unreadCountActivas": 1,
  "timestamp": "2025-01-20T14:30:10Z"
}
```

**? Observa**: El contador bajó de 2 a 1 automáticamente

---

### 4. Obtener Contador Total (sin filtro)

**Endpoint**:
```
GET /api/notificaciones/contar
```

**Descripción**: Todas las notificaciones no leídas (sin limitar por tiempo)

**Request**:
```bash
curl -X GET http://localhost:5000/api/notificaciones/contar \
  -H "Authorization: Bearer {token}"
```

**Response**:
```json
{
  "success": true,
  "unreadCount": 5,
  "timestamp": "2025-01-20T14:30:10Z"
}
```

---

### 5. Limpiar Notificaciones Expiradas

**Endpoint**:
```
POST /api/notificaciones/limpiar-expiradas
```

**Descripción**: Elimina de BD las notificaciones con más de 20 segundos  
**Requiere**: Rol SuperAdmin o Administrador

**Request**:
```bash
curl -X POST http://localhost:5000/api/notificaciones/limpiar-expiradas \
  -H "Authorization: Bearer {token}"
```

**Response**:
```json
{
  "success": true,
  "message": "Notificaciones expiradas eliminadas"
}
```

---

## ?? CAMPOS DE LA RESPUESTA

| Campo | Tipo | Descripción |
|-------|------|-------------|
| `id` | int | ID único de notificación |
| `titulo` | string | Título con emoji |
| `mensaje` | string | Mensaje completo |
| `leida` | boolean | ¿Está leída? |
| `fechaCreacion` | datetime | Cuándo se creó |
| `segundosRestantes` | int | Segundos antes de expirar (0-20) |
| `estaActiva` | boolean | ¿Sigue activa? (segundosRestantes > 0) |
| `porcentajeProgreso` | int | 0-100 para barra visual |
| `tipo` | string | Tipo: "Pago", "Abono", "Alerta", "Error" |
| `colorIndicador` | string | CSS: "success", "info", "warning", "danger" |

---

## ?? EJEMPLOS DE USO

### Ejemplo 1: Mostrar Notificaciones Activas

```javascript
// Frontend - React
const [notificaciones, setNotificaciones] = useState([]);
const [contador, setContador] = useState(0);

// Obtener notificaciones activas
const obtenerActivas = async () => {
  const res = await fetch('/api/notificaciones/activas', {
    headers: { 'Authorization': `Bearer ${token}` }
  });
  const data = await res.json();
  setNotificaciones(data.notificaciones);
  setContador(data.unreadCount);
};

// Actualizar cada 2 segundos
useEffect(() => {
  const interval = setInterval(obtenerActivas, 2000);
  return () => clearInterval(interval);
}, []);
```

---

### Ejemplo 2: Auto-Dismiss Visual

```jsx
{notificaciones.map(noti => (
  <div
    key={noti.id}
    className={`notification notification-${noti.colorIndicador}`}
    style={{
      opacity: noti.porcentajeProgreso / 100,
      animation: `fadeOut 20s linear forwards`
    }}
  >
    <h4>{noti.titulo}</h4>
    <p>{noti.mensaje}</p>
    
  {/* Barra de progreso */}
    <div className="progress-bar">
      <div 
    style={{
          width: `${noti.porcentajeProgreso}%`,
   animation: 'shrink 20s linear forwards'
        }}
      />
    </div>
    
    {/* Contador visual */}
    <small>{noti.segundosRestantes}s</small>
  </div>
))}
```

---

### Ejemplo 3: Marcar como Leída + Actualizar Contador

```javascript
const marcarLeida = async (notificacionId) => {
  const res = await fetch(`/api/notificaciones/${notificacionId}/marcar-leida`, {
    method: 'POST',
    headers: { 'Authorization': `Bearer ${token}` }
  });
  
  const data = await res.json();
  
  // El contador se actualiza automáticamente
  setContador(data.unreadCountActivas);
  
// Remover del array
  setNotificaciones(prev => 
    prev.filter(n => n.id !== notificacionId)
  );
};
```

---

## ?? CONFIGURACIÓN EN BACKEND

### Tiempo de Expiración

El tiempo está configurado en **20 segundos**. Para cambiar, edita:

**Archivo**: `Servicios/Implementacion/NotificacionService.cs`

```csharp
public async Task<int> ObtenerConteoNoLeidasActivasAsync(int userId)
{
    var ahora = DateTime.UtcNow;
    var hace20Segundos = ahora.AddSeconds(-20);  // ? CAMBIAR AQUÍ
    
    return await _context.Notificaciones
        .Where(n => n.UsuarioId == userId && 
    !n.Leida && 
   n.FechaCreacion >= hace20Segundos)
        .CountAsync();
}
```

Para **30 segundos**: `AddSeconds(-30)`  
Para **10 segundos**: `AddSeconds(-10)`

---

## ?? TABLA DE COMPARACIÓN

| Característica | Antes | Ahora |
|---|---|---|
| **Duración en pantalla** | ? (permanente) | 20 segundos |
| **Contador actualiza** | Manual | Automático |
| **Notificaciones activas** | Todas | Solo < 20 seg |
| **Barra de progreso** | ? No | ? Sí |
| **Endpoints** | 2 | 5 (3 nuevos) |
| **Auto-dismiss** | ? No | ? Sí |
| **Tiempo restante** | ? No | ? Sí |

---

## ?? CASOS DE USO

### 1. Cliente abre app

```
Resultado esperado:
? Ve notificaciones activas (< 20 seg)
? Contador muestra solo activas
? Barra indica tiempo restante
```

### 2. Cliente lee una notificación

```
Resultado esperado:
? Se marca como leída
? Contador se reduce en 1
? Sigue visible pero marcada como leída
```

### 3. Pasan 20 segundos desde creación

```
Resultado esperado:
? Notificación desaparece (auto-dismiss)
? Contador se reduce automáticamente
? No aparece en "activas"
```

### 4. Admin ejecuta limpieza

```
Resultado esperado:
? Se eliminan notificaciones expiradas
? Base de datos más limpia
? Menos datos que sincronizar
```

---

## ?? SEGURIDAD

? Todos los endpoints requieren autenticación  
? Solo el usuario propietario ve sus notificaciones  
? Limpiar expiradas requiere rol SuperAdmin

---

## ?? MÉTODOS DEL SERVICIO

| Método | Descripción |
|--------|-------------|
| `ObtenerNotificacionesActivasAsync()` | Filtra por < 20 seg |
| `ObtenerConteoNoLeidasActivasAsync()` | Cuántas activas sin leer |
| `ObtenerNotificacionesConTiempoAsync()` | Incluye segundosRestantes |
| `MarcarComoLeidaYActualizarConteoAsync()` | Marca + retorna conteo |
| `LimpiarNotificacionesExpiradasAsync()` | Elimina expiradas |

---

## ? ESTADO FINAL

```
? Auto-dismiss en 20 segundos: IMPLEMENTADO
? Contador dinámico: IMPLEMENTADO
? Barra de progreso: IMPLEMENTADO
? Información de expiración: IMPLEMENTADO
? Endpoints nuevos: 3 IMPLEMENTADOS
? Compilación: EXITOSA
? Documentación: COMPLETA

?? LISTO PARA USAR EN FRONTEND
```

---

**Generado**: 2025-01-20  
**Status**: ? **IMPLEMENTACIÓN COMPLETADA**
