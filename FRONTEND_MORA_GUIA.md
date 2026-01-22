# GUÍA PARA MOSTRAR MORAS EN EL FRONTEND

## Resumen

El backend calcula automáticamente las moras según el **tipo de préstamo**. El frontend **NO debe calcular moras**, solo debe mostrar los datos que devuelve el backend.

---

## ?? REGLA FUNDAMENTAL (CRÍTICA)

**El día de vencimiento NO cuenta como día de mora.**

La mora comienza a contarse a partir del día **SIGUIENTE** al vencimiento.

```
inicioMora = fechaVencimiento + 1 día
Si fechaActual <= fechaVencimiento ? díasMora = 0
```

### Ejemplo:
- Fecha vencimiento: **15/01/2026**
- Fecha actual: **17/01/2026**
- Días de mora: **2** (el día 16 y 17)

? Resultado correcto: **"Vencida hace 2 días"** con **"2 días de mora"**

---

## ?? REGLAS DE CÁLCULO DE MORA (Backend)

### Por Tipo de Préstamo:

| Tipo Préstamo | Período de Mora | Fórmula |
|---------------|-----------------|---------|
| **DIARIO** | Cada 1 día | `MontoCuota × 5% × DíasMora` |
| **SEMANAL** | Cada 7 días completos | `MontoCuota × 5% × floor(DíasMora/7)` |
| **QUINCENAL** | Cada 15 días completos | `MontoCuota × 5% × floor(DíasMora/15)` |
| **MENSUAL** | Cada 30 días completos | `MontoCuota × 5% × floor(DíasMora/30)` |

### Ejemplos:

**Préstamo DIARIO** - Cuota RD$ 100, vencida hace 3 días:
- Días de mora: 3
- Períodos en mora: 3
- Mora: RD$ 100 × 5% × 3 = RD$ 15.00

**Préstamo SEMANAL** - Cuota RD$ 700, vencida hace 10 días:
- Días de mora: 10
- Períodos en mora: 1 (solo cuenta semanas completas: 10÷7 = 1)
- Mora: RD$ 700 × 5% × 1 = RD$ 35.00

**Préstamo QUINCENAL** - Cuota RD$ 400, vencida hace 32 días:
- Días de mora: 32
- Períodos en mora: 2 (32÷15 = 2 quincenas)
- Mora: RD$ 400 × 5% × 2 = RD$ 40.00

**Préstamo MENSUAL** - Cuota RD$ 1000, vencida hace 45 días:
- Días de mora: 45
- Períodos en mora: 1 (45÷30 = 1 mes)
- Mora: RD$ 1000 × 5% × 1 = RD$ 50.00

---

## ?? ENDPOINTS PARA OBTENER INFORMACIÓN DE MORA

### 1. Detalle Completo de Mora del Préstamo
```
GET /api/prestamos/{prestamoId}/detalle-mora
Authorization: Bearer {token}
```

**Respuesta:**
```json
{
  "success": true,
  "data": {
    "prestamoId": 12,
    "tipoPrestamo": "Quincenal",
    "tipoPrestamoDescripcion": "Préstamo Quincenal (vence cada 15 días, mora cada 15 días)",
    "tasaMora": 0.05,
    "tasaMoraPorcentaje": "5%",
    "fechaCalculo": "2026-01-17",
    "fechaCalculoFormateada": "17/01/2026",
    "explicacionCalculo": "...",
    
    "resumen": {
      "totalCuotasPendientes": 8,
    "cuotasEnMora": 2,
      "montoCuotasPendientes": 3200.00,
"montoCuotasPendientesFormateado": "RD$ 3,200.00",
   "totalMoraAcumulada": 80.00,
  "totalMoraFormateada": "RD$ 80.00",
      "totalAdeudado": 3280.00,
      "totalAdeudadoFormateado": "RD$ 3,280.00"
    },
    
    "proximaCuota": {
      "cuotaId": 5,
      "numeroCuota": 3,
      "fechaVencimiento": "2026-01-01",
      "fechaVencimientoFormateada": "01/01/2026",
      "fechaActual": "2026-01-17",
      "fechaActualFormateada": "17/01/2026",
  "montoCuota": 400.00,
      "montoCuotaFormateado": "RD$ 400.00",
      "estaVencida": true,
      "diasMora": 16,
      "diasTranscurridos": 16,
    "mensajeMora": "Vencida hace 16 días",
    "periodosEnMora": 1,
      "tipoPeriodoMora": "quincenas",
  "descripcionMora": "1 quincena de mora",
      "descripcionDetalladaMora": "1 quincena de mora (vencido hace 16 días). Próxima mora en 14 día(s).",
      "montoMoraTotal": 20.00,
      "montoMoraFormateado": "RD$ 20.00",
      "totalAPagar": 420.00,
  "totalAPagarFormateado": "RD$ 420.00"
    },
    
    "cuotas": [
    {
        "cuotaId": 5,
     "numeroCuota": 3,
        "fechaVencimiento": "2026-01-01",
  "fechaVencimientoFormateada": "01/01/2026",
   "fechaActual": "2026-01-17",
        "fechaActualFormateada": "17/01/2026",
        "montoCuota": 400.00,
        "montoCuotaFormateado": "RD$ 400.00",
        "estaPagada": false,
        "estaVencida": true,
        "diasMora": 16,
        "diasTranscurridos": 16,
        "diasParaVencer": 0,
      "mensajeMora": "Vencida hace 16 días",
      "periodosEnMora": 1,
        "tipoPeriodoMora": "quincenas",
        "descripcionMora": "1 quincena de mora",
        "descripcionDetalladaMora": "1 quincena de mora (vencido hace 16 días)...",
        "montoMoraPorPeriodo": 20.00,
        "montoMoraPorPeriodoFormateado": "RD$ 20.00",
        "montoMoraTotal": 20.00,
        "montoMoraFormateado": "RD$ 20.00",
  "totalAPagar": 420.00,
        "totalAPagarFormateado": "RD$ 420.00"
      }
    ]
  }
}
```

