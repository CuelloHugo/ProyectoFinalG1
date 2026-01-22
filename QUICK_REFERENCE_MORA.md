# Quick Reference: Mora para Todas las Cuotas

## ?? En 30 segundos

El backend ahora calcula la mora **de CADA cuota vencida** y la envía así:

```json
{
  "montoMora": 75.00,  // Suma de todas las moras
  "cuotasEnMora": 3,     // Cuántas cuotas tienen mora
  "planPagos": [
    {
      "numeroCuota": 3,
      "montoMoraAcumulada": 25.00,  // Mora INDIVIDUAL de cuota 3
      "descripcionMora": "3 días de mora"
    },
    {
      "numeroCuota": 4,
"montoMoraAcumulada": 20.00,  // Mora INDIVIDUAL de cuota 4
 "descripcionMora": "2 días de mora"
    },
    {
    "numeroCuota": 5,
      "montoMoraAcumulada": 30.00,  // Mora INDIVIDUAL de cuota 5
      "descripcionMora": "3 días de mora"
    }
  ]
}
```

**Verificación**: 25 + 20 + 30 = 75 ?

---

## ?? Backend

### Donde se calcula
```
PrestamoService.GetLoanDetailsAsync()
?? Para cada cuota:
   ?? MoraCalculatorService.CalcularMora(cuota, tipoPago, tasaMora)
      ?? Retorna montoMoraTotal para esa cuota
```

### Fórmula
```
mora = montoTotal × (tasaMora / 100) × periodos

Donde periodos = 
  - Diario:    diasAtraso
  - Semanal:   floor(diasAtraso / 7)
  - Quincenal: floor(diasAtraso / 15)
  - Mensual:   floor(diasAtraso / 30)
```

### Suma Total
```csharp
decimal moraTotalPrestamo = 0;

foreach (var cuota in prestamo.Cuotas)
{
    var mora = MoraCalculatorService.CalcularMora(...);
    moraTotalPrestamo += mora.MontoMoraTotal;
}
```

---

## ?? Frontend

### Mostrar Mora Individual

```jsx
{cuota.montoMoraAcumulada > 0 ? (
  <div>
    <strong>{cuota.moraFormateada}</strong>
    <small>({cuota.descripcionMora})</small>
  </div>
) : (
  '-'
)}
```

### Mostrar Mora Total

```jsx
{prestamo.tieneMora && (
  <div className="alerta">
    ?? Mora: {prestamo.montoMoraFormateado}
    <p>{prestamo.descripcionMora}</p>
  </div>
)}
```

### Verificar Suma

```javascript
const sumaCalculada = prestamo.planPagos
  .reduce((sum, c) => sum + (c.montoMoraAcumulada || 0), 0);

console.assert(
  sumaCalculada === prestamo.montoMora,
  'ERROR: Suma no coincide'
);
```

---

## ?? Ejemplos Rápidos

### Préstamo Diario - 3 cuotas vencidas

```
Cuota 1: 3 días de atraso × RD$ 100 × 5% = RD$ 15.00
Cuota 2: 2 días de atraso × RD$ 100 × 5% = RD$ 10.00
Cuota 3: 1 día de atraso × RD$ 100 × 5% = RD$ 5.00
?????????????????????????????????????????????????
Total Mora: RD$ 30.00
```

### Préstamo Mensual - 2 cuotas vencidas

```
Cuota 1: 45 días (1 mes) × RD$ 1,000 × 5% = RD$ 50.00
Cuota 2: 30 días (1 mes) × RD$ 1,000 × 5% = RD$ 50.00
?????????????????????????????????????????????????????
Total Mora: RD$ 100.00
```

---

## ? Checklist Rápido

**Backend:**
- [x] Calcula mora por cuota: ?
- [x] Suma todas las moras: ?
- [x] Respeta tipo de pago: ?
- [x] No duplica mora: ?

**Frontend:**
- [ ] Muestra mora individual: ?
- [ ] Muestra mora total: ?
- [ ] Verifica suma: ?

---

## ?? Próximo Paso

1. Actualiza tu tabla para mostrar `cuota.montoMoraAcumulada`
2. Crea un card con `prestamo.montoMoraFormateado`
3. Verifica que suma coincida
4. Listo! ?

---

## ?? Campos Clave

| Campo | Dónde | Qué es |
|-------|-------|--------|
| `montoMora` | Préstamo | Suma de todas las moras |
| `montoMoraAcumulada` | Cuota | Mora individual de esta cuota |
| `cuotasEnMora` | Préstamo | Cantidad de cuotas con mora |
| `descripcionMora` | Cuota | "X días/semanas/meses de mora" |
| `periodosEnMora` | Cuota | Número de períodos vencidos |
| `tipoPeriodoMora` | Cuota | "días", "semanas", "quincenas", "meses" |

---

## ?? Aprender Más

- Lectura completa: `CALCULO_MORA_TODAS_CUOTAS.md`
- Integración: `GUIA_INTEGRACION_MORA_ANALISTA.md`
- Campos: `FRONTEND_PLAZO_MORA_GUIA.md`
- Checklist: `CHECKLIST_MORA_TODAS_CUOTAS.md`

---

## ?? Troubleshooting

**P: Mora = 0 para cuota vencida**
R: Revisa que `diasAtraso >= periodoMinimo`
   - Diario: >= 1 día
   - Semanal: >= 7 días
   - Mensual: >= 30 días

**P: Suma no coincide**
R: Asegúrate de sumar TODAS las moras, no solo la primera vencida

**P: Tipo de pago no se respeta**
R: Verifica que `ProductoPrestamo.TipoPago` sea uno de:
   - "Diario"
   - "Semanal"
   - "Quincenal"
   - "Mensual"

---

## ?? Pro Tips

1. Usa `montoMoraFormateado` para mostrar, no calcules formatting en frontend
2. Muestra `descripcionMora` siempre, no solo en mouseover
3. Marca con ?? las cuotas vencidas
4. Verifica suma en consola: `prestamo.planPagos.reduce((s,c)=>s+(c.montoMoraAcumulada||0),0) === prestamo.montoMora`

---

## ?? Resumen

| Aspecto | Implementado | Ubicación |
|---------|-------------|-----------|
| Cálculo por cuota | ? | Backend |
| Suma total | ? | Backend |
| Respeta tipo | ? | Backend |
| Documentación | ? | Docs |
| Componentes React | ? | GUIA_INTEGRACION... |
| Frontend ready | ? | Pendiente |

**Estado: BACKEND COMPLETADO, ESPERANDO FRONTEND** ??
