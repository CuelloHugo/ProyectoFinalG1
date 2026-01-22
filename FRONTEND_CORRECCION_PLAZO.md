# ?? CORRECCIÓN: Plazo muestra "días/semanas/quincenas/meses" según periodicidad

## ?? Configuración del Backend

**URL Base de la API:** `https://localhost:7280`

## ? Problema Resuelto

El dashboard del analista mostraba "10 meses" para préstamos diarios cuando debería mostrar "10 días".

## ?? Campos Formateados Disponibles

### Para Préstamos (PrestamoDetalleDto)

| Campo | Descripción | Ejemplo |
|-------|-------------|---------|
| `tipoPago` | Tipo de pago | `"Diario"` |
| `periodicidadDias` | Días entre cuotas | `1` |
| `plazoMeses` | Número de cuotas | `10` |
| `plazoFormateado` | ? Plazo con unidad | `"10 días"` |
| `tipoPagoDescripcion` | ? Descripción | `"Pago Diario"` |
| `frecuenciaPago` | ? Frecuencia | `"Cada día"` |
| `descripcionCompleta` | ? Texto completo | `"Préstamo de RD$ 1,000.00 con 10 cuotas de pago diario"` |
| `resumenCorto` | ? Para tarjetas | `"RD$ 1,000 - 10 días - Diario"` |

### Para Productos (ProductoPrestamoDto)

| Campo | Descripción | Ejemplo |
|-------|-------------|---------|
| `tipoPago` | Tipo de pago | `"Diario"` |
| `plazoFormateado` | ? Plazo con unidad | `"10 días"` |
| `tipoPagoDescripcion` | ? Descripción | `"Pago Diario"` |
| `frecuenciaPago` | ? Frecuencia | `"Cada día"` |
| `descripcionCompleta` | ? Texto completo | `"Préstamo de RD$ 1,000.00 con 10 cuotas de pago diario de RD$ 110.00"` |
| `resumenCorto` | ? Para tarjetas | `"RD$ 1,000 - 10 días - Diario"` |
| `totalAPagarFormateado` | Total a pagar | `"RD$ 1,100.00"` |

## ?? Ejemplos de Respuesta

### GET /api/productos/disponibles

```json
[
  {
    "id": 13,
    "nombre": "Préstamo Rápido RD$ 1,000",
    "monto": 1000.00,
    "montoFormateado": "RD$ 1,000.00",
    "cuotas": 10,
    "tipoPago": "Diario",
    "periodicidadDias": 1,
    "plazoFormateado": "10 días",
    "tipoPagoDescripcion": "Pago Diario",
    "frecuenciaPago": "Cada día",
    "descripcionCompleta": "Préstamo de RD$ 1,000.00 con 10 cuotas de pago diario de RD$ 110.00",
    "resumenCorto": "RD$ 1,000 - 10 días - Diario",
"valorCuotaBase": 110.00,
    "valorCuotaBaseFormateado": "RD$ 110.00",
    "totalAPagarFormateado": "RD$ 1,100.00",
    "tasaInteres": 10.00,
    "tasaInteresFormateada": "10%"
  },
  {
    "id": 14,
    "nombre": "Préstamo Semanal RD$ 3,000",
    "monto": 3000.00,
"cuotas": 6,
    "tipoPago": "Semanal",
    "plazoFormateado": "6 semanas",
    "tipoPagoDescripcion": "Pago Semanal",
    "frecuenciaPago": "Cada 7 días"
  },
  {
    "id": 15,
    "nombre": "Préstamo Quincenal RD$ 5,000",
    "monto": 5000.00,
    "cuotas": 4,
    "tipoPago": "Quincenal",
    "plazoFormateado": "4 quincenas",
    "tipoPagoDescripcion": "Pago Quincenal",
    "frecuenciaPago": "Cada 15 días"
  },
  {
    "id": 16,
    "nombre": "Préstamo Mensual RD$ 20,000",
    "monto": 20000.00,
    "cuotas": 6,
    "tipoPago": "Mensual",
    "plazoFormateado": "6 meses",
    "tipoPagoDescripcion": "Pago Mensual",
    "frecuenciaPago": "Cada 30 días"
  }
]
```

### GET /api/prestamos/pendientes

