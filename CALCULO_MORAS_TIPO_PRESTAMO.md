# ?? Sistema de Cálculo de Moras por Tipo de Préstamo

## Descripción General

El sistema calcula automáticamente las moras en función del **tipo de frecuencia de pago** del préstamo. La regla es coherente: **el período de mora = período de pago**.

---

## ?? Reglas de Mora por Tipo de Préstamo

### 1. Préstamo DIARIO
| Característica | Valor |
|----------------|-------|
| **Vence** | Cada día |
| **Mora se genera** | Por cada día de atraso |
| **Fórmula** | `MontoCuota × TasaMora × DíasVencidos` |

**Ejemplo:**
- Cuota: RD$ 100, Tasa mora: 5%
- Si no paga hoy, mañana tiene **1 mora** = RD$ 5
- Si no paga mañana, tiene **2 moras acumuladas** = RD$ 10
- Así sucesivamente...

---

### 2. Préstamo SEMANAL
| Característica | Valor |
|----------------|-------|
| **Vence** | Cada 7 días |
| **Mora se genera** | Por cada 7 días de atraso |
| **Fórmula** | `MontoCuota × TasaMora × SemanasVencidas` |

**Ejemplo:**
- Cuota: RD$ 500, Tasa mora: 5%
- Día 6 de atraso: **0 moras** (aún no cumple 7 días)
- Día 7 de atraso: **1 mora** = RD$ 25
- Día 14 de atraso: **2 moras acumuladas** = RD$ 50
- Día 21 de atraso: **3 moras acumuladas** = RD$ 75

---

### 3. Préstamo QUINCENAL
| Característica | Valor |
|----------------|-------|
| **Vence** | Cada 15 días |
| **Mora se genera** | Por cada 15 días de atraso |
| **Fórmula** | `MontoCuota × TasaMora × QuincenasVencidas` |

**Ejemplo:**
- Cuota: RD$ 1,000, Tasa mora: 5%
- Día 14 de atraso: **0 moras** (aún no cumple 15 días)
- Día 15 de atraso: **1 quincena de mora** = RD$ 50
- Día 30 de atraso: **2 quincenas de mora acumuladas** = RD$ 100
- Día 45 de atraso: **3 quincenas de mora acumuladas** = RD$ 150

---

### 4. Préstamo MENSUAL
| Característica | Valor |
|----------------|-------|
| **Vence** | Cada 30 días |
| **Mora se genera** | Por cada 30 días de atraso |
| **Fórmula** | `MontoCuota × TasaMora × MesesVencidos` |

**Ejemplo:**
- Cuota: RD$ 2,000, Tasa mora: 5%
- Día 29 de atraso: **0 moras** (aún no cumple 30 días)
- Día 30 de atraso: **1 mes de mora** = RD$ 100
- Día 60 de atraso: **2 meses de mora acumulados** = RD$ 200
- Día 90 de atraso: **3 meses de mora acumulados** = RD$ 300

---

## ?? Tabla Resumen

| Tipo | Vence cada | Mora se genera cada | Ejemplo (Cuota RD$500, Mora 5%, 16 días atraso) |
|------|------------|---------------------|--------------------------------------------------|
| **Diario** | 1 día | 1 día | 16 días = 16 moras = RD$ 400 |
| **Semanal** | 7 días | 7 días | 16 días = 2 semanas = RD$ 50 |
| **Quincenal** | 15 días | 15 días | 16 días = 1 quincena = RD$ 25 |
| **Mensual** | 30 días | 30 días | 16 días = 0 meses = RD$ 0 |

---

## ?? Endpoints de API

### 1. Obtener Detalle de Mora del Préstamo

```http
GET /api/prestamos/{prestamoId}/detalle-mora
Authorization: Bearer {token}
Roles: Cliente, Analista, SuperAdmin
```

