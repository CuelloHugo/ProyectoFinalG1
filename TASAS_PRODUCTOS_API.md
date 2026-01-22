# ?? API de Tasas de Interés de Productos de Préstamo

## Descripción

Las tasas de interés de los productos de préstamo son **parametrizables** por el SuperAdmin. Cuando se modifican, los cambios se reflejan automáticamente en el dashboard del cliente.

---

## ?? Tasas de Interés por Defecto

| Tipo Préstamo | Monto | Tasa Interés | Cuotas | Periodicidad | Valor Cuota |
|---------------|-------|--------------|--------|--------------|-------------|
| **Diario** | RD$ 1,000 | 10% | 10 | 1 día | RD$ 110.00 |
| **Semanal** | RD$ 3,000 | 12% | 6 | 7 días | RD$ 560.00 |
| **Quincenal** | RD$ 5,000 | 15% | 4 | 15 días | RD$ 1,437.50 |
| **Mensual** | RD$ 20,000 | 18% | 6 | 30 días | RD$ 3,933.33 |

---

## ?? Tasa de Mora (Fija)

La tasa de mora es **fija al 5%** por período vencido:
- **Diario**: 5% por día de atraso
- **Semanal**: 5% por semana completa de atraso
- **Quincenal**: 5% por quincena completa de atraso
- **Mensual**: 5% por mes completo de atraso

---

## ?? Endpoints de Productos

### 1. Obtener Productos Disponibles (Cliente)
```http
GET /api/productos/disponibles
Authorization: Bearer {token} (opcional)
```

**Respuesta:**
```json
[
  {
  "id": 1,
"nombre": "Préstamo Rápido RD$ 1,000",
    "descripcion": "Préstamo de RD$ 1,000.00 con pagos diarios.",
    "monto": 1000.00,
    "montoFormateado": "RD$ 1,000.00",
    "tipoPago": "Diario",
    "periodicidadDias": 1,
  "cuotas": 10,
    "valorCuota": 110.00,
    "valorCuotaFormateado": "RD$ 110.00",
    "tasaInteres": 10,
    "tasaInteresFormateada": "10%",
    "tasaMora": 0.05,
    "tasaMoraFormateada": "5%",
    "gananciaTotal": 100.00,
    "totalAPagar": 1100.00,
    "totalAPagarFormateado": "RD$ 1,100.00"
  }
]
```

---

### 2. Obtener Todos los Productos (SuperAdmin)
```http
GET /api/productos/todos
Authorization: Bearer {token}
Roles: SuperAdmin, Administrador
```

**Respuesta:**
```json
{
  "success": true,
  "total": 4,
  "activos": 4,
  "inactivos": 0,
  "productos": [
    {
      "id": 1,
      "nombre": "Préstamo Rápido RD$ 1,000",
      "monto": 1000.00,
      "tipoPago": "Diario",
    "cuotas": 10,
      "tasaInteres": 10,
      "tasaInteresFormateada": "10%",
      "tasaMora": 0.05,
      "tasaMoraFormateada": "5%",
 "esActivo": true,
      "esProductoBase": true
    }
  ]
}
```

---

### 3. Actualizar Producto (SuperAdmin)
```http
PUT /api/productos/{id}
Authorization: Bearer {token}
Roles: SuperAdmin, Administrador
Content-Type: application/json
```

**Body:**
```json
{
  "nombre": "Préstamo Rápido RD$ 1,000",
  "descripcion": "Préstamo de RD$ 1,000.00 con pagos diarios.",
  "tipoPago": "Diario",
  "cuotas": 10,
  "tasaInteres": 12,
  "tasaMora": 5,
  "esActivo": true,
  "motivo": "Ajuste de tasa por inflación"
}
```

**Respuesta:**
```json
{
  "success": true,
  "message": "Producto 'Préstamo Rápido RD$ 1,000' actualizado correctamente.",
  "cambiosRealizados": [
    "TasaInteres: 10% ? 12%"
  ],
  "producto": {
    "id": 1,
    "nombre": "Préstamo Rápido RD$ 1,000",
    "monto": 1000.00,
  "tipoPago": "Diario",
    "cuotas": 10,
    "tasaInteres": 12,
    "tasaMora": 0.05,
    "valorCuota": 112.00,
    "gananciaTotal": 120.00,
    "esActivo": true
  }
}
```

