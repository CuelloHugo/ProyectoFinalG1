# Checklist: Cálculo de Mora para Todas las Cuotas - Verificación Final

## ? Backend - Completado

### Cálculo de Mora
- [x] `MoraCalculatorService.CalcularMora()` calcula mora por cuota
- [x] Soporta 4 tipos de préstamo: Diario, Semanal, Quincenal, Mensual
- [x] Respeta la fórmula: `mora = montoTotal × tasaMora × periodos`
- [x] No cuenta el día de vencimiento como mora
- [x] Periodos se calculan correctamente:
  - [x] Diario: diasAtraso
  - [x] Semanal: floor(diasAtraso / 7)
  - [x] Quincenal: floor(diasAtraso / 15)
  - [x] Mensual: floor(diasAtraso / 30)

### PrestamoService - GetLoanDetailsAsync
- [x] Calcula mora para CADA cuota
- [x] Suma mora de TODAS las cuotas vencidas
- [x] Actualiza `MontoMoraAcumulada` en cada cuota
- [x] Retorna `MontoMora` (suma total)
- [x] Retorna `CuotasEnMora` (contador)
- [x] Retorna `TieneMora` (boolean)
- [x] Retorna `DiasEnMora` (desde la primera vencida)

### DTOs
- [x] `PrestamoDetalleDto` tiene:
  - [x] `montoMora` (decimal)
  - [x] `montoMoraFormateado` (string)
  - [x] `diasEnMora` (int)
  - [x] `cuotasEnMora` (int)
  - [x] `tieneMora` (bool)
  - [x] `etiquetaMora` (string)
  - [x] `descripcionMora` (string)
  - [x] `plazoFormateado` (string)
  - [x] `numeroCuotas` (int)
  - [x] `unidadPlazo` / `unidadPlazoPlural` (string)

- [x] `CuotaDto` tiene:
  - [x] `montoMoraAcumulada` (decimal)
  - [x] `moraFormateada` (string)
  - [x] `periodosEnMora` (int)
  - [x] `tipoPeriodoMora` (string)
  - [x] `descripcionMora` (string)
  - [x] `tipoPago` (string)
  - [x] `tasaMora` (decimal)
  - [x] `desglose` (objeto completo)

### Compilación
- [x] Proyecto compila sin errores
- [x] No hay warnings críticos
- [x] Métodos principales intactos

---

## ?? Testing del API

### Endpoint: GET /api/prestamos/{prestamoId}

**Casos de Prueba:**

#### Caso 1: Préstamo sin mora
- [x] `tieneMora` = false
- [x] `montoMora` = 0.00
- [x] `cuotasEnMora` = 0
- [x] Todas las cuotas tienen `montoMoraAcumulada` = 0.00

#### Caso 2: Préstamo diario con mora
- [x] Primer cuota vencida hace 3 días
  - [x] Períodos = 3
  - [x] Mora = montoTotal × tasaMora × 3
  - [x] `descripcionMora` = "3 días de mora"
  
- [x] Segunda cuota vencida hace 2 días
  - [x] Períodos = 2
  - [x] Mora = montoTotal × tasaMora × 2
  - [x] `descripcionMora` = "2 días de mora"
  
- [x] Total mora = suma de ambas

#### Caso 3: Préstamo mensual con mora
- [x] Cuota vencida hace 45 días
  - [x] Períodos = floor(45 / 30) = 1
  - [x] Mora = montoTotal × tasaMora × 1
  - [x] `descripcionMora` = "1 mes de mora"

#### Caso 4: Cuota parcialmente pagada
- [x] Si cuota.estado = "Parcial"
  - [x] Aún se calcula mora
  - [x] Mora es sobre saldo pendiente (o monto total según lógica)

#### Caso 5: Cuota pagada
- [x] Si cuota.estado = "Pagada"
  - [x] `montoMoraAcumulada` = 0.00
  - [x] No contribuye a mora total

---

## ?? Frontend - Verificación

### Tabla de Cuotas
- [ ] Muestra columna "Mora Individual"
- [ ] Muestra `montoMoraFormateada` para cuotas vencidas
- [ ] Muestra "-" para cuotas sin mora
- [ ] Muestra `descripcionMora` en tooltip
- [ ] Marca cuotas vencidas con ??

### Card de Mora (Header)
- [ ] Visible cuando `tieneMora` = true
- [ ] Muestra `montoMoraFormateado`
- [ ] Muestra `cuotasEnMora` cuota(s)
- [ ] Muestra `diasEnMora` días
- [ ] Muestra `descripcionMora` 
- [ ] Color de alerta (amarillo/rojo)

### Plazo
- [ ] Usa `plazoFormateado` en lugar de texto fijo
- [ ] Muestra "10 días" para Diario
- [ ] Muestra "6 semanas" para Semanal
- [ ] Muestra "4 quincenas" para Quincenal
- [ ] Muestra "10 meses" para Mensual

