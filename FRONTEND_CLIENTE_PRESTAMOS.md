# ?? GUÍA FRONTEND - FLUJO DE PRÉSTAMOS PARA CLIENTES

## ?? Flujo del Sistema

```
Cliente              Analista         SuperAdmin           Cliente
   ? ?  ?         ?
   ? Solicita      ?            ?            ?
   ? préstamo ???????????          ?     ?
   ?       ? Aprueba/            ?   ?
   ?               ? Rechaza ??????????????              ?
   ?        ?   ? Desembolsa        ?
   ?        ?         ? fondos ????????????
   ?          ?   ?        ? Paga
   ?     ?   ?        ? cuotas
   ?????????????????????????????????????????????????????????????????
```

---

## ?? PASO 1: MOSTRAR PRODUCTOS DISPONIBLES AL CLIENTE

### Endpoints para Obtener Productos

| Endpoint | Método | Respuesta | Uso |
|----------|--------|-----------|-----|
| `/api/productos/disponibles` | GET | Array directo | ? Recomendado |
| `/api/productos/cliente` | GET | `{ success, data, productos }` | Alternativo |
| `/api/productos/lista` | GET | Array directo | Compatible |
| `/api/productos` | GET | `{ success, productos }` | Estándar |

### Ejemplo de Respuesta `/api/productos/disponibles`

```json
[
  {
    "id": 13,
    "nombre": "Préstamo Rápido RD$ 1,000",
    "descripcion": "Préstamo de RD$ 1,000.00 con pagos diarios.",
    "monto": 1000.00,
    "montoFormateado": "RD$ 1,000.00",
    "tipoPago": "Diario",
  "periodicidadDias": 1,
    "cuotas": 10,
    "valorCuota": 110.00,
    "valorCuotaFormateado": "RD$ 110.00",
    "tasaInteres": 10.00,
    "tasaInteresFormateada": "10%",
    "tasaMora": 0.05,
    "tasaMoraFormateada": "5%",
    "gananciaTotal": 100.00,
    "totalAPagar": 1100.00,
    "totalAPagarFormateado": "RD$ 1,100.00",
    "esProductoBase": true
  },
  {
    "id": 14,
    "nombre": "Préstamo Semanal RD$ 3,000",
 "monto": 3000.00,
    "tipoPago": "Semanal",
    "periodicidadDias": 7,
 "cuotas": 6,
  ...
  }
]
```

### Código React para Cargar Productos

```typescript
// services/productosService.ts
import axios from 'axios';

const API_URL = 'https://localhost:7280';

export interface Producto {
  id: number;
  nombre: string;
  descripcion: string;
  monto: number;
  montoFormateado: string;
  tipoPago: 'Diario' | 'Semanal' | 'Quincenal' | 'Mensual';
  periodicidadDias: number;
  cuotas: number;
  valorCuota: number;
  valorCuotaFormateado: string;
  tasaInteres: number;
  tasaInteresFormateada: string;
  tasaMora: number;
  tasaMoraFormateada: string;
  gananciaTotal: number;
  totalAPagar: number;
  totalAPagarFormateado: string;
  esProductoBase: boolean;
}

export const productosService = {
  // Obtener productos disponibles para el cliente
  getDisponibles: async (): Promise<Producto[]> => {
    const response = await axios.get(`${API_URL}/api/productos/disponibles`);
    return response.data;
  },
  
  // Alternativa con formato { success, data }
getParaCliente: async () => {
    const response = await axios.get(`${API_URL}/api/productos/cliente`);
    return response.data; // { success, message, total, data, productos }
  },
  
  // Obtener detalle de un producto
  getDetalle: async (id: number) => {
    const response = await axios.get(`${API_URL}/api/productos/${id}/detalle`);
  return response.data;
  }
};
```

### Hook personalizado

```typescript
// hooks/useProductos.ts
import { useState, useEffect } from 'react';
import { productosService, Producto } from '../services/productosService';

export const useProductos = () => {
  const [productos, setProductos] = useState<Producto[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const cargarProductos = async () => {
    try {
  setLoading(true);
      setError(null);
   const data = await productosService.getDisponibles();
      setProductos(data);
    } catch (err: any) {
   setError(err.message || 'Error cargando productos');
      setProductos([]);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    cargarProductos();
  }, []);

  return { productos, loading, error, recargar: cargarProductos };
};
```