### 2. Resumen de Cuotas con Mora
```
GET /api/prestamos/{prestamoId}/cuotas/resumen-mora
Authorization: Bearer {token}
```

### 3. Mis Cuotas (para Clientes)
```
GET /api/prestamos/{prestamoId}/mis-cuotas
Authorization: Bearer {token}
```

### 4. Historial de Cuotas (para Analistas)
```
GET /api/prestamos/{prestamoId}/historial-cuotas
Authorization: Bearer {token}
```

---

## ?? CÓMO MOSTRAR EN EL FRONTEND

### Componente de Cuota Individual

```jsx
const CuotaCard = ({ cuota }) => {
  return (
    <div className={`cuota-card ${cuota.estaVencida ? 'vencida' : ''}`}>
      <h3>Cuota #{cuota.numeroCuota}</h3>
  
      {/* Fecha de vencimiento */}
  <p>Vence: {cuota.fechaVencimientoFormateada}</p>
      
      {/* Mensaje de mora del backend */}
      <p className={cuota.estaVencida ? 'text-danger' : 'text-success'}>
        {cuota.mensajeMora}
      </p>
   
      {/* Desglose */}
      <div className="desglose">
        <div className="item">
          <span>Capital:</span>
          <span>{cuota.desglose?.capitalFormateado}</span>
        </div>
        <div className="item">
          <span>Interés:</span>
   <span>{cuota.desglose?.interesFormateado}</span>
      </div>
   
   {/* Mora - Solo mostrar si hay */}
        {cuota.montoMoraTotal > 0 && (
          <div className="item mora">
    <span>Mora ({cuota.periodosEnMora} {cuota.tipoPeriodoMora}):</span>
  <span className="mora-monto">{cuota.montoMoraFormateado}</span>
          </div>
        )}
     
        <div className="item total">
 <span>Total a Pagar:</span>
        <span>{cuota.totalAPagarFormateado}</span>
        </div>
      </div>
      
      {/* Descripción detallada de mora */}
      {cuota.estaVencida && cuota.periodosEnMora > 0 && (
        <div className="mora-info">
<span className="badge badge-danger">{cuota.descripcionMora}</span>
        <small>{cuota.descripcionDetalladaMora}</small>
        </div>
      )}
    </div>
  );
};
```

### Componente de Resumen de Préstamo

```jsx
const ResumenPrestamo = ({ detalleMora }) => {
  const { resumen, tipoPrestamo, fechaCalculoFormateada, explicacionCalculo } = detalleMora;
  
  return (
    <div className="resumen-prestamo">
   <h2>Resumen del Préstamo</h2>
      
      <div className="info-calculo">
        <span>Tipo: {tipoPrestamo}</span>
        <span>Calculado: {fechaCalculoFormateada}</span>
    <small title={explicacionCalculo}>?? Info</small>
      </div>
      
   <div className="totales">
     <div className="item">
          <span>Cuotas Pendientes:</span>
       <span>{resumen.totalCuotasPendientes}</span>
        </div>
      <div className="item">
          <span>Cuotas en Mora:</span>
        <span className="text-danger">{resumen.cuotasEnMora}</span>
        </div>
        <div className="item">
     <span>Monto Cuotas:</span>
   <span>{resumen.montoCuotasPendientesFormateado}</span>
        </div>
 <div className="item mora">
          <span>Total Mora:</span>
          <span className="text-danger">{resumen.totalMoraFormateada}</span>
        </div>
        <div className="item total">
          <span>Total Adeudado:</span>
  <span className="text-primary font-bold">{resumen.totalAdeudadoFormateado}</span>
        </div>
 </div>
    </div>
  );
};
```

