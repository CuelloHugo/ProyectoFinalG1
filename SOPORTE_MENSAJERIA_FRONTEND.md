# ?? Sistema de Soporte y Mensajería - Guía Frontend

## Flujo de Comunicación

```
???????????????     ?????????????????     ????????????????
?   CLIENTE   ? ??  ?   ANALISTA    ? ??  ?  SUPERADMIN  ?
???????????????     ?????????????????     ????????????????
       ? ?          ?
   Crea tickets  Responde tickets     Supervisa todo
   Envía mensajes    Asigna tickets       Asigna analistas
   Ve respuestas     Cierra tickets       Ve estadísticas
```

---

## ?? Endpoints API

### Base URL
```
http://localhost:5000/api/soporte
```

### Headers Requeridos
```javascript
{
  'Authorization': 'Bearer {token}',
  'Content-Type': 'application/json'
}
```

---

## ?? Endpoints para CLIENTE

### 1. Crear Ticket
```http
POST /api/soporte/tickets
```
```javascript
// Request
{
  "asunto": "Problema con mi préstamo",
  "mensajeInicial": "No puedo ver mis cuotas pendientes",
  "categoria": "Préstamos",  // General, Préstamos, Pagos, Cuenta, Técnico, Otro
  "prioridad": "Alta"        // Baja, Normal, Alta, Urgente
}

// Response
{
  "success": true,
  "ticketId": 15,
  "message": "Ticket creado correctamente. Un analista te responderá pronto."
}
```

### 2. Obtener Mis Tickets
```http
GET /api/soporte/mis-tickets
```
```javascript
// Response
{
"success": true,
  "data": [
    {
 "id": 15,
      "asunto": "Problema con mi préstamo",
      "estado": "EnProceso",
      "estadoIcono": "??",
      "estadoColor": "#eab308",
      "categoria": "Préstamos",
      "prioridad": "Alta",
      "prioridadIcono": "??",
      "clienteNombreCompleto": "Juan Pérez",
      "fechaCreacion": "2024-11-24T10:30:00Z",
      "fechaCreacionFormateada": "24/11/2024 10:30",
      "tiempoTranscurrido": "hace 2 horas",
    "totalMensajes": 3,
   "tieneMensajesNoLeidos": true,
      "analistaAsignadoId": 5,
      "analistaAsignadoNombre": "María Analista",
      "estaAsignado": true
    }
  ],
  "total": 1
}
```

### 3. Ver Detalle del Ticket (Conversación)
```http
GET /api/soporte/tickets/{ticketId}
```
```javascript
// Response
{
  "success": true,
  "data": {
    "id": 15,
    "asunto": "Problema con mi préstamo",
    "estado": "EnProceso",
    "estadoIcono": "??",
    "categoria": "Préstamos",
    "prioridad": "Alta",
    "clienteId": 10,
    "clienteNombre": "Juan Pérez",
    "clienteEmail": "juan@email.com",
    "fechaCreacion": "2024-11-24T10:30:00Z",
    "fechaCreacionFormateada": "24/11/2024 10:30",
    "puedeResponder": true,
    "estaAsignado": true,
    "analistaAsignadoId": 5,
    "analistaAsignadoNombre": "María Analista",
    "totalMensajes": 3,
    "mensajes": [
      {
        "id": 1,
        "usuarioId": 10,
 "usuarioNombre": "Juan Pérez",
  "usuarioRol": "Cliente",
        "esCliente": true,
        "mensaje": "No puedo ver mis cuotas pendientes",
        "fechaEnvio": "2024-11-24T10:30:00Z",
        "fechaEnvioFormateada": "24/11/2024 10:30",
        "horaEnvio": "10:30",
        "tiempoTranscurrido": "hace 2 horas",
        "leido": true,
        "tipoRemitente": "Cliente",
        "avatarInicial": "J",
        "colorAvatar": "#3b82f6",
        "alineacion": "right"
    },
   {
        "id": 2,
        "usuarioId": 5,
"usuarioNombre": "María Analista",
        "usuarioRol": "Analista",
"esCliente": false,
     "mensaje": "Hola Juan, estoy revisando tu caso...",
 "fechaEnvio": "2024-11-24T11:00:00Z",
        "fechaEnvioFormateada": "24/11/2024 11:00",
        "horaEnvio": "11:00",
        "tiempoTranscurrido": "hace 1 hora",
    "leido": true,
  "tipoRemitente": "Analista",
        "avatarInicial": "M",
        "colorAvatar": "#10b981",
"alineacion": "left"
      }
    ]
  }
}
```

