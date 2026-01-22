# ?? GUÍA FRONTEND - NOTIFICACIONES AUTO-DISMISS

**Para**: Desarrollador React/Frontend  
**Framework**: React + TailwindCSS (adaptable)

---

## ?? INICIO RÁPIDO

### Hook Custom: useNotificaciones

```javascript
import { useState, useEffect, useCallback } from 'react';

export const useNotificaciones = (token) => {
  const [notificaciones, setNotificaciones] = useState([]);
  const [contador, setContador] = useState(0);
const [cargando, setCargando] = useState(false);

  // Obtener notificaciones activas (< 20 segundos)
  const obtenerActivas = useCallback(async () => {
    try {
 const res = await fetch('/api/notificaciones/activas', {
     headers: { 'Authorization': `Bearer ${token}` }
      });
      const data = await res.json();
      
      if (data.success) {
        setNotificaciones(data.notificaciones);
        setContador(data.unreadCount);
      }
    } catch (error) {
      console.error('Error obteniendo notificaciones:', error);
    }
  }, [token]);

  // Marcar como leída
  const marcarLeida = useCallback(async (notificacionId) => {
    try {
      const res = await fetch(
        `/api/notificaciones/${notificacionId}/marcar-leida`,
  { method: 'POST', headers: { 'Authorization': `Bearer ${token}` } }
 );
      const data = await res.json();
      
      if (data.success) {
  // Actualizar contador automáticamente
        setContador(data.unreadCountActivas);
        
        // Remover de lista
        setNotificaciones(prev => 
          prev.filter(n => n.id !== notificacionId)
        );
      }
    } catch (error) {
      console.error('Error marcando leída:', error);
    }
  }, [token]);

  // Actualizar cada 2 segundos
  useEffect(() => {
  obtenerActivas();
    const interval = setInterval(obtenerActivas, 2000);
    return () => clearInterval(interval);
  }, [obtenerActivas]);

  return { notificaciones, contador, marcarLeida };
};
```

---

## ?? Componente de Bandeja

### NotificacionesBandeja.jsx

```jsx
import { useState, useCallback } from 'react';
import { useNotificaciones } from './hooks/useNotificaciones';
import { Bell, X } from 'lucide-react';

export const NotificacionesBandeja = ({ token }) => {
  const { notificaciones, contador, marcarLeida } = useNotificaciones(token);
  const [mostrar, setMostrar] = useState(false);

  const getColorClase = (color) => {
    const colores = {
      'success': 'bg-green-100 border-green-400 text-green-800',
      'info': 'bg-blue-100 border-blue-400 text-blue-800',
      'warning': 'bg-yellow-100 border-yellow-400 text-yellow-800',
      'danger': 'bg-red-100 border-red-400 text-red-800'
    };
    return colores[color] || colores.info;
  };

  return (
  <div className="relative">
      {/* Ícono con badge */}
      <button
   onClick={() => setMostrar(!mostrar)}
   className="relative p-2 text-gray-600 hover:text-gray-900"
  >
      <Bell size={24} />
  
        {/* Badge del contador */}
        {contador > 0 && (
  <span className="absolute top-0 right-0 bg-red-500 text-white 
  text-xs font-bold rounded-full h-5 w-5 
   flex items-center justify-center animate-pulse">
   {contador}
   </span>
    )}
      </button>

    {/* Panel de notificaciones */}
      {mostrar && (
        <div className="absolute right-0 mt-2 w-96 bg-white rounded-lg 
  shadow-2xl border border-gray-200 z-50 max-h-96 overflow-y-auto">
      
        {/* Encabezado */}
    <div className="sticky top-0 bg-gray-100 border-b p-4">
   <h3 className="font-bold text-lg">
      Notificaciones 
 {contador > 0 && ` (${contador})`}
       </h3>
          </div>

 {/* Lista de notificaciones */}
       {notificaciones.length === 0 ? (
         <div className="p-8 text-center text-gray-500">
      <p>? No hay notificaciones activas</p>
      <small className="text-xs mt-2">
         Las notificaciones expiran después de 20 segundos
     </small>
   </div>
          ) : (
  <div className="divide-y">
           {notificaciones.map(noti => (
      <NotificacionItem
key={noti.id}
   notificacion={noti}
            onMarcarLeida={marcarLeida}
          colorClase={getColorClase(noti.colorIndicador)}
    />
  ))}
    </div>
     )}
        </div>
    )}
 </div>
  );
};
```

