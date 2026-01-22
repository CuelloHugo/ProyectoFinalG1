# 💰 FLUJO DE PAGO DE CUOTAS Y CÁLCULO DE MORA - API DOCUMENTATION

## 🌐 URL Base: `https://localhost:7280`

---

## 📋 FÓRMULA DE CÁLCULO DE MORA

```
Mora = MontoCuota × TasaMoraDiaria × DíasEnMora

Donde:
- TasaMoraDiaria = TasaMora / 100 / 30 (tasa mensual convertida a diaria)
- DíasEnMora = FechaActual - FechaVencimiento (solo si > 0)
- Mora máxima = 100% del monto de la cuota (límite)
```

**Ejemplo:**
- Cuota: RD$ 110.00
- Tasa Mora: 5% mensual
- Días vencida: 15 días
- Mora = 110 × (5/100/30) × 15 = RD$ 2.75

---

## 📋 RESUMEN DE ROLES Y PERMISOS

| Rol | Puede Pagar | Puede Ver Mora | Puede Actualizar Mora | Recibe Dinero |
|-----|-------------|----------------|----------------------|---------------|
| **Cliente** | ❌ NO | ✅ Solo resumen | ❌ NO | ❌ NO |
| **Analista** | ✅ SÍ | ✅ Detalle completo | ✅ Por préstamo | ❌ NO |
| **SuperAdmin** | ❌ NO | ✅ Global | ✅ Global | ✅ SÍ |

---

## 🔐 ENDPOINTS DE MORA

### 1️⃣ Actualizar Mora de un Préstamo

#### **POST** `/api/prestamos/{prestamoId}/cuotas/actualizar-mora`

**Rol requerido:** `Analista` o `SuperAdmin`

**Descripción:** Recalcula la mora de todas las cuotas vencidas de un préstamo.

**Respuesta:**
```json
{
  "success": true,
  "message": "Se actualizaron 3 cuotas. Mora total: RD$ 16.50",
  "prestamoId": 36,
  "cuotasActualizadas": 3,
  "totalMora": 16.50,
  "totalMoraFormateado": "RD$ 16.50"
}
```

---

### 2️⃣ Actualizar Mora Global (Todos los Préstamos)

#### **POST** `/api/prestamos/cuotas/actualizar-mora-global`

**Rol requerido:** `SuperAdmin`

**Descripción:** Recalcula la mora de TODOS los préstamos activos. Ejecutar periódicamente.

**Respuesta:**
```json
{
  "success": true,
"message": "Se actualizaron 45 cuotas con mora total de RD$ 1,234.50",
  "cuotasActualizadas": 45
}
```

---

### 3️⃣ Resumen con Mora Calculada

#### **GET** `/api/prestamos/{prestamoId}/cuotas/resumen-mora`

**Rol requerido:** `Analista` o `SuperAdmin`

**Descripción:** Obtiene el resumen del préstamo con mora calculada dinámicamente.

**Respuesta:**
```json
{
  "success": true,
  "resumen": {
    "prestamoId": 36,
  "totalCuotas": 10,
    "cuotasPagadas": 3,
    "cuotasPendientes": 4,
    "cuotasAtrasadas": 3,
    "totalCapitalPendiente": 758.50,
    "totalCapitalPendienteFormateado": "RD$ 758.50",
    "totalMora": 16.50,
    "totalMoraFormateado": "RD$ 16.50",
    "totalAPagar": 775.00,
    "totalAPagarFormateado": "RD$ 775.00",
    "totalPagado": 330.00,
    "totalPagadoFormateado": "RD$ 330.00"
  }
}
```

---

## 💰 ENDPOINTS DE PAGO

### 4️⃣ Pagar Cuota (Solo Analista)

#### **POST** `/api/prestamos/{prestamoId}/pagar-cuota`

**Rol requerido:** `Analista`

**Descripción:** Registra el pago de la cuota pendiente más antigua. El monto debe cubrir: CuotaBase + Interés + Mora.

**Body:**
```json
{
  "montoAPagar": 115.50,
  "metodoPago": "Efectivo",
  "referencia": "REC-001234",
  "comentarios": "Pago con mora incluida"
}
```

**Respuesta exitosa:**
```json
{
  "success": true,
  "message": "✅ Cuota #4 pagada. Quedan 6 cuotas. Mora: RD$ 5.50",
  "pago": {
    "pagoId": 45,
    "prestamoId": 36,
    "cuotaId": 104,
    "numeroCuota": 4,
    "montoPagado": 115.50,
    "montoCuota": 110.00,
    "montoMora": 5.50,
    "montoTotal": 115.50,
  "fechaPago": "2025-01-12T23:45:00Z",
 "analistaNombre": "Juan Analista",
    "clienteNombre": "Gabriel Márquez",
    "estadoPrestamo": "Activo",
    "cuotasRestantes": 6,
    "saldoPendiente": 660.00,
  "prestamoFinalizado": false,
    "montoPagadoFormateado": "RD$ 115.50",
    "saldoPendienteFormateado": "RD$ 660.00"
  }
}
```

