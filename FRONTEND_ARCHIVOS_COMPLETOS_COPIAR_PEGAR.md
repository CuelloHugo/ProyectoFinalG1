# ?? ARCHIVOS FRONTEND COMPLETOS - COPIAR Y PEGAR

**Status**: ? **LISTO PARA COPIAR DIRECTAMENTE**

---

## ?? ESTRUCTURA DE CARPETAS

```
src/
?? hooks/
?  ?? useNotificaciones.js       ? COPIAR ABAJO
?? components/
?  ?? NotificacionesBandeja.jsx  ? COPIAR ABAJO
?  ?? NotificacionItem.jsx       ? COPIAR ABAJO
?? styles/
?  ?? notificaciones.css      ? COPIAR ABAJO
?? pages/
   ?? Layout.jsx            ? REFERENCIA
```

---

## 1?? ARCHIVO: `src/hooks/useNotificaciones.js`

```javascript
import { useState, useEffect, useCallback } from 'react';

/**
 * Hook personalizado para gestionar notificaciones con auto-dismiss
 * 
 * @param {string} token - Token de autenticación JWT
 * @returns {Object} { notificaciones, contador, marcarLeida }
 */
export const useNotificaciones = (token) => {
  const [notificaciones, setNotificaciones] = useState([]);
  const [contador, setContador] = useState(0);
  const [cargando, setCargando] = useState(false);
  const [error, setError] = useState(null);

  // Obtener notificaciones activas (< 20 segundos)
  const obtenerActivas = useCallback(async () => {
    if (!token) return;
    
    try {
      setCargando(true);
      const res = await fetch('/api/notificaciones/activas', {
        headers: { 
       'Authorization': `Bearer ${token}`,
          'Content-Type': 'application/json'
        }
      });
      
      const data = await res.json();
      
      if (data.success) {
        setNotificaciones(data.notificaciones || []);
setContador(data.unreadCount || 0);
        setError(null);
  } else {
        setError(data.message || 'Error obteniendo notificaciones');
      }
    } catch (err) {
      console.error('Error obteniendo notificaciones:', err);
      setError(err.message);
    } finally {
      setCargando(false);
    }
  }, [token]);

  // Marcar como leída
  const marcarLeida = useCallback(async (notificacionId) => {
    if (!token) return;
    
    try {
 const res = await fetch(
  `/api/notificaciones/${notificacionId}/marcar-leida`,
     { 
       method: 'POST', 
          headers: { 
            'Authorization': `Bearer ${token}`,
            'Content-Type': 'application/json'
          }
        }
      );
      
      const data = await res.json();
      
      if (data.success) {
   // Actualizar contador automáticamente
        setContador(data.unreadCountActivas || 0);

        // Remover de lista
        setNotificaciones(prev => 
prev.filter(n => n.id !== notificacionId)
        );
 
        console.log('? Notificación marcada como leída');
    } else {
        console.error('Error marcando leída:', data.message);
      }
    } catch (err) {
      console.error('Error marcando notificación leída:', err);
    }
  }, [token]);

// Obtener todas las notificaciones (sin filtro de tiempo)
  const obtenerTodas = useCallback(async () => {
    if (!token) return;
    
  try {
      const res = await fetch('/api/notificaciones/todas', {
    headers: { 
          'Authorization': `Bearer ${token}`,
          'Content-Type': 'application/json'
   }
      });
      
      const data = await res.json();
      return data.notificaciones || [];
    } catch (err) {
      console.error('Error obteniendo todas las notificaciones:', err);
      return [];
    }
  }, [token]);

  // Actualizar cada 2 segundos
  useEffect(() => {
    if (!token) return;
    
    // Obtener al montar
    obtenerActivas();
    
    // Actualizar periódicamente
    const interval = setInterval(obtenerActivas, 2000);
    
    return () => clearInterval(interval);
  }, [obtenerActivas, token]);

  return { 
  notificaciones, 
    contador, 
    marcarLeida,
    obtenerTodas,
    cargando,
    error
  };
};
```

---

## 2?? ARCHIVO: `src/components/NotificacionesBandeja.jsx`

