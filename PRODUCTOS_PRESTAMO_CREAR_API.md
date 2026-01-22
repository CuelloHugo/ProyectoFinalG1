# CREAR PRODUCTOS DE PRÉSTAMO - API GUIDE

## Endpoints para Crear Producto

### POST /api/productos-prestamo
### POST /api/productos
### POST /api/productos-prestamo/crear
### POST /api/productos/crear

> **Nota:** Todos los endpoints son equivalentes. Usar cualquiera de ellos.

---

## Autenticación Requerida

```
Authorization: Bearer {token_jwt}
```

### Roles Permitidos:
- `SuperAdmin`
- `Administrador`

---

## Request Body (JSON)

```json
{
  "nombre": "Préstamo Mensual",
  "descripcion": "Producto de préstamo con pagos mensuales",
  "tipoPago": "Mensual",
  "monto": 10000,
  "cuotas": 10,
  "tasaInteres": 12,
  "tasaMora": 5
}
```

### Campos del Request:

| Campo | Tipo | Requerido | Descripción |
|-------|------|-----------|-------------|
| `nombre` | string | ? | Nombre del producto (max 100 caracteres) |
| `descripcion` | string | ? | Descripción del producto |
| `tipoPago` | string | ? | Periodicidad: `Diario`, `Semanal`, `Quincenal`, `Mensual` |
| `monto` | decimal | ? | Monto del préstamo (mínimo 100) |
| `cuotas` | int | ? | Número de cuotas (1-365) |
| `tasaInteres` | decimal | ? | Tasa de interés (0-100%) |
| `tasaMora` | decimal | ? | Tasa de mora (default: 5 = 5%) |

### Alias de Campos (Compatibilidad):
- `numeroCuotas` ? alias para `cuotas`
- `periodicidad` ? alias para `tipoPago`

---

## Response Exitoso (200 OK)

```json
{
  "success": true,
  "message": "Producto 'Préstamo Mensual' creado correctamente.",
  "producto": {
    "id": 5,
    "nombre": "Préstamo Mensual",
    "descripcion": "Producto de préstamo con pagos mensuales",
    "monto": 10000.00,
    "montoFormateado": "RD$ 10,000.00",
    "tipoPago": "Mensual",
    "periodicidadDias": 30,
    "cuotas": 10,
    "tasaInteres": 12.00,
    "tasaInteresFormateada": "12.00%",
    "tasaMora": 0.05,
    "tasaMoraPorcentaje": "5%",
    "gananciaTotal": 1200.00,
    "gananciaTotalFormateada": "RD$ 1,200.00",
    "valorCuota": 1120.00,
    "valorCuotaFormateado": "RD$ 1,120.00",
    "totalAPagar": 11200.00,
    "totalAPagarFormateado": "RD$ 11,200.00",
    "esActivo": true,
    "esProductoBase": false
  }
}
```

---

## ELIMINACIÓN DE PRODUCTOS

### DELETE /api/productos-prestamo/{id}
### DELETE /api/productos/{id}

**Rol requerido:** `SuperAdmin`

### Comportamiento:

| Condición | Acción | Estado Final |
|-----------|--------|--------------|
| Producto base (EsProductoBase=true) | ? No se puede eliminar | Error 400 |
| Con préstamos asociados | Desactivación lógica | `INACTIVO` |
| Sin préstamos asociados | Eliminación física | `ELIMINADO` |

### Response - Producto con préstamos (desactivado):
```json
{
  "success": true,
  "productoId": 5,
  "nombre": "Préstamo Fácil",
  "estado": "INACTIVO",
  "eliminadoFisicamente": false,
  "message": "El producto 'Préstamo Fácil' tiene préstamos asociados y fue desactivado para preservar la integridad de los datos históricos.",
  "accion": "desactivado",
  "nota": "El producto ya no aparecerá para nuevos préstamos, pero se mantiene para consultas históricas."
}
```