---

## ?? Componente Individual de Notificación

### NotificacionItem.jsx

```jsx
import { X } from 'lucide-react';
import { useEffect, useState } from 'react';

export const NotificacionItem = ({ notificacion, onMarcarLeida, colorClase }) => {
  const [segundos, setSegundos] = useState(notificacion.segundosRestantes);
  const [salida, setSalida] = useState(false);

  // Actualizar segundos
  useEffect(() => {
    const timer = setInterval(() => {
      setSegundos(s => {
        if (s <= 0) {
       setSalida(true);
       return 0;
  }
 return s - 1;
      });
    }, 1000);

    return () => clearInterval(timer);
  }, []);

  // Auto-dismiss cuando llega a 0
  useEffect(() => {
    if (segundos === 0) {
      setTimeout(() => setSalida(true), 500);
    }
}, [segundos]);

  if (salida && segundos === 0) {
    return null;
  }

  return (
    <div
      className={`p-4 border-l-4 transition-all duration-500 
        ${colorClase} 
       ${salida ? 'opacity-0 scale-95' : 'opacity-100 scale-100'}`}
    >
      {/* Contenido */}
   <div className="flex justify-between items-start gap-3">
   <div className="flex-1">
       <h4 className="font-semibold">{notificacion.titulo}</h4>
      <p className="text-sm mt-1">{notificacion.mensaje}</p>
   </div>
        
        {/* Botón cerrar */}
      <button
          onClick={() => onMarcarLeida(notificacion.id)}
     className="flex-shrink-0 p-1 hover:bg-black/10 rounded"
          title="Marcar como leída"
        >
     <X size={18} />
    </button>
      </div>

      {/* Barra de progreso */}
<div className="mt-3 h-1 bg-black/20 rounded-full overflow-hidden">
        <div
 className="h-full bg-black/60 transition-all duration-500"
 style={{
       width: `${(segundos / 20) * 100}%`
       }}
        />
   </div>

      {/* Contador */}
   <div className="mt-2 flex justify-between items-center">
   <small className="opacity-70">
          {notificacion.tipo}
        </small>
    <small className={`font-mono font-bold 
          ${segundos <= 5 ? 'text-red-600 animate-pulse' : ''}`}>
  {segundos}s
      </small>
      </div>
    </div>
  );
};
```

---

## ?? CSS Animation Styles

```css
/* tailwind.config.js o styles.css */

@keyframes slideIn {
  from {
    transform: translateX(400px);
    opacity: 0;
  }
  to {
    transform: translateX(0);
    opacity: 1;
  }
}

@keyframes slideOut {
  from {
    transform: translateX(0);
    opacity: 1;
  }
  to {
    transform: translateX(400px);
    opacity: 0;
  }
}

@keyframes progressShrink {
  from {
    width: 100%;
  }
  to {
    width: 0%;
  }
}

.notification {
  animation: slideIn 0.3s ease-out;
}

.notification.exit {
  animation: slideOut 0.3s ease-in forwards;
}

.progress-bar {
  animation: progressShrink 20s linear forwards;
}
```

---

## ?? Integración en Layout Principal