### Componente de Selección de Producto

```tsx
// components/SolicitudPrestamo/ProductoSelector.tsx
import React from 'react';
import { useProductos } from '../../hooks/useProductos';

interface Props {
  onSeleccionar: (productoId: number) => void;
}

export const ProductoSelector: React.FC<Props> = ({ onSeleccionar }) => {
  const { productos, loading, error, recargar } = useProductos();

  if (loading) {
    return (
      <div className="flex justify-center items-center p-8">
        <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-green-600"></div>
        <span className="ml-2">Cargando productos...</span>
      </div>
    );
  }

  if (error || productos.length === 0) {
    return (
      <div className="bg-yellow-50 border border-yellow-200 rounded-lg p-6 text-center">
        <div className="text-yellow-600 text-4xl mb-4">??</div>
        <h3 className="text-lg font-semibold text-gray-800">
          No hay productos disponibles
        </h3>
        <p className="text-gray-600 mt-2">
          Actualmente no hay productos de préstamo activos. 
      Por favor, contacta con un administrador o intenta recargar.
        </p>
   <button
          onClick={recargar}
          className="mt-4 px-4 py-2 bg-yellow-600 text-white rounded hover:bg-yellow-700"
        >
          ?? Recargar Productos
        </button>
   </div>
    );
  }

  return (
    <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
      {productos.map((producto) => (
    <div
          key={producto.id}
      className="border rounded-lg p-4 hover:border-green-500 hover:shadow-lg cursor-pointer transition-all"
          onClick={() => onSeleccionar(producto.id)}
        >
          <div className="flex justify-between items-start mb-2">
      <h3 className="font-bold text-lg">{producto.nombre}</h3>
      <span className="bg-green-100 text-green-800 text-xs px-2 py-1 rounded">
              {producto.tipoPago}
  </span>
          </div>
          
          <p className="text-gray-600 text-sm mb-3">{producto.descripcion}</p>
          
          <div className="grid grid-cols-2 gap-2 text-sm">
     <div>
              <span className="text-gray-500">Monto:</span>
           <span className="font-semibold ml-1">{producto.montoFormateado}</span>
            </div>
            <div>
        <span className="text-gray-500">Cuotas:</span>
              <span className="font-semibold ml-1">{producto.cuotas}</span>
    </div>
        <div>
      <span className="text-gray-500">Valor Cuota:</span>
              <span className="font-semibold ml-1">{producto.valorCuotaFormateado}</span>
       </div>
     <div>
              <span className="text-gray-500">Interés:</span>
      <span className="font-semibold ml-1 text-green-600">{producto.tasaInteresFormateada}</span>
            </div>
 </div>
          
   <div className="mt-3 pt-3 border-t">
            <div className="flex justify-between">
     <span className="text-gray-600">Total a pagar:</span>
        <span className="font-bold text-lg text-green-600">
{producto.totalAPagarFormateado}
     </span>
            </div>
      </div>
        </div>
      ))}
    </div>
  );
};
```

---

## ?? PASO 2: SOLICITAR PRÉSTAMO

### Endpoint para Solicitar

```
POST /api/prestamos/solicitar
Authorization: Bearer {token}
Content-Type: application/json
```

### Request Body

```json
{
  "productoPrestamoId": 13,
  "montoSolicitado": 1000.00,
  "ingresoMensual": 25000.00,
  "proposito": "Gastos personales"
}
```

### Respuesta Exitosa

```json
{
  "success": true,
  "message": "Solicitud de préstamo creada exitosamente",
  "prestamo": {
    "id": 45,
    "estado": "Pendiente",
    "montoSolicitado": 1000.00,
    "fechaSolicitud": "2026-01-09T15:30:00Z"
  }
}
```

### Código React