```jsx
import { useState } from 'react';
import { useNotificaciones } from '../hooks/useNotificaciones';
import { Bell, X } from 'lucide-react';
import { NotificacionItem } from './NotificacionItem';
import '../styles/notificaciones.css';

/**
 * Componente de bandeja de notificaciones
 * Muestra notificaciones activas (< 20 segundos) con auto-dismiss
 */
export const NotificacionesBandeja = ({ token }) => {
const { notificaciones, contador, marcarLeida, error } = useNotificaciones(token);
  const [mostrar, setMostrar] = useState(false);

  /**
   * Obtiene las clases de Tailwind según el color indicador
   */
  const getColorClase = (color) => {
    const colores = {
      'success': 'bg-green-50 border-l-4 border-green-400',
      'info': 'bg-blue-50 border-l-4 border-blue-400',
      'warning': 'bg-yellow-50 border-l-4 border-yellow-400',
  'danger': 'bg-red-50 border-l-4 border-red-400'
    };
    return colores[color] || colores.info;
  };

  return (
    <div className="relative">
      {/* Botón: Ícono con badge */}
      <button
        onClick={() => setMostrar(!mostrar)}
      className="relative p-2 text-gray-600 hover:text-gray-900 
  transition-colors duration-200 rounded-lg hover:bg-gray-100"
        title="Notificaciones"
     aria-label="Abrir notificaciones"
      >
        <Bell size={24} className="stroke-current" />
        
        {/* Badge del contador */}
        {contador > 0 && (
          <span className="absolute -top-1 -right-1 bg-red-500 text-white 
        text-xs font-bold rounded-full h-6 w-6 
    flex items-center justify-center animate-pulse
   shadow-lg">
   {contador > 99 ? '99+' : contador}
   </span>
        )}
 </button>

      {/* Panel desplegable de notificaciones */}
      {mostrar && (
        <div className="absolute right-0 mt-2 w-96 bg-white rounded-lg 
             shadow-2xl border border-gray-200 z-50 
         max-h-96 overflow-y-auto notificaciones-panel">
          
          {/* Encabezado */}
       <div className="sticky top-0 bg-gradient-to-r from-gray-50 to-gray-100 
           border-b border-gray-200 p-4 flex justify-between items-center">
            <div>
              <h3 className="font-bold text-lg text-gray-900">
       Notificaciones 
       {contador > 0 && (
                  <span className="ml-2 text-sm font-normal text-gray-600">
               ({contador})
      </span>
 )}
       </h3>
       <p className="text-xs text-gray-500 mt-1">
          Expiran automáticamente en 20 segundos
           </p>
    </div>

          {/* Botón cerrar */}
    <button
       onClick={() => setMostrar(false)}
   className="p-1 hover:bg-gray-200 rounded transition-colors"
        aria-label="Cerrar notificaciones"
     >
            <X size={20} className="text-gray-500" />
            </button>
    </div>

  {/* Contenido */}
          {error && (
 <div className="bg-red-50 border-l-4 border-red-400 p-4 text-red-800 text-sm">
         ?? {error}
   </div>
          )}

          {notificaciones.length === 0 ? (
            <div className="p-8 text-center text-gray-500">
              <div className="text-4xl mb-2">?</div>
   <p className="font-medium">No hay notificaciones activas</p>
       <small className="text-xs mt-2 block text-gray-400">
         Las notificaciones expiran después de 20 segundos
              </small>
            </div>
       ) : (
         <div className="divide-y divide-gray-100">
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

## 3?? ARCHIVO: `src/components/NotificacionItem.jsx`

```jsx
import { X } from 'lucide-react';
import { useEffect, useState } from 'react';

/**
 * Componente individual de notificación
 * Incluye barra de progreso y auto-dismiss en 20 segundos
 */