**Respuesta:**
```json
{
  "success": true,
  "data": {
    "prestamoId": 15,
    "tipoPrestamo": "Quincenal",
    "tipoPrestamoDescripcion": "Préstamo Quincenal (vence cada 15 días, mora cada 15 días)",
    "tasaMora": "5%",
    "fechaCalculo": "2024-11-25T10:30:00Z",
    "explicacionCalculo": "Préstamo QUINCENAL: Vence cada 15 días. La mora se genera por cada quincena completa (15 días) de atraso...",
    
    "resumen": {
      "totalCuotasPendientes": 10,
      "cuotasEnMora": 2,
      "montoCuotasPendientes": 5000.00,
      "totalMoraAcumulada": 100.00,
      "totalAdeudado": 5100.00
    },
    
    "proximaCuota": {
      "cuotaId": 25,
      "numeroCuota": 3,
      "fechaVencimiento": "2024-11-10T00:00:00Z",
      "fechaVencimientoFormateada": "10/11/2024",
      "montoCuota": 500.00,
      "estaVencida": true,
      "diasTranscurridos": 16,
 "periodosEnMora": 1,
      "tipoPeriodoMora": "quincenas",
      "descripcionMora": "1 quincena de mora",
      "descripcionDetalladaMora": "1 quincena de mora (vencido hace 16 días). Próxima mora en 14 día(s).",
 "montoMoraTotal": 25.00,
"totalAPagar": 525.00
    },
    
    "cuotas": [...]
  }
}
```

---

### 2. Actualizar Mora de un Préstamo

```http
POST /api/prestamos/{prestamoId}/cuotas/actualizar-mora
Authorization: Bearer {token}
Roles: Analista, SuperAdmin
```

---

### 3. Actualizar Mora Global

```http
POST /api/prestamos/cuotas/actualizar-mora-global
Authorization: Bearer {token}
Roles: SuperAdmin
```

---

## ?? Flujo de Cálculo

```
???????????????????????????????????????????????????????????????
? FLUJO DE CÁLCULO DE MORA       ?
???????????????????????????????????????????????????????????????
?   ?
?  1. Cuota vence en su fecha           ?
?     ??? Pago esperado        ?
?     ?
?  2. Si no paga, calcular días transcurridos   ?
?     ??? diasTranscurridos = FechaActual - FechaVencimiento ?
?      ?
?  3. Calcular períodos de mora según tipo:    ?
?     ??? DIARIO:    periodos = diasTranscurridos            ?
?     ??? SEMANAL:   periodos = diasTranscurridos / 7        ?
?     ??? QUINCENAL: periodos = diasTranscurridos / 15       ?
?     ??? MENSUAL:   periodos = diasTranscurridos / 30       ?
?       ?
?  4. Calcular mora:    ?
???? Mora = MontoCuota × TasaMora × periodos?
?           ?
?  5. Mora máxima = 100% del MontoCuota          ?
?          ?
???????????????????????????????????????????????????????????????
```

---

## ?? Implementación Frontend

### Hook para Obtener Mora

```javascript
const useDetalleMora = (prestamoId) => {
  const [detalle, setDetalle] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const fetchMora = async () => {
      const response = await fetch(`/api/prestamos/${prestamoId}/detalle-mora`, {
    headers: { 'Authorization': `Bearer ${token}` }
      });
const data = await response.json();
      if (data.success) {
  setDetalle(data.data);
      }
      setLoading(false);
    };
    fetchMora();
  }, [prestamoId]);

  return { detalle, loading };
};
```

### Componente de Mora

```jsx
const MoraIndicator = ({ cuota }) => {
  if (!cuota.estaVencida) {
  return <span className="text-green-600">? Al día</span>;
  }

  if (cuota.periodosEnMora === 0) {
    return (
      <div className="bg-yellow-50 p-3 rounded">
        <p>? Vencida - Sin mora aún</p>
        <p className="text-sm">{cuota.descripcionDetalladaMora}</p>
      </div>
    );
  }

  return (
    <div className="bg-red-50 p-3 rounded">
      <p className="text-red-700 font-bold">?? {cuota.descripcionMora}</p>
      <p className="text-sm">{cuota.descripcionDetalladaMora}</p>
      <p className="text-lg font-bold mt-2">
        Total: {cuota.totalAPagarFormateado}
      </p>
    </div>
  );
};
```

---

## ?? Reglas Importantes

1. **La mora máxima** no puede superar el 100% del monto de la cuota
2. **Los cálculos son automáticos** al consultar el préstamo
3. **Las moras se acumulan** hasta que el pago sea realizado
4. **El frontend NO debe calcular** - solo mostrar valores del backend
5. **Coherencia**: El período de mora = período de pago
   - Diario ? mora diaria
   - Semanal ? mora cada 7 días
   - Quincenal ? mora cada 15 días
   - Mensual ? mora cada 30 días

---

## ?? Testing

```bash
# Obtener detalle de mora
curl -X GET http://localhost:5000/api/prestamos/15/detalle-mora \
  -H "Authorization: Bearer {TOKEN}"

# Actualizar mora de un préstamo
curl -X POST http://localhost:5000/api/prestamos/15/cuotas/actualizar-mora \
  -H "Authorization: Bearer {TOKEN}"