### 4. Enviar Mensaje
```http
POST /api/soporte/tickets/{ticketId}/mensajes
```
```javascript
// Request
{
  "mensaje": "Gracias por responder. El problema es que..."
}

// Response
{
  "success": true,
  "message": "Mensaje enviado correctamente",
  "data": {
    "id": 3,
    "usuarioId": 10,
    "usuarioNombre": "Juan Pérez",
    "usuarioRol": "Cliente",
    "esCliente": true,
    "mensaje": "Gracias por responder. El problema es que...",
    "fechaEnvio": "2024-11-24T12:00:00Z",
    "leido": false,
    "tipoRemitente": "Cliente",
    "avatarInicial": "J",
    "colorAvatar": "#3b82f6",
    "alineacion": "right"
  }
}
```

### 5. Obtener Mensajes No Leídos (Badge)
```http
GET /api/soporte/mensajes-no-leidos
```
```javascript
// Response
{
  "success": true,
  "data": {
    "totalNoLeidos": 5,
    "ticketsConMensajesNuevos": 2
  }
}
```

---

## ??? Endpoints para ANALISTA

### 1. Obtener Todos los Tickets
```http
GET /api/soporte/tickets
```

### 2. Obtener Mis Tickets Asignados
```http
GET /api/soporte/mis-asignados
```

### 3. Tomar un Ticket (Auto-asignarse)
```http
POST /api/soporte/tickets/{ticketId}/tomar
```
```javascript
// Response
{
  "success": true,
  "message": "Ticket asignado a María Analista"
}
```

### 4. Cambiar Estado del Ticket
```http
PUT /api/soporte/tickets/{ticketId}/estado
```
```javascript
// Request
{
  "nuevoEstado": "EnProceso"  // Abierto, EnProceso, Resuelto, Cerrado
}

// Response
{
  "success": true,
  "message": "Estado actualizado a EnProceso"
}
```

### 5. Cerrar Ticket
```http
PUT /api/soporte/tickets/{ticketId}/cerrar
```

### 6. Enviar Respuesta Rápida
```http
POST /api/soporte/tickets/{ticketId}/respuesta-rapida
```
```javascript
// Request
{
  "tipoRespuesta": "recibido"  // recibido, proceso, info_adicional, resuelto
}

// Response
{
  "success": true,
  "message": "Respuesta enviada",
  "data": { /* mensaje enviado */ }
}
```

### 7. Obtener Estadísticas
```http
GET /api/soporte/estadisticas
```
```javascript
// Response
{
  "success": true,
  "data": {
    "ticketsAbiertos": 10,
    "ticketsEnProceso": 5,
    "ticketsResueltos": 20,
    "ticketsCerrados": 50,
    "totalTickets": 85,
    "ticketsHoy": 3,
    "ticketsSinAsignar": 2,
    "tiempoPromedioRespuestaHoras": 2.5,
    "ticketsActivos": 15,
    "porcentajeResueltos": 82.4,
    "tiempoPromedioFormateado": "2.5 horas"
  }
}
```

---

## ?? Endpoints para SUPERADMIN

Tiene acceso a todos los endpoints de Analista, más:

### 1. Asignar Ticket a Analista
```http
POST /api/soporte/tickets/{ticketId}/asignar
```
```javascript
// Request
{
  "analistaId": 5
}

// Response
{
  "success": true,
  "message": "Ticket asignado a María Analista"
}
```

---

## ?? Endpoint de Utilidad

### Obtener Opciones (Dropdowns)
```http
GET /api/soporte/opciones
```
```javascript
// Response
{
"success": true,
  "data": {
  "categorias": ["General", "Préstamos", "Pagos", "Cuenta", "Técnico", "Otro"],
    "prioridades": ["Baja", "Normal", "Alta", "Urgente"],
"estados": ["Abierto", "EnProceso", "Resuelto", "Cerrado"]
  }
}
```

---

## ?? Componentes React Sugeridos

### 1. Lista de Tickets (Cliente)
```jsx
// MisTickets.jsx
const MisTickets = () => {
  const [tickets, setTickets] = useState([]);
  
  useEffect(() => {
    fetch('/api/soporte/mis-tickets', {
      headers: { 'Authorization': `Bearer ${token}` }
    })
    .then(res => res.json())
    .then(data => setTickets(data.data));
  }, []);

  return (
    <div className="tickets-list">
      {tickets.map(ticket => (
        <div key={ticket.id} className="ticket-card">
     <span className="estado">{ticket.estadoIcono}</span>
      <h3>{ticket.asunto}</h3>
          <p>Categoría: {ticket.categoria}</p>
  <p>{ticket.tiempoTranscurrido}</p>
     {ticket.tieneMensajesNoLeidos && (
     <span className="badge">Nuevos mensajes</span>
          )}
        </div>
      ))}
    </div>
  );
};
```

