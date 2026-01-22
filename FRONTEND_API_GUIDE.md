# ?? API DE PRÉSTAMOS MÉNDEZ - GUÍA COMPLETA

## ?? Configuración
```
API URL: https://localhost:7280
Swagger: https://localhost:7280/swagger
```

---

## ?? SOLUCIÓN: "No hay productos"

Si el frontend muestra "0 productos" o "No hay productos":

### Paso 1: Reiniciar el Backend
```bash
# Detener el servidor actual (Ctrl+C) y ejecutar:
cd ProyectoFinalG1
dotnet run
```

### Paso 2: Inicializar Productos
Abrir en el navegador:
```
https://localhost:7280/api/productos/inicializar
```

### Paso 3: Verificar
```
https://localhost:7280/api/productos
```

---

## ?? ENDPOINTS DE PRODUCTOS

### Obtener Productos (Público)
```
GET https://localhost:7280/api/productos
```

**Respuesta:**
```json
{
  "success": true,
  "total": 4,
  "mensaje": "Productos disponibles",
  "productos": [
    {
    "id": 1,
      "nombre": "Préstamo Rápido RD$ 1,000",
      "monto": 1000.00,
      "montoFormateado": "RD$ 1,000.00",
      "tipoPago": "Diario",
  "cuotas": 10,
      "valorCuota": 110.00,
      "valorCuotaFormateado": "RD$ 110.00",
      "tasaInteres": 10.00,
      "tasaInteresFormateada": "10.00%",
      "gananciaTotal": 100.00,
      "totalAPagar": 1100.00,
      "esActivo": true,
      "esProductoBase": true
    }
  ]
}
```

### Obtener Como Lista (Array)
```
GET https://localhost:7280/api/productos/lista
```
Devuelve un array directamente (sin wrapper).

### Todos los Productos (SuperAdmin)
```
GET https://localhost:7280/api/productos/todos
```

### Inicializar Productos
```
GET https://localhost:7280/api/productos/inicializar
```

---

## ?? LOS 4 PRODUCTOS FIJOS

| ID | Monto | Tipo | Cuotas | Tasa | Cuota | Total |
|----|-------|------|--------|------|-------|-------|
| 1 | RD$ 1,000 | Diario | 10 | 10% | RD$ 110 | RD$ 1,100 |
| 2 | RD$ 3,000 | Semanal | 6 | 12% | RD$ 560 | RD$ 3,360 |
| 3 | RD$ 5,000 | Quincenal | 4 | 15% | RD$ 1,437.50 | RD$ 5,750 |
| 4 | RD$ 20,000 | Mensual | 6 | 18% | RD$ 3,933.33 | RD$ 23,600 |

---

## ??? CÓDIGO REACT

### Hook para Productos
```javascript
import { useState, useEffect } from 'react';

const API_URL = 'https://localhost:7280/api';

export function useProductos() {
  const [productos, setProductos] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

useEffect(() => {
    const cargar = async () => {
      try {
        // Inicializar primero
   await fetch(`${API_URL}/productos/inicializar`);
        
        // Obtener productos
        const res = await fetch(`${API_URL}/productos`);
     const data = await res.json();
        
        if (data.success && data.productos) {
          setProductos(data.productos);
     } else if (Array.isArray(data)) {
          setProductos(data);
        } else {
setError('No hay productos');
        }
      } catch (err) {
        setError('Error de conexión');
console.error(err);
      } finally {
     setLoading(false);
      }
    };
    cargar();
  }, []);

  return { productos, loading, error };
}
```

### Servicio de Productos
```javascript
// src/services/productosService.js
const API_URL = 'https://localhost:7280/api';

export const productosService = {
  // Obtener todos
  getAll: async () => {
    const res = await fetch(`${API_URL}/productos`);
    const data = await res.json();
    return data.productos || data || [];
  },

  // Inicializar
  inicializar: async () => {
    const res = await fetch(`${API_URL}/productos/inicializar`);
    return res.json();
  },

  // Obtener por ID
  getById: async (id) => {
    const res = await fetch(`${API_URL}/productos/${id}/detalle`);
 return res.json();
  },

  // Todos (SuperAdmin)
  getTodos: async (token) => {
    const res = await fetch(`${API_URL}/productos/todos`, {
      headers: { 'Authorization': `Bearer ${token}` }
    });
    return res.json();
  }
};
```

### Componente Lista de Productos
```jsx
import { useProductos } from '../hooks/useProductos';

export function ProductosList({ onSelect }) {
  const { productos, loading, error } = useProductos();

  if (loading) return <div>Cargando...</div>;
  if (error) return <div className="text-red-500">{error}</div>;
  if (!productos.length) return <div>No hay productos</div>;

  return (
    <div className="grid grid-cols-2 gap-4">
      {productos.map(p => (
        <div 
          key={p.id}
    className="border p-4 rounded cursor-pointer hover:shadow-lg"
     onClick={() => onSelect(p)}
        >
          <h3 className="font-bold">{p.nombre}</h3>
          <p className="text-2xl text-green-600">{p.montoFormateado}</p>
<p className="text-sm">{p.cuotas} cuotas de {p.valorCuotaFormateado}</p>
  <p className="text-sm">Tasa: {p.tasaInteresFormateada}</p>
        </div>
      ))}
    </div>
  );
}
```

---

## ?? TODOS LOS ENDPOINTS

### Públicos
| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/productos` | Lista productos |
| GET | `/api/productos/lista` | Lista como array |
| GET | `/api/productos/inicializar` | Crear productos |
| GET | `/api/productos/{id}/detalle` | Detalle |
| POST | `/api/auth/login` | Login |
| POST | `/api/auth/register` | Registro |

### Cliente (Token requerido)
| Método | Endpoint | Descripción |
|--------|----------|-------------|
| POST | `/api/prestamos/solicitar-fijo` | Solicitar préstamo |
| GET | `/api/prestamos/mis-prestamos` | Mis préstamos |
| GET | `/api/cuotas/prestamo/{id}` | Cuotas |
| POST | `/api/cuotas/{id}/pagar` | Pagar cuota |
| GET | `/api/carteras/mi-cartera` | Mi cartera |

### SuperAdmin
| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/productos/todos` | Todos los productos |
| PUT | `/api/productos/{id}/tasa` | Modificar tasa |
| PUT | `/api/productos/{id}/estado` | Activar/Desactivar |

---

## ?? NOTAS

1. **Los productos se crean automáticamente** al iniciar la API
2. **CORS**: Permitido desde `localhost:3000` y `localhost:5173`
3. **Archivos**: Máximo 5MB (Cédula: JPEG/PNG, Comprobante: PDF)
4. **Mora**: 5% por cuota vencida
5. **Préstamos**: Un cliente solo puede tener 1 préstamo activo

---

## ?? URLs

| Servicio | URL |
|----------|-----|
| API | https://localhost:7280 |
| Swagger | https://localhost:7280/swagger |
| Frontend | http://localhost:3000 |