---

### 4. Modificar Solo la Tasa de Interés
```http
PUT /api/productos/{id}/tasa
Authorization: Bearer {token}
Roles: SuperAdmin, Administrador
Content-Type: application/json
```

**Body:**
```json
{
  "nuevaTasaInteres": 15,
  "motivo": "Ajuste por condiciones del mercado"
}
```

**Respuesta:**
```json
{
  "success": true,
  "message": "Tasa actualizada de 12.00% a 15.00%",
  "producto": {
    "id": 1,
 "nombre": "Préstamo Rápido RD$ 1,000",
    "tasaNueva": 15
  }
}
```

---

### 5. Activar/Desactivar Producto
```http
PUT /api/productos/{id}/estado
Authorization: Bearer {token}
Roles: SuperAdmin, Administrador
Content-Type: application/json
```

**Body:**
```json
{
  "activo": false,
  "motivo": "Producto temporalmente suspendido"
}
```

---

### 6. Ver Historial de Cambios (Auditoría)
```http
GET /api/productos/{id}/auditoria
Authorization: Bearer {token}
Roles: SuperAdmin, Administrador
```

**Respuesta:**
```json
{
  "success": true,
  "producto": {
    "id": 1,
    "nombre": "Préstamo Rápido RD$ 1,000"
  },
  "historial": [
{
      "id": 5,
      "tipoCambio": "TasaInteres",
      "valorAnterior": "10.00",
      "valorNuevo": "12.00",
   "fechaCambio": "2026-01-17T12:00:00Z",
      "descripcion": "Ajuste de tasa por inflación"
    }
  ]
}
```

---

## ?? Consumo desde React (Frontend)

### Hook para Obtener Productos
```javascript
const useProductos = () => {
  const [productos, setProductos] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const fetchProductos = async () => {
      try {
        const response = await fetch('/api/productos/disponibles');
        const data = await response.json();
  setProductos(data);
      } catch (error) {
        console.error('Error:', error);
      } finally {
        setLoading(false);
      }
    };
    fetchProductos();
  }, []);

  return { productos, loading };
};
```

### Componente de Tarjeta de Producto
```jsx
const ProductoCard = ({ producto }) => {
  return (
    <div className="producto-card">
      <div className="producto-header">
 <span className={`badge ${producto.tipoPago.toLowerCase()}`}>
     {producto.tipoPago}
        </span>
        <span className="estado">
          {producto.esActivo ? '? Activo' : '? Inactivo'}
        </span>
      </div>
      
      <h3>{producto.nombre}</h3>
<p>{producto.descripcion}</p>
      
      <div className="producto-info">
        <div className="info-item">
          <span className="label">Monto:</span>
          <span className="value">{producto.montoFormateado}</span>
        </div>
     
   <div className="info-item">
 <span className="label">Tasa:</span>
   <span className="value tasa">{producto.tasaInteresFormateada}</span>
        </div>
        
        <div className="info-item">
      <span className="label">Plazo:</span>
      <span className="value">{producto.cuotas} cuotas</span>
        </div>
        
        <div className="info-item">
      <span className="label">Cuota:</span>
          <span className="value">{producto.valorCuotaFormateado}</span>
        </div>
        
        <div className="info-item">
 <span className="label">Mora:</span>
          <span className="value mora">{producto.tasaMoraFormateada}</span>
 </div>
      </div>
      
      <div className="producto-total">
     <span>Total a Pagar:</span>
<span className="total">{producto.totalAPagarFormateado}</span>
  </div>
 
      <button className="btn-solicitar">
        Solicitar Préstamo
      </button>
    </div>
  );
};
```