### 2. Chat de Ticket
```jsx
// TicketChat.jsx
const TicketChat = ({ ticketId }) => {
  const [ticket, setTicket] = useState(null);
  const [nuevoMensaje, setNuevoMensaje] = useState('');

  const cargarTicket = async () => {
    const res = await fetch(`/api/soporte/tickets/${ticketId}`, {
      headers: { 'Authorization': `Bearer ${token}` }
    });
    const data = await res.json();
    setTicket(data.data);
  };

  const enviarMensaje = async () => {
    await fetch(`/api/soporte/tickets/${ticketId}/mensajes`, {
      method: 'POST',
      headers: {
        'Authorization': `Bearer ${token}`,
        'Content-Type': 'application/json'
      },
body: JSON.stringify({ mensaje: nuevoMensaje })
    });
    setNuevoMensaje('');
    cargarTicket(); // Recargar mensajes
  };

  return (
    <div className="chat-container">
      <div className="ticket-header">
        <h2>{ticket?.asunto}</h2>
 <span style={{ color: ticket?.estadoColor }}>
          {ticket?.estadoIcono} {ticket?.estado}
        </span>
      </div>
      
  <div className="mensajes">
{ticket?.mensajes.map(msg => (
          <div 
            key={msg.id} 
       className={`mensaje ${msg.alineacion}`}
    style={{ backgroundColor: msg.colorAvatar + '20' }}
          >
         <div className="avatar" style={{ backgroundColor: msg.colorAvatar }}>
   {msg.avatarInicial}
         </div>
            <div className="contenido">
   <span className="nombre">{msg.usuarioNombre}</span>
              <span className="rol">({msg.tipoRemitente})</span>
              <p>{msg.mensaje}</p>
  <span className="tiempo">{msg.tiempoTranscurrido}</span>
      </div>
          </div>
        ))}
      </div>

 {ticket?.puedeResponder && (
        <div className="input-area">
          <textarea 
            value={nuevoMensaje}
         onChange={e => setNuevoMensaje(e.target.value)}
            placeholder="Escribe tu mensaje..."
          />
          <button onClick={enviarMensaje}>Enviar</button>
      </div>
      )}
    </div>
  );
};
```

### 3. Badge de Notificaciones
```jsx
// NotificationBadge.jsx
const NotificationBadge = () => {
  const [conteo, setConteo] = useState(0);

  useEffect(() => {
    const verificar = async () => {
      const res = await fetch('/api/soporte/mensajes-no-leidos', {
        headers: { 'Authorization': `Bearer ${token}` }
      });
      const data = await res.json();
      setConteo(data.data.totalNoLeidos);
    };
    
verificar();
    const interval = setInterval(verificar, 30000); // Cada 30 segundos
    return () => clearInterval(interval);
  }, []);

  return conteo > 0 ? (
    <span className="notification-badge">{conteo}</span>
  ) : null;
};
```

---

## ?? Estados del Ticket

| Estado | Icono | Color | Descripción |
|--------|-------|-------|-------------|
| Abierto | ?? | #22c55e (verde) | Ticket nuevo, sin atender |
| EnProceso | ?? | #eab308 (amarillo) | Siendo atendido por soporte |
| Resuelto | ? | #3b82f6 (azul) | Problema resuelto |
| Cerrado | ?? | #ef4444 (rojo) | Ticket finalizado |

---

## ?? Prioridades

| Prioridad | Icono | Descripción |
|-----------|-------|-------------|
| Urgente | ?? | Requiere atención inmediata |
| Alta | ?? | Importante |
| Normal | ?? | Estándar |
| Baja | ?? | Puede esperar |

---

## ?? Tips de Implementación

1. **Polling vs WebSockets**: Para tiempo real, considera implementar SignalR
2. **Cache**: Cachea las opciones (categorías, prioridades)
3. **Optimistic Updates**: Muestra el mensaje antes de confirmar envío
4. **Auto-scroll**: Scroll automático al último mensaje
5. **Notificaciones**: Usa el badge para mostrar mensajes no leídos

---

## ?? Testing con cURL

```bash
# Crear ticket (Cliente)
curl -X POST http://localhost:5000/api/soporte/tickets \
  -H "Authorization: Bearer {TOKEN}" \
  -H "Content-Type: application/json" \
  -d '{"asunto":"Test","mensajeInicial":"Prueba","categoria":"General"}'

# Enviar mensaje
curl -X POST http://localhost:5000/api/soporte/tickets/1/mensajes \
  -H "Authorization: Bearer {TOKEN}" \
  -H "Content-Type: application/json" \
  -d '{"mensaje":"Hola, tengo una consulta"}'

# Obtener estadísticas (Analista/SuperAdmin)
curl http://localhost:5000/api/soporte/estadisticas \
  -H "Authorization: Bearer {TOKEN}"
```