export const NotificacionItem = ({ 
  notificacion, 
  onMarcarLeida, 
  colorClase 
}) => {
  const [segundos, setSegundos] = useState(notificacion.segundosRestantes);
  const [salida, setSalida] = useState(false);

  // Actualizar segundos cada 1 segundo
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
      const timeoutId = setTimeout(() => {
        setSalida(true);
      }, 500);
      return () => clearTimeout(timeoutId);
}
  }, [segundos]);

  // No renderizar si ya salió
  if (salida && segundos === 0) {
    return null;
  }

  // Calcular porcentaje de progreso
  const porcentaje = (segundos / 20) * 100;
  
  // Determinar color de urgencia
  const colorUrgencia = segundos <= 5 
    ? 'text-red-600' 
    : segundos <= 10 
    ? 'text-orange-600' 
    : 'text-gray-600';

  return (
    <div
      className={`p-4 transition-all duration-500 
       ${colorClase}
     ${salida ? 'opacity-0 scale-95' : 'opacity-100 scale-100'}
        hover:bg-opacity-75 cursor-pointer`}
    >
      {/* Contenido principal */}
  <div className="flex justify-between items-start gap-3 mb-2">
        <div className="flex-1">
          <h4 className="font-semibold text-gray-900 text-sm">
            {notificacion.titulo}
          </h4>
<p className="text-xs text-gray-700 mt-1 leading-relaxed">
            {notificacion.mensaje}
      </p>
        </div>
        
        {/* Botón marcar como leída / cerrar */}
        <button
   onClick={() => onMarcarLeida(notificacion.id)}
     className="flex-shrink-0 p-1.5 hover:bg-black/10 rounded 
      transition-colors duration-200"
          title="Marcar como leída"
          aria-label="Cerrar notificación"
        >
       <X size={16} className="text-gray-600" />
    </button>
  </div>

      {/* Barra de progreso */}
   <div className="mt-3 mb-2 h-1.5 bg-black/10 rounded-full overflow-hidden">
        <div
          className="h-full bg-gradient-to-r from-blue-400 to-blue-600 
        transition-all duration-500 rounded-full"
  style={{ width: `${porcentaje}%` }}
        />
      </div>

      {/* Pie: Tipo y contador */}
      <div className="mt-2 flex justify-between items-center px-0.5">
        <small className="text-xs font-medium text-gray-600 uppercase">
     {notificacion.tipo}
     </small>
        <small className={`font-mono font-bold text-xs ${colorUrgencia} 
         ${segundos <= 5 ? 'animate-pulse' : ''}`}>
 {segundos}s
    </small>
      </div>

      {/* Indicador visual de estado leída */}
      {notificacion.leida && (
        <div className="mt-2 text-xs text-gray-500 text-center">
          ? Marcada como leída
        </div>
      )}
  </div>
  );
};
```

---

## 4?? ARCHIVO: `src/styles/notificaciones.css`

```css
/* Animaciones para notificaciones */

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