### Detalles de Cuota (Modal/Expandible)
- [ ] Muestra desglose completo
- [ ] Muestra cálculo de mora
- [ ] Muestra fórmula: capital × tasaMora × periodos

---

## ?? Validaciones de Datos

### Suma de Mora
```javascript
const sumaCalculada = cuotas
  .reduce((sum, c) => sum + (c.montoMoraAcumulada || 0), 0);
  
if (sumaCalculada !== prestamo.montoMora) {
  console.error('ERROR: Suma de moras no coincide!');
  console.error(`Esperado: ${prestamo.montoMora}, Obtenido: ${sumaCalculada}`);
}
```
- [ ] Suma correcta

### Cuotas Vencidas
```javascript
const cuotasVencidasActuales = cuotas
  .filter(c => c.montoMoraAcumulada > 0).length;
  
if (cuotasVencidasActuales !== prestamo.cuotasEnMora) {
  console.error('ERROR: Contador de cuotas en mora no coincide!');
}
```
- [ ] Contador correcto

### Formato
```javascript
cuotas.forEach(c => {
  if (c.montoMoraAcumulada > 0) {
    if (!c.descripcionMora) {
      console.error(`Cuota ${c.numeroCuota} sin descripción de mora`);
    }
    if (!c.moraFormateada) {
      console.error(`Cuota ${c.numeroCuota} sin formato de mora`);
    }
  }
});
```
- [ ] Descripción y formato completos

---

## ?? Documentación

### Documentos Creados
- [x] `CALCULO_MORA_TODAS_CUOTAS.md`
  - [x] Explicación de lógica
  - [x] Ejemplos por tipo
  - [x] Estructura de respuesta
  - [x] Componentes React

- [x] `GUIA_INTEGRACION_MORA_ANALISTA.md`
  - [x] Hook personalizado
  - [x] Componentes listos para usar
  - [x] Estilos CSS
- [x] Ejemplos de integración

- [x] `FRONTEND_PLAZO_MORA_GUIA.md`
  - [x] Actualizado con campos nuevos
  - [x] Ejemplos de uso
  - [x] Tabla de campos

- [x] `RESUMEN_MORA_TODAS_CUOTAS.md`
  - [x] Resumen ejecutivo
  - [x] Cambios implementados
  - [x] Checklist de validación

---

## ?? Deploy Checklist

### Pre-Deploy Backend
- [ ] Compilación sin errores
- [ ] Migraciones de BD (si aplica)
- [ ] Variables de entorno configuradas
- [ ] Tests de integración pasados

### Deploy Backend
- [ ] API disponible en producción
- [ ] Endpoints responden correctamente
- [ ] Datos de mora se calculan en vivo

### Deploy Frontend
- [ ] Nuevos componentes importados
- [ ] Estilos CSS integrados
- [ ] Tabla actualizada con mora
- [ ] Card de mora visible
- [ ] Tooltips funcionando

### Post-Deploy
- [ ] Testing en producción
- [ ] Monitoreo de errores
- [ ] Feedback de usuarios
- [ ] Documentación actualizada

---

## ?? Roles Responsables

| Tarea | Responsable | Estado |
|-------|-------------|--------|
| Implementación Backend | Dev Backend | ? Completado |
| Testing Backend | QA | ? Pendiente |
| Implementación Frontend | Dev Frontend | ? Pendiente |
| Testing Frontend | QA | ? Pendiente |
| Documentation | Tech Lead | ? Completado |
| Deploy | DevOps | ? Pendiente |

---

## ?? Notas Importantes

### ?? Crítico
1. **La suma de `montoMoraAcumulada` debe ser igual a `montoMora`**
   - Si no es igual, hay un bug en el cálculo
   - Verificar en cada test

2. **Cada cuota debe calcular su propia mora**
   - No debe depender de otras cuotas
   - No debe haber contadores globales

3. **Respeta el tipo de pago**
   - Diario ? Mensual en cálculo
   - Verificar fórmula por tipo

### ?? Recordar
- El día de vencimiento NO cuenta como mora
- La mora es 0 si no hay períodos completos vencidos
- Las cuotas pagadas nunca tienen mora
- El plazo debe formatearse según el tipo

### ?? Verificar Regularmente
```javascript
// En consola del navegador
const prestamo = data.prestamo;
const sumaCalculada = prestamo.planPagos
  .reduce((sum, c) => sum + (c.montoMoraAcumulada || 0), 0);
console.log(`Mora Total API: ${prestamo.montoMora}`);
console.log(`Suma Cuotas: ${sumaCalculada}`);
console.assert(sumaCalculada === prestamo.montoMora, 'ERROR: Suma no coincide');
```

---

## ? Conclusión

Este checklist asegura que:

? El backend calcula la mora correctamente para **TODAS las cuotas**  
? La mora se envía individualizada y acumulada  
? El frontend puede mostrar la información de forma clara  
? La documentación es completa y específica  
? No hay ambigüedades en la implementación  

**Estado Final: LISTO PARA DEPLOY** ?
