# ?? QUICK REFERENCE - AUTO-DISMISS (20 SEG)

**Copiar y pegar rápido**

---

## ?? ENDPOINTS

### Obtener Notificaciones Activas
```bash
GET /api/notificaciones/activas
```

### Obtener Contador
```bash
GET /api/notificaciones/contar-activas
```

### Marcar Leída + Actualizar Contador
```bash
POST /api/notificaciones/{id}/marcar-leida
```

---

## ?? RESPUESTA TÍPICA

```json
{
  "success": true,
  "count": 2,
  "unreadCount": 1,
  "notificaciones": [
    {
      "id": 150,
      "titulo": "?? Abono a Capital",
      "mensaje": "Se ha registrado un abono de RD$ 500.00...",
      "leida": false,
  "segundosRestantes": 15,
      "porcentajeProgreso": 75,
      "estaActiva": true,
      "tipo": "Abono",
    "colorIndicador": "info"
    }
  ]
}
```

---

## ?? CAMPOS CLAVE

| Campo | Tipo | Rango | Uso |
|-------|------|-------|-----|
| `segundosRestantes` | int | 0-20 | Barra de progreso |
| `porcentajeProgreso` | int | 0-100 | Animación |
| `estaActiva` | bool | - | Mostrar/ocultar |
| `colorIndicador` | string | success, info, warning, danger | Color CSS |

---

## ?? JAVASCRIPT RÁPIDO

### Fetch Simple
```javascript
const notificaciones = await fetch('/api/notificaciones/activas', {
  headers: { 'Authorization': `Bearer ${token}` }
}).then(r => r.json());
```

### Marcar Leída
```javascript
await fetch(`/api/notificaciones/${id}/marcar-leida`, {
  method: 'POST',
  headers: { 'Authorization': `Bearer ${token}` }
});
```

### Loop Cada 2 Segundos
```javascript
setInterval(() => {
  obtenerNotificacionesActivas();
}, 2000);
```

---

## ?? ESTILOS RÁPIDOS

### Barra de Progreso (20 segundos)
```css
.progress {
  animation: shrink 20s linear forwards;
}

@keyframes shrink {
  from { width: 100%; }
  to { width: 0%; }
}
```

### Auto-Disappear
```css
.notificacion {
  animation: fadeOut 20s ease-in-out forwards 19.5s;
}

@keyframes fadeOut {
  from { opacity: 1; }
  to { opacity: 0; }
}
```

---

## ?? CONFIGURACIÓN

**Cambiar tiempo de expiración**

Archivo: `Servicios/Implementacion/NotificacionService.cs`

```csharp
var hace20Segundos = ahora.AddSeconds(-20);  // ? AQUÍ
```

Opciones:
- 10 seg: `AddSeconds(-10)`
- 30 seg: `AddSeconds(-30)`
- 1 min: `AddSeconds(-60)`

---

## ?? TABLA COMPARATIVA

| Antes | Ahora |
|-------|-------|
| ? segundos | 20 segundos |
| Contador manual | Contador automático |
| Todas las notif. | Solo < 20 seg |
| Sin barra progreso | Con barra |
| 2 endpoints | 5 endpoints |

---

## ? TESTING RÁPIDO

### Con CURL
```bash
# 1. Obtener activas
curl http://localhost:5000/api/notificaciones/activas \
  -H "Authorization: Bearer TOKEN"

# 2. Obtener contador
curl http://localhost:5000/api/notificaciones/contar-activas \
  -H "Authorization: Bearer TOKEN"

# 3. Marcar leída
curl -X POST http://localhost:5000/api/notificaciones/1/marcar-leida \
  -H "Authorization: Bearer TOKEN"
```

---

## ?? CASOS DE USO

### 1. Bandeja de Notificaciones
```javascript
const [notificaciones, setNotificaciones] = useState([]);

useEffect(() => {
  const interval = setInterval(async () => {
    const data = await fetch('/api/notificaciones/activas');
  const json = await data.json();
    setNotificaciones(json.notificaciones);
  }, 2000);
  
  return () => clearInterval(interval);
}, []);
```

### 2. Badge en Ícono
```jsx
<span className="badge">{contador}</span>
```

### 3. Auto-Dismiss
```javascript
setTimeout(() => {
  notificacion.style.display = 'none';
}, 20000);
```

---

## ?? HEADERS REQUERIDOS

```javascript
headers: {
  'Authorization': `Bearer ${token}`,
  'Content-Type': 'application/json'
}
```

---

## ?? DEBUG

```javascript
// Log cada update
useEffect(() => {
  console.log('Notificaciones:', notificaciones.length);
  console.log('Contador:', contador);
}, [notificaciones, contador]);
```

---

## ?? MÉTODOS SERVICIO

```csharp
// Backend

ObtenerNotificacionesActivasAsync(userId)
? IEnumerable<Notificacion>

ObtenerConteoNoLeidasActivasAsync(userId)
? int

ObtenerNotificacionesConTiempoAsync(userId)
? List<(Notificacion, int segundos, bool activa)>

MarcarComoLeidaYActualizarConteoAsync(notificationId, userId)
? int (nuevo contador)

LimpiarNotificacionesExpiradasAsync()
? void
```

---

## ?? MOBILE

```jsx
// Responsive
<div className="w-full md:w-96 max-h-96 overflow-y-auto">
  {/* Notificaciones */}
</div>
```

---

## ?? COLORES PREDEFINIDOS

```javascript
const COLORES = {
  success: 'bg-green-100 text-green-800',
  info: 'bg-blue-100 text-blue-800',
  warning: 'bg-yellow-100 text-yellow-800',
  danger: 'bg-red-100 text-red-800'
};
```

---

**Generado**: 2025-01-20  
**Status**: ?? **QUICK REFERENCE COMPLETA**