### Formulario de Edición (SuperAdmin)
```jsx
const EditarProducto = ({ producto, onSave }) => {
  const [form, setForm] = useState({
    nombre: producto.nombre,
    descripcion: producto.descripcion,
    tipoPago: producto.tipoPago,
    cuotas: producto.cuotas,
tasaInteres: producto.tasaInteres,
    tasaMora: producto.tasaMora * 100,
    esActivo: producto.esActivo,
    motivo: ''
  });

  const handleSubmit = async (e) => {
    e.preventDefault();
    
    const response = await fetch(`/api/productos/${producto.id}`, {
   method: 'PUT',
      headers: {
    'Content-Type': 'application/json',
 'Authorization': `Bearer ${token}`
      },
      body: JSON.stringify(form)
    });
    
    const result = await response.json();
    
    if (result.success) {
      alert('Producto actualizado correctamente');
      onSave(result.producto);
    }
  };

  return (
  <form onSubmit={handleSubmit}>
      <div className="form-group">
     <label>Nombre:</label>
  <input 
          value={form.nombre}
onChange={e => setForm({...form, nombre: e.target.value})}
        />
      </div>
      
      <div className="form-group">
      <label>Tasa de Interés (%):</label>
        <input 
          type="number"
          min="0"
          max="100"
 step="0.5"
          value={form.tasaInteres}
        onChange={e => setForm({...form, tasaInteres: parseFloat(e.target.value)})}
        />
      </div>
    
      <div className="form-group">
     <label>Tipo de Pago:</label>
        <select 
          value={form.tipoPago}
     onChange={e => setForm({...form, tipoPago: e.target.value})}
>
  <option value="Diario">Diario</option>
        <option value="Semanal">Semanal</option>
     <option value="Quincenal">Quincenal</option>
     <option value="Mensual">Mensual</option>
        </select>
      </div>
      
      <div className="form-group">
  <label>Número de Cuotas:</label>
        <input 
          type="number"
  min="1"
          value={form.cuotas}
          onChange={e => setForm({...form, cuotas: parseInt(e.target.value)})}
        />
      </div>
      
      <div className="form-group">
      <label>Estado:</label>
        <label className="switch">
          <input 
            type="checkbox"
  checked={form.esActivo}
            onChange={e => setForm({...form, esActivo: e.target.checked})}
      />
        <span className="slider"></span>
        </label>
      </div>
      
      <div className="form-group">
        <label>Motivo del cambio:</label>
     <textarea 
  value={form.motivo}
          onChange={e => setForm({...form, motivo: e.target.value})}
   placeholder="Describa el motivo del cambio..."
        />
      </div>
    
      <button type="submit" className="btn-guardar">
        ?? Guardar Cambios
      </button>
    </form>
  );
};
```

---

## ?? Notas Importantes

1. **Los cambios de tasa NO afectan préstamos ya creados**
   - Cada préstamo guarda la `TasaInteresAplicada` al momento de creación
   
2. **La tasa de mora es fija (5%)**
   - Solo la tasa de interés es modificable por el SuperAdmin
   
3. **Los productos base NO se pueden eliminar**
   - Solo se pueden desactivar
   
4. **Todos los cambios quedan en auditoría**
   - Se registra quién hizo el cambio, cuándo y el motivo

5. **El frontend SIEMPRE debe usar los valores del backend**
   - No calcular tasas localmente

---

## ?? Cálculos de Referencia

### Fórmulas
```
GananciaTotal = Monto × (TasaInteres / 100)
TotalAPagar = Monto + GananciaTotal
ValorCuota = TotalAPagar / NumeroCuotas
MoraPorCuota = ValorCuota × TasaMora
```

### Ejemplos

| Producto | Monto | Tasa | Ganancia | Total | Cuotas | Valor Cuota |
|----------|-------|------|----------|-------|--------|-------------|
| Diario | 1,000 | 10% | 100 | 1,100 | 10 | 110.00 |
| Semanal | 3,000 | 12% | 360 | 3,360 | 6 | 560.00 |
| Quincenal | 5,000 | 15% | 750 | 5,750 | 4 | 1,437.50 |
| Mensual | 20,000 | 18% | 3,600 | 23,600 | 6 | 3,933.33 |