---

## ?? REGLAS IMPORTANTES PARA EL FRONTEND

### ? LO QUE DEBE HACER:

1. **Usar los valores del backend directamente**
   ```jsx
   // ? CORRECTO - Usar mensajeMora del backend
   <span>{cuota.mensajeMora}</span> // "Vencida hace 2 días"
   
   // ? CORRECTO - Usar descripcionMora del backend
   <span>{cuota.descripcionMora}</span> // "2 días de mora"
   ```

2. **Usar los campos formateados**
   ```jsx
 // ? CORRECTO
   <span>{cuota.montoMoraFormateado}</span>  // "RD$ 20.00"
   <span>{cuota.totalAPagarFormateado}</span>   // "RD$ 420.00"
 ```

3. **Usar `diasMora` para mostrar días de mora**
   ```jsx
   // ? CORRECTO - El backend ya calcula sin contar día de vencimiento
<span>Días en mora: {cuota.diasMora}</span>
   ```

4. **Usar `fechaActual` del backend para mostrar la fecha de cálculo**
   ```jsx
   // ? CORRECTO
<span>Fecha de cálculo: {cuota.fechaActualFormateada}</span>
   ```

### ? LO QUE NO DEBE HACER:

1. **NO calcular mora en el frontend**
   ```jsx
   // ? INCORRECTO
   const mora = montoCuota * 0.05 * diasVencidos;
   ```

2. **NO calcular días de mora**
   ```jsx
   // ? INCORRECTO
   const diasMora = Math.floor((new Date() - fechaVencimiento) / (1000 * 60 * 60 * 24));
   ```

3. **NO generar el mensaje de mora**
   ```jsx
   // ? INCORRECTO
   const mensaje = `Vencida hace ${diasVencidos} días`;
   
   // ? CORRECTO - Usar el mensaje del backend
   const mensaje = cuota.mensajeMora;
   ```

4. **NO usar Date() del navegador**
   ```jsx
   // ? INCORRECTO - Puede generar inconsistencias por zona horaria
   const hoy = new Date();
   
   // ? CORRECTO - Usar la fecha del backend
   const hoy = cuota.fechaActual;
   ```

---

## ?? CAMPOS DISPONIBLES EN LA RESPUESTA

### Por Cuota:

| Campo | Descripción | Ejemplo |
|-------|-------------|---------|
| `cuotaId` | ID de la cuota | 5 |
| `numeroCuota` | Número de cuota | 3 |
| `fechaVencimiento` | Fecha ISO | "2026-01-01" |
| `fechaVencimientoFormateada` | Fecha legible | "01/01/2026" |
| `fechaActual` | Fecha actual del sistema | "2026-01-17" |
| `fechaActualFormateada` | Fecha actual formateada | "17/01/2026" |
| `montoCuota` | Monto de la cuota | 400.00 |
| `montoCuotaFormateado` | Monto formateado | "RD$ 400.00" |
| `estaPagada` | Si ya se pagó | false |
| `estaVencida` | Si está vencida | true |
| `diasMora` | **Días de mora REALES (sin día vencimiento)** | 16 |
| `diasTranscurridos` | Días desde vencimiento | 16 |
| `diasParaVencer` | Días para vencer (si no vencida) | 0 |
| `mensajeMora` | **Mensaje descriptivo listo para mostrar** | "Vencida hace 16 días" |
| `periodosEnMora` | Cantidad de períodos de mora | 1 |
| `tipoPeriodoMora` | Tipo de período | "quincenas" |
| `descripcionMora` | Descripción corta | "1 quincena de mora" |
| `descripcionDetalladaMora` | Descripción completa | "1 quincena de mora (vencido hace 16 días)..." |
| `montoMoraPorPeriodo` | Mora por cada período | 20.00 |
| `montoMoraTotal` | Mora total acumulada | 20.00 |
| `montoMoraFormateado` | Mora formateada | "RD$ 20.00" |
| `totalAPagar` | Cuota + Mora | 420.00 |
| `totalAPagarFormateado` | Total formateado | "RD$ 420.00" |

---

## ?? RESUMEN FINAL

1. **El backend calcula TODO** - No calcules mora en el frontend
2. **El día de vencimiento NO cuenta** - El backend ya maneja esto
3. **Usa `diasMora`** - Días de mora correctamente calculados
4. **Usa `mensajeMora`** - Mensaje listo para mostrar
5. **Usa `fechaActual` del backend** - Evita problemas de zona horaria
6. **Usa los campos formateados** - Ya vienen listos para mostrar
7. **Refresca los datos** - La mora cambia con el tiempo