@keyframes fadeOut {
  from {
    opacity: 1;
    transform: scale(1);
  }
  to {
    opacity: 0;
    transform: scale(0.95);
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

/* Clases de notificaciones */

.notificaciones-panel {
  animation: slideIn 0.3s cubic-bezier(0.34, 1.56, 0.64, 1);
}

.notificacion {
  animation: slideIn 0.3s ease-out;
}

.notificacion.exit {
  animation: slideOut 0.3s ease-in forwards;
}

.notificacion-desaparecer {
  animation: fadeOut 0.5s ease-out forwards;
}

.progress-bar {
  animation: progressShrink 20s linear forwards;
}

/* Estilos personalizados */

.notificacion-success {
  background: linear-gradient(135deg, #ecfdf5 0%, #f0fdf4 100%);
  border-left: 4px solid #10b981;
}

.notificacion-info {
  background: linear-gradient(135deg, #eff6ff 0%, #f0f9ff 100%);
  border-left: 4px solid #3b82f6;
}

.notificacion-warning {
  background: linear-gradient(135deg, #fffbeb 0%, #fefce8 100%);
  border-left: 4px solid #f59e0b;
}

.notificacion-danger {
  background: linear-gradient(135deg, #fef2f2 0%, #fef2f2 100%);
  border-left: 4px solid #ef4444;
}

/* Badge animado */

.badge-pulse {
  animation: pulse 2s cubic-bezier(0.4, 0, 0.6, 1) infinite;
}

@keyframes pulse {
  0%, 100% {
    opacity: 1;
  }
  50% {
    opacity: 0.5;
  }
}

/* Responsive */

@media (max-width: 768px) {
  .notificaciones-panel {
 position: fixed;
    right: 0;
    left: 0;
  width: 100%;
    max-width: none;
  border-radius: 16px 16px 0 0;
    max-height: 80vh;
  }
}
```

---

## 5?? ARCHIVO: `src/pages/Layout.jsx` (Referencia)

```jsx
import { useState, useEffect } from 'react';
import { NotificacionesBandeja } from '../components/NotificacionesBandeja';

/**
 * Layout principal de la aplicación
 * Incluye header con notificaciones
 */
export const Layout = ({ token, children, user }) => {
  const [isOpen, setIsOpen] = useState(false);

  return (
    <div className="min-h-screen bg-gray-50 flex flex-col">
      {/* Header */}
      <header className="bg-white shadow sticky top-0 z-40">
   <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-4 flex justify-between items-center">
          {/* Logo / Título */}
          <div className="flex items-center gap-3">
  <div className="w-10 h-10 bg-blue-600 rounded-lg flex items-center justify-center">
              <span className="text-white font-bold">??</span>
            </div>
       <h1 className="text-2xl font-bold text-gray-900">
         Sistema de Préstamos
            </h1>
          </div>

          {/* Derechos */}
          <div className="flex items-center gap-6">
 {/* Usuario */}
            {user && (
       <div className="text-right">
    <p className="text-sm font-medium text-gray-900">
      {user.nombre} {user.apellido}
    </p>
 <p className="text-xs text-gray-500">
    {user.rol}
       </p>
              </div>
       )}

       {/* Notificaciones */}
        <div className="border-l border-gray-200 pl-6">
          <NotificacionesBandeja token={token} />
          </div>
      </div>
        </div>
      </header>

      {/* Contenido */}
   <main className="flex-1 max-w-7xl mx-auto w-full px-4 sm:px-6 lg:px-8 py-8">
        {children}
   </main>

  {/* Footer */}
    <footer className="bg-white border-t border-gray-200 mt-auto">
        <div className="max-w-7xl mx-auto px-4 py-6 text-center text-gray-500 text-sm">
          <p>© 2025 Sistema de Gestión de Préstamos. Todos los derechos reservados.</p>
        </div>
      </footer>
    </div>
  );
};

export default Layout;
```

---

## ?? PASOS DE IMPLEMENTACIÓN

### 1. Copiar archivos a tu proyecto React

```bash
# Hook
cp useNotificaciones.js src/hooks/

# Componentes
cp NotificacionesBandeja.jsx src/components/
cp NotificacionItem.jsx src/components/

# Estilos
cp notificaciones.css src/styles/
```

### 2. Instalar dependencias (si no tienes)

```bash
npm install lucide-react
# o
yarn add lucide-react
```

### 3. Importar estilos en tu app principal

```jsx
// src/App.jsx
import './styles/notificaciones.css';
```

### 4. Usar en tu Layout

```jsx
import { Layout } from './pages/Layout';
import { NotificacionesBandeja } from './components/NotificacionesBandeja';

function App() {
  const token = localStorage.getItem('token');
  
  return (
    <Layout token={token}>
 {/* Tu contenido */}
    </Layout>
  );
}
```

---

## ? CHECKLIST DE IMPLEMENTACIÓN

- [ ] Crear carpeta `src/hooks`
- [ ] Crear carpeta `src/components`
- [ ] Crear carpeta `src/styles`
- [ ] Copiar `useNotificaciones.js` a `src/hooks/`
- [ ] Copiar `NotificacionesBandeja.jsx` a `src/components/`
- [ ] Copiar `NotificacionItem.jsx` a `src/components/`
- [ ] Copiar `notificaciones.css` a `src/styles/`
- [ ] Instalar `lucide-react` con npm
- [ ] Importar estilos en `App.jsx`
- [ ] Importar `NotificacionesBandeja` en Layout
- [ ] Pasar `token` como prop
- [ ] Probar en navegador
- [ ] Verificar auto-dismiss (20 segundos)
- [ ] Verificar contador dinámico
- [ ] Probar en dispositivos móviles

---

## ?? PRUEBAS RÁPIDAS

### Test 1: Verificar que carga
```javascript
console.log('? NotificacionesBandeja cargado');
```

### Test 2: Abrir navegador
```
http://localhost:3000
// Debería ver ícono de campana en header
```

### Test 3: Crear una notificación desde API
```bash
curl -X POST http://localhost:5000/api/notificaciones/crear \
  -H "Authorization: Bearer {token}"
```

### Test 4: Verificar auto-dismiss
```javascript
// Esperar 20 segundos
// La notificación debería desaparecer automáticamente
```

---

## ?? DEBUGGING

Abre la consola del navegador (F12) y verás logs como:

```
? Notificación marcada como leída
Error obteniendo notificaciones: ...
[NOTIF] Nueva notificación
```

---

**Generado**: 2025-01-20  
**Status**: ?? **COPIAR Y PEGAR DIRECTAMENTE**