**Error - Monto Insuficiente:**
```json
{
  "success": false,
  "message": "Monto insuficiente. Se requiere RD$ 115.50 (Cuota: RD$ 110.00, Mora: RD$ 5.50, Días mora: 15)"
}
```

---

### 5️⃣ Historial de Cuotas (Con Mora)

#### **GET** `/api/prestamos/{prestamoId}/historial-cuotas`

**Rol requerido:** `Analista` o `SuperAdmin`

**Respuesta:**
```json
{
  "success": true,
  "historial": {
    "prestamoId": 36,
    "clienteNombre": "Gabriel Márquez",
    "productoNombre": "Préstamo Rápido RD$ 1,000",
 "estadoPrestamo": "Activo",
    "totalCuotas": 10,
    "cuotasPagadas": 3,
    "cuotasPendientes": 4,
    "cuotasEnMora": 3,
    "montoTotal": 1100.00,
    "totalPagado": 330.00,
    "totalMora": 16.50,
    "saldoPendiente": 786.50,
    "porcentajeAvance": 30.00,
    "cuotas": [
  {
        "id": 104,
  "numeroCuota": 4,
        "estado": "Atrasada",
        "fechaVencimiento": "2025-01-05T00:00:00Z",
        "montoPrincipal": 100.00,
        "montoInteres": 10.00,
  "montoTotal": 110.00,
        "montoMora": 5.50,
        "montoPagado": 0,
   "saldoPendiente": 115.50,
        "estaVencida": true,
  "diasVencida": 15,
        "puedeSerPagada": true,
        "estadoTexto": "❌ Atrasada"
 }
    ]
  }
}
```

---

### 6️⃣ Resumen para Cliente (Solo Visualización)

#### **GET** `/api/prestamos/{prestamoId}/mis-cuotas`

**Rol requerido:** `Cliente`

**Descripción:** Muestra resumen con advertencia visual si hay mora.

**Respuesta:**
```json
{
  "success": true,
  "resumen": {
    "prestamoId": 36,
    "productoNombre": "Préstamo Rápido RD$ 1,000",
    "estadoPrestamo": "Activo",
    "totalCuotas": 10,
    "cuotasPagadas": 3,
    "cuotasPendientes": 7,
    "totalAPagar": 786.50,
    "totalPagado": 330.00,
    "totalRestante": 786.50,
    "porcentajeAvance": 30.00,
    "progresoCuotas": "3 de 10",
    "proximaCuota": {
      "cuotaId": 104,
      "numeroCuota": 4,
      "fechaVencimiento": "2025-01-05T00:00:00Z",
   "montoTotal": 110.00,
      "montoMora": 5.50,
      "totalAPagar": 115.50,
      "estaVencida": true,
      "diasParaVencer": -15,
      "estadoTexto": "⚠️ Vencida hace 15 días"
    },
    "cuotas": [...]
  }
}
```

---

### 7️⃣ Historial Global de Pagos (SuperAdmin)

#### **GET** `/api/prestamos/historial-pagos-global`

**Rol requerido:** `SuperAdmin`

**Respuesta:**
```json
{
  "success": true,
  "historial": {
    "totalRecibido": 45670.00,
    "totalMoraRecibida": 1234.50,
    "totalPagos": 156,
  "pagosHoy": 8,
    "pagosEstaSemana": 32,
    "pagosEsteMes": 89,
    "pagos": [...]
  }
}
```

---

## 🖥️ FRONTEND - VISUALIZACIÓN POR ROL

### Analista - Tabla de Cuotas

```tsx
// Columnas recomendadas para tabla de cuotas
const columnas = [
{ header: "#", accessor: "numeroCuota" },
  { header: "Vencimiento", accessor: "fechaVencimientoFormateada" },
  { header: "Monto Base", accessor: "montoTotalFormateado" },
  { header: "Días Mora", accessor: "diasVencida", 
    render: (val) => val > 0 ? <span className="text-red-600 font-bold">{val}</span> : "0" },
  { header: "Mora", accessor: "montoMoraFormateado",
    render: (val, row) => row.montoMora > 0 ? <span className="text-red-600">{val}</span> : "RD$ 0.00" },
  { header: "Total a Pagar", 
    render: (row) => `RD$ ${(row.montoTotal + row.montoMora).toFixed(2)}` },
  { header: "Estado", accessor: "estadoTexto" }
];

// Indicador visual para cuotas en mora
const CuotaRow = ({ cuota }) => (
  <tr className={cuota.diasVencida > 0 ? "bg-red-50 border-l-4 border-red-500" : ""}>
    {/* ... contenido ... */}
    {cuota.diasVencida > 0 && (
      <td><span className="text-red-600">⚠️ {cuota.diasVencida} días</span></td>
    )}
  </tr>
);
```