```json
[
  {
    "id": 36,
    "estado": "Solicitado",
    "montoSolicitado": 1000.00,
    "montoSolicitadoFormateado": "RD$ 1,000.00",
    "plazoMeses": 10,
    "tipoPago": "Diario",
    "periodicidadDias": 1,
 "plazoFormateado": "10 días",
    "tipoPagoDescripcion": "Pago Diario",
    "frecuenciaPago": "Cada día",
    "descripcionCompleta": "Préstamo de RD$ 1,000.00 con 10 cuotas de pago diario",
    "resumenCorto": "RD$ 1,000 - 10 días - Diario",
    "producto": {
      "id": 13,
   "nombre": "Préstamo Rápido RD$ 1,000",
   "tipoPago": "Diario",
      "periodicidadDias": 1
    },
    "cliente": {
      "nombre": "Gabriel",
      "email": "gabrielmarquez@gmail.com"
    }
  }
]
```

## ??? Uso en el Frontend

### Mostrar el plazo correctamente

```tsx
// ? ANTES (incorrecto)
<td>{prestamo.plazoMeses} meses</td>

// ? DESPUÉS (correcto)
<td>{prestamo.plazoFormateado}</td>
```

### Mostrar tipo de pago

```tsx
// Opción 1: Texto simple
<span>{prestamo.tipoPago}</span>           // "Diario"

// Opción 2: Descripción
<span>{prestamo.tipoPagoDescripcion}</span> // "Pago Diario"

// Opción 3: Frecuencia
<span>{prestamo.frecuenciaPago}</span>      // "Cada día"
```

### Tarjeta de producto para el cliente

```tsx
const ProductoCard = ({ producto }) => (
  <div className="producto-card">
    <h3>{producto.nombre}</h3>
    <p className="monto">{producto.montoFormateado}</p>
    <p className="plazo">{producto.plazoFormateado}</p>
    <p className="tipo-pago">{producto.tipoPagoDescripcion}</p>
    <p className="cuota">Cuota: {producto.valorCuotaBaseFormateado}</p>
    <p className="total">Total a pagar: {producto.totalAPagarFormateado}</p>
    <button>Solicitar</button>
  </div>
);
```

### Tabla del analista

```tsx
const TablaPendientes = ({ prestamos }) => (
  <table>
    <thead>
   <tr>
     <th>ID</th>
   <th>Cliente</th>
        <th>Tipo</th>
        <th>Monto</th>
        <th>Plazo</th>
    <th>Tipo Pago</th>
      </tr>
    </thead>
    <tbody>
      {prestamos.map(p => (
        <tr key={p.id}>
  <td>#{p.id}</td>
       <td>{p.cliente?.nombre}</td>
  <td>{p.producto?.nombre}</td>
       <td>{p.montoSolicitadoFormateado}</td>
          <td>{p.plazoFormateado}</td>
    <td>{p.tipoPagoDescripcion}</td>
        </tr>
      ))}
    </tbody>
  </table>
);
```

## ?? Tabla de Referencia

| Producto | Cuotas | TipoPago | plazoFormateado | tipoPagoDescripcion | frecuenciaPago |
|----------|--------|----------|-----------------|---------------------|----------------|
| RD$ 1,000 | 10 | Diario | "10 días" | "Pago Diario" | "Cada día" |
| RD$ 3,000 | 6 | Semanal | "6 semanas" | "Pago Semanal" | "Cada 7 días" |
| RD$ 5,000 | 4 | Quincenal | "4 quincenas" | "Pago Quincenal" | "Cada 15 días" |
| RD$ 20,000 | 6 | Mensual | "6 meses" | "Pago Mensual" | "Cada 30 días" |

## ?? Endpoints

| Endpoint | Método | Descripción |
|----------|--------|-------------|
| `https://localhost:7280/api/productos/disponibles` | GET | Productos para clientes |
| `https://localhost:7280/api/prestamos/pendientes` | GET | Préstamos pendientes |
| `https://localhost:7280/api/prestamos/solicitados` | GET | Préstamos solicitados |
| `https://localhost:7280/swagger` | - | Documentación Swagger |

## ?? Reiniciar Backend

```bash
# Detener y reiniciar en Visual Studio: Ctrl+Shift+F5

# O ejecutar desde terminal:
cd ProyectoFinalG1
dotnet run --launch-profile https
```

**URL de Swagger:** `https://localhost:7280/swagger`