### Response - Producto sin préstamos (eliminado):
```json
{
  "success": true,
  "productoId": 8,
  "nombre": "Producto Test",
  "estado": "ELIMINADO",
  "eliminadoFisicamente": true,
  "message": "Producto 'Producto Test' eliminado correctamente.",
  "accion": "eliminado"
}
```

### Response - Producto base (error):
```json
{
  "success": false,
  "productoId": 1,
  "nombre": "Préstamo Rápido RD$ 1,000",
  "message": "El producto 'Préstamo Rápido RD$ 1,000' es un producto base del sistema y no puede ser eliminado.",
  "alternativa": "Use PUT /api/productos/{id}/estado para desactivar el producto.",
  "accionSugerida": "desactivar"
}
```

---

## Posibles Errores

### 401 Unauthorized
```json
{
  "success": false,
  "message": "Usuario no autenticado."
}
```

### 400 Bad Request - Validación
```json
{
  "success": false,
  "message": "El nombre del producto es requerido."
}
```

### 403 Forbidden (Rol incorrecto)
```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.4",
  "title": "Forbidden",
  "status": 403
}
```

### 404 Not Found
```json
{
  "success": false,
  "message": "Producto no encontrado.",
  "productoId": 999
}
```

---

## Ejemplo con Axios (React)

### Crear Producto:
```javascript
const crearProducto = async (productoData) => {
  const token = localStorage.getItem('token');
  
  const response = await axios.post(
    '/api/productos-prestamo',
    {
      nombre: productoData.nombre,
      descripcion: productoData.descripcion || '',
      tipoPago: productoData.tipoPago,
      monto: parseFloat(productoData.monto),
      cuotas: parseInt(productoData.cuotas),
      tasaInteres: parseFloat(productoData.tasaInteres),
      tasaMora: parseFloat(productoData.tasaMora) || 5
    },
  {
      headers: {
        'Content-Type': 'application/json',
  'Authorization': `Bearer ${token}`
  }
    }
  );
  
  return response.data;
};
```

### Eliminar Producto:
```javascript
const eliminarProducto = async (productoId) => {
  const token = localStorage.getItem('token');
  
  const response = await axios.delete(
    `/api/productos-prestamo/${productoId}`,
    {
      headers: {
        'Authorization': `Bearer ${token}`
      }
}
  );
  
  if (response.data.success) {
    if (response.data.eliminadoFisicamente) {
      console.log('Producto eliminado completamente');
    } else {
      console.log('Producto desactivado (tenía préstamos)');
    }
  }
  
  return response.data;
};
```

---

## Periodicidades y Cálculos

| TipoPago | Periodicidad (días) | Ejemplo |
|----------|---------------------|---------|
| Diario | 1 | Cuotas cada día |
| Semanal | 7 | Cuotas cada 7 días |
| Quincenal | 15 | Cuotas cada 15 días |
| Mensual | 30 | Cuotas cada 30 días |

### Cálculos Automáticos:
```
GananciaTotal = Monto × (TasaInteres / 100)
ValorCuota = (Monto + GananciaTotal) / Cuotas
TotalAPagar = Monto + GananciaTotal
```

---

## RESUMEN DE CAMBIOS APLICADOS

### ? Corrección Error 405 (POST)
- Añadidas múltiples rutas alternativas
- Rol `Administrador` añadido además de `SuperAdmin`
- Validaciones mejoradas

### ? Corrección Timeout en Eliminación (DELETE)
- Usa `AnyAsync` para verificar préstamos (consulta eficiente)
- Evita cargar colecciones completas
- Logging detallado para debugging

### ? Eliminación Lógica
- Productos con préstamos ? se desactivan (EsActivo = false)
- Productos sin préstamos ? eliminación física segura
- Productos base ? protegidos contra eliminación

### ? Auditoría
- Cada desactivación por eliminación queda registrada
- Descripción clara del motivo