### Cliente - Advertencia de Mora

```tsx
const ResumenCliente = ({ resumen }) => (
<div>
    {/* Advertencia si hay mora */}
    {resumen.proximaCuota?.montoMora > 0 && (
  <div className="bg-red-100 border border-red-400 text-red-700 px-4 py-3 rounded mb-4">
        <strong>⚠️ Tiene mora acumulada:</strong> {resumen.proximaCuota.montoMora.toFixed(2)} RD$
  <p className="text-sm mt-1">
          Contacte a su asesor para regularizar su situación.
        </p>
      </div>
    )}
    
    {/* Resumen */}
    <div className="grid grid-cols-2 gap-4">
      <Card title="Total Pagado" value={resumen.totalPagadoFormateado} color="green" />
      <Card title="Saldo Restante" value={resumen.totalRestanteFormateado} color="red" />
    </div>
  </div>
);
```

### SuperAdmin - Tabla Global

```tsx
// Columnas adicionales para SuperAdmin
const columnasGlobales = [
  { header: "Cliente", accessor: "clienteNombre" },
  { header: "Préstamo", accessor: "productoNombre" },
  { header: "Cuotas en Mora", 
    render: (row) => row.cuotasEnMora > 0 
      ? <span className="bg-red-100 text-red-800 px-2 py-1 rounded">{row.cuotasEnMora}</span>
      : "0" },
  { header: "Mora Total", accessor: "totalMoraFormateado",
    render: (val, row) => row.totalMora > 0 
  ? <span className="text-red-600 font-bold">{val}</span> 
      : "RD$ 0.00" }
];
```

---

## 📊 FLUJO DE CÁLCULO DE MORA

```
┌─────────────────────┐
│ Cuota Vence         │
│ FechaVencimiento    │
└──────────┬──────────┘
  │
         ▼
┌─────────────────────┐
│ ¿FechaActual >  │
│ FechaVencimiento?   │
└──────────┬──────────┘
           │
      SÍ │   NO
         ▼           
┌─────────────────────┐     ┌─────────────────┐
│ DíasMora =          │  │ Mora = 0        │
│ FechaActual -       │     │ Estado: Pendiente│
│ FechaVencimiento    │  └─────────────────┘
└──────────┬──────────┘
           │
           ▼
┌─────────────────────┐
│ Mora = Cuota ×   │
│ TasaMora × DíasMora │
│ Estado: Atrasada    │
└──────────┬──────────┘
           │
           ▼
┌─────────────────────┐
│ Al Pagar:     │
│ Total = Cuota +     │
│ Interés + Mora      │
│ Estado: Pagada/Mora │
└─────────────────────┘
```

---

## ⚠️ REGLAS DE NEGOCIO

1. **Mora se calcula dinámicamente** - Cada consulta recalcula la mora actual
2. **El Cliente NO puede pagar** - Solo visualiza su estado
3. **Solo Analista ejecuta pagos** - Con validación de monto total
4. **Mora máxima = 100% de la cuota** - Límite de protección
5. **No se permiten pagos parciales con mora** - Debe cubrir todo
6. **El dinero va al Fondo Global** - Incluyendo la mora
7. **La mora NO puede ser negativa** - Validación en backend

---

## 🔗 RESUMEN DE ENDPOINTS

| Endpoint | Método | Rol | Descripción |
|----------|--------|-----|-------------|
| `/api/prestamos/{id}/cuotas/actualizar-mora` | POST | Analista/SuperAdmin | Actualizar mora de un préstamo |
| `/api/prestamos/cuotas/actualizar-mora-global` | POST | SuperAdmin | Actualizar mora global |
| `/api/prestamos/{id}/cuotas/resumen-mora` | GET | Analista/SuperAdmin | Resumen con mora |
| `/api/prestamos/{id}/pagar-cuota` | POST | Analista | Pagar cuota (incluye mora) |
| `/api/prestamos/{id}/historial-cuotas` | GET | Analista/SuperAdmin | Historial completo |
| `/api/prestamos/{id}/mis-cuotas` | GET | Cliente | Resumen (solo ver) |
| `/api/prestamos/historial-pagos-global` | GET | SuperAdmin | Todos los pagos |