```typescript
// services/prestamosService.ts
export interface SolicitudPrestamoDto {
  productoPrestamoId: number;
  montoSolicitado: number;
  ingresoMensual: number;
  proposito?: string;
}

export const prestamosService = {
  solicitar: async (data: SolicitudPrestamoDto, token: string) => {
const response = await axios.post(
      `${API_URL}/api/prestamos/solicitar`,
      data,
      {
      headers: { Authorization: `Bearer ${token}` }
      }
    );
    return response.data;
  },
  
  // Ver mis préstamos
  getMisPrestamos: async (token: string) => {
    const response = await axios.get(
    `${API_URL}/api/prestamos/mis-prestamos`,
      {
        headers: { Authorization: `Bearer ${token}` }
      }
    );
    return response.data;
  }
};
```

---

## ?? PASO 3: ESTADOS DE PRÉSTAMO

| Estado | Descripción | Siguiente Paso |
|--------|-------------|----------------|
| `Pendiente` | Esperando revisión del analista | Analista aprueba/rechaza |
| `Aprobado` | Aprobado, esperando desembolso | SuperAdmin desembolsa |
| `Desembolsado` | Fondos entregados, préstamo activo | Cliente paga cuotas |
| `Activo` | Préstamo en curso con cuotas pendientes | Cliente paga cuotas |
| `Rechazado` | Solicitud rechazada | - |
| `Saldado` | Todas las cuotas pagadas | - |

---

## ?? PASO 4: PAGAR CUOTAS

### Obtener Cuotas Pendientes

```
GET /api/prestamos/{prestamoId}/cuotas
Authorization: Bearer {token}
```

### Pagar Cuota

```
POST /api/cuotas/{cuotaId}/pagar
Authorization: Bearer {token}
Content-Type: application/json

{
  "montoPagado": 110.00,
  "metodoPago": "Transferencia",
  "referenciaPago": "REF123456"
}
```

---

## ?? CONFIGURACIÓN DEL FRONTEND

### Variables de Entorno

```env
REACT_APP_API_URL=https://localhost:7280
```

### Axios Interceptor

```typescript
// api/axiosConfig.ts
import axios from 'axios';

const api = axios.create({
  baseURL: process.env.REACT_APP_API_URL || 'https://localhost:7280'
});

api.interceptors.request.use((config) => {
  const token = localStorage.getItem('token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
 localStorage.removeItem('token');
      window.location.href = '/login';
    }
    return Promise.reject(error);
  }
);

export default api;
```

---

## ?? PRODUCTOS DISPONIBLES (DATOS ACTUALES)

| ID | Nombre | Monto | Tipo | Cuotas | Interés | Valor Cuota |
|----|--------|-------|------|--------|---------|-------------|
| 13 | Préstamo Rápido | RD$ 1,000 | Diario | 10 | 10% | RD$ 110.00 |
| 14 | Préstamo Semanal | RD$ 3,000 | Semanal | 6 | 12% | RD$ 560.00 |
| 15 | Préstamo Quincenal | RD$ 5,000 | Quincenal | 4 | 15% | RD$ 1,437.50 |
| 16 | Préstamo Mensual | RD$ 20,000 | Mensual | 6 | 18% | RD$ 3,933.33 |

---

## ?? MANEJO DE ERRORES

### Respuestas de Error del Backend

```json
{
  "success": false,
  "message": "Ya tiene un préstamo activo o pendiente",
  "codigo": "PRESTAMO_ACTIVO_EXISTENTE"
}
```

### Códigos de Error Comunes

| Código | Mensaje | Acción Frontend |
|--------|---------|-----------------|
| 400 | Datos inválidos | Mostrar errores de validación |
| 401 | No autorizado | Redirigir a login |
| 403 | Sin permisos | Mostrar mensaje de acceso denegado |
| 404 | Producto no encontrado | Recargar productos |
| 500 | Error del servidor | Mostrar mensaje genérico |

---

## ?? TESTING

Para probar los endpoints:

```bash
# Obtener productos disponibles
curl -k https://localhost:7280/api/productos/disponibles

# Obtener productos (formato alternativo)
curl -k https://localhost:7280/api/productos/cliente
```

---

**Última actualización:** 2026-01-09