```jsx
import { NotificacionesBandeja } from './components/NotificacionesBandeja';

export const Layout = ({ token, children }) => {
  return (
    <div className="min-h-screen bg-gray-50">
      {/* Header */}
      <header className="bg-white shadow">
  <div className="max-w-7xl mx-auto px-4 py-4 flex justify-between items-center">
          <h1 className="text-2xl font-bold">Mi App</h1>
     
          {/* Notificaciones */}
          <NotificacionesBandeja token={token} />
        </div>
      </header>

      {/* Contenido */}
      <main className="max-w-7xl mx-auto px-4 py-8">
        {children}
      </main>
    </div>
  );
};
```

---

## ?? Flujo Completo: Simulación

```javascript
// Simular flujo de notificaciones

const simularFlujo = async (token) => {
  // 1. Obtener notificaciones activas
  console.log('?? Buscando notificaciones activas...');
  const res = await fetch('/api/notificaciones/activas', {
    headers: { 'Authorization': `Bearer ${token}` }
  });
  const data = await res.json();

  console.log(`? Encontradas ${data.unreadCount} notificaciones`);
  data.notificaciones.forEach(n => {
    console.log(`  - ${n.titulo} (${n.segundosRestantes}s)`);
  });

  // 2. Usuario lee una notificación
  if (data.notificaciones.length > 0) {
    const primeraId = data.notificaciones[0].id;
    console.log(`?? Leyendo notificación ${primeraId}...`);
    
    const leidaRes = await fetch(
      `/api/notificaciones/${primeraId}/marcar-leida`,
      { method: 'POST', headers: { 'Authorization': `Bearer ${token}` } }
    );
    const leidaData = await leidaRes.json();
  
    console.log(`? Contador actualizado: ${leidaData.unreadCountActivas}`);
  }

  // 3. Esperar 20 segundos y verificar
  console.log('? Esperando 20 segundos...');
  await new Promise(r => setTimeout(r, 20000));
  
  const expiradasRes = await fetch('/api/notificaciones/activas', {
    headers: { 'Authorization': `Bearer ${token}` }
  });
  const expiradasData = await expiradasRes.json();
  
  console.log(`?? Notificaciones activas después de 20s: ${expiradasData.count}`);
};
```

---

## ?? Casos de Uso Avanzados

### Sonido en Notificación Nueva

```jsx
const reproducirSonido = () => {
  const audio = new Audio('/sounds/notification.mp3');
  audio.play().catch(e => console.log('Sonido bloqueado'));
};

useEffect(() => {
  if (notificacionesNuevas) {
    reproducirSonido();
  }
}, [notificacionesNuevas]);
```

---

### Notificación del SO (Web Notifications API)

```jsx
const mostrarNotificacionOS = (noti) => {
  if ('Notification' in window && Notification.permission === 'granted') {
    new Notification(noti.titulo, {
      body: noti.mensaje,
      icon: '/logo.png',
      tag: `notif-${noti.id}`
    });
  }
};
```

---

## ? Checklist de Implementación

- [ ] Crear hook `useNotificaciones`
- [ ] Crear componente `NotificacionesBandeja`
- [ ] Crear componente `NotificacionItem`
- [ ] Importar iconos (lucide-react)
- [ ] Configurar animaciones CSS
- [ ] Integrar en Layout principal
- [ ] Probar conexión con API
- [ ] Probar auto-dismiss (20 seg)
- [ ] Probar contador dinámico
- [ ] Agregar sonido (opcional)
- [ ] Probar en mobile

---

## ?? Debugging

```javascript
// Console.log helpers

const log = {
  notif: (msg, noti) => console.log(`[NOTIF] ${msg}`, noti),
  contador: (count) => console.log(`[CONTADOR] ${count}`),
  tiempo: (seg) => console.log(`[TIEMPO] ${seg}s restantes`),
  error: (err) => console.error(`[ERROR]`, err)
};

// Uso
log.notif('Nueva notificación', notificacion);
log.contador(5);
log.tiempo(15);
```

---

**Generado**: 2025-01-20  
**Status**: ? **LISTO PARA IMPLEMENTAR EN REACT**

