# ?? GUÍA DE TESTING - Abono a Capital y Pago Anticipado

**Fecha:** 21 de Enero de 2025  
**Status:** ? LISTO PARA TESTING

---

## ?? ÍNDICE

1. [Setup para Testing](#setup-para-testing)
2. [Caso 1: Abono a Capital](#caso-1-abono-a-capital)
3. [Caso 2: Pago Anticipado](#caso-2-pago-anticipado)
4. [Validaciones Críticas](#validaciones-críticas)
5. [Troubleshooting](#troubleshooting)

---

## Setup para Testing

### Requisitos

```bash
# Backend
- .NET 9 ejecutándose
- Puerto 7280 (HTTPS) o 5280 (HTTP)
- Base de datos limpia o seeddata

# Herramientas
- Postman o curl
- SQL Server Management Studio (opcional)
- Chrome DevTools (para frontend)
```

### Datos Iniciales Requeridos

```sql
-- Crear un cliente de prueba
INSERT INTO Usuarios (Nombre, Apellido, Email, Cedula, Contraseña, Rol, Telefono, Estado, FechaRegistro)
VALUES ('Juan', 'Pérez', 'juan@test.com', '123456789', 'hashed_password', 'Cliente', '8095551234', 'Activo', GETDATE());

-- Crear analista de prueba
INSERT INTO Usuarios (Nombre, Apellido, Email, Cedula, Contraseña, Rol, Telefono, Estado, FechaRegistro)
VALUES ('Ana', 'García', 'ana@test.com', '987654321', 'hashed_password', 'Analista', '8095559876', 'Activo', GETDATE());

-- Crear producto de prueba
INSERT INTO ProductosPrestamo (Nombre, TasaInteres, TipoPago, PeriodoDias, PenalidadPagoAnticipadoEntero, Estado)
VALUES ('Préstamo Personal', 15, 'Mensual', 360, 5, 'Activo');

-- Crear préstamo ACTIVO
INSERT INTO Prestamos (UsuarioId, ProductoId, MontoAprobado, TasaInteresAplicada, SaldoPendiente, GananciaPendiente, Estado, FechaAprobacion, FechaDesembolso)
VALUES (1, 1, 50000, 15, 50000, 10000, 'ACTIVO', GETDATE(), GETDATE());

-- Crear 3 cuotas de prueba (para el préstamo ID 1)
INSERT INTO Cuotas (PrestamoId, NumeroCuota, MontoPrincipal, MontoInteres, MontoTotal, FechaVencimiento, Estado, MontoPagado, MontoMoraAcumulada, EstaVencida)
VALUES 
  (1, 1, 5000, 1000, 6000, DATEADD(MONTH, 1, GETDATE()), 'Pendiente', 0, 0, 0),
  (1, 2, 5000, 1000, 6000, DATEADD(MONTH, 2, GETDATE()), 'Pendiente', 0, 0, 0),
  (1, 3, 5000, 1000, 6000, DATEADD(MONTH, 3, GETDATE()), 'Pendiente', 0, 0, 0);
```

---

## Caso 1: Abono a Capital

### 1.1 Obtener Token (Analista)

```bash
POST https://localhost:7280/api/auth/login
Content-Type: application/json

{
  "email": "ana@test.com",
  "password": "password"
}

# Response esperado:
{
  "success": true,
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "userId": 2,
  "role": "Analista"
}

# Guardar el token para próximas llamadas
ANALISTA_TOKEN = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

### 1.2 Obtener Saldos (Antes del Abono)

```bash
GET https://localhost:7280/api/pagos/1/saldos
Authorization: Bearer ANALISTA_TOKEN
Content-Type: application/json

# Response esperado:
{
  "success": true,
  "saldos": {
    "prestamoId": 1,
    "estadoPrestamo": "ACTIVO",
    "saldoCapitalPendiente": 50000.00,
    "saldoInteresPendiente": 3000.00,
    "saldoMoraPendiente": 0.00,
    "totalCuotas": 3,
    "cuotasPendientes": 3,
    "cuotas": [
      {
        "numeroCuota": 1,
   "montoTotal": 6000.00,
        "montoPagado": 0.00,
        "estado": "Pendiente"
      },
      // ...más cuotas
    ]
  }
}

# GUARDAR: saldoCapitalPendiente = 50000.00 (para comparar después)
```

### 1.3 Registrar Abono a Capital

```bash
POST https://localhost:7280/api/pagos/abono-capital
Authorization: Bearer ANALISTA_TOKEN
Content-Type: application/json

{
  "prestamoId": 1,
  "montoAbono": 5000.00,
  "metodoPago": "Efectivo",
  "referencia": "REC-001",
  "comentarios": "Abono de prueba del cliente Juan Pérez"
}

# Response esperado 200 OK:
{
  "success": true,
  "message": "Abono a capital de RD$ 5,000.00 registrado exitosamente. Saldo reducido de RD$ 50,000.00 a RD$ 45,000.00.",
  "resultado": {
    "prestamoId": 1,
    "tipoPago": "ABONO_CAPITAL",
    "montoAbonoFormateado": "RD$ 5,000.00",
    "abonoAMoraFormateado": "RD$ 0.00",
    "abonoAInteresFormateado": "RD$ 0.00",
    "abonoACapitalFormateado": "RD$ 5,000.00",
    "saldoCapitalAnteriorFormateado": "RD$ 50,000.00",
    "saldoCapitalActualFormateado": "RD$ 45,000.00",  ? CRÍTICO: Debe ser 45000
    "capitalReducidoFormateado": "RD$ 5,000.00",
    "saldoTotalPendienteFormateado": "RD$ 45,000.00",
    "cuotasAfectadas": 1,
    "cuotasPendientes": 2,
    "analistaNombre": "Ana García"
  }
}
```

### 1.4 VALIDACIÓN CRÍTICA: Verificar Saldos Después

```bash
GET https://localhost:7280/api/pagos/1/saldos
Authorization: Bearer ANALISTA_TOKEN

# VERIFICAR:
? saldoCapitalPendiente = 45000.00 (era 50000, se redujo 5000)
? estadoPrestamo = "ACTIVO" (DEBE SEGUIR ACTIVO)
? cuota 1: MontoPagado = 5000.00 (se aplicó el abono)
? cuotasPendientes = 2 (una cuota se pagó completamente)
```

### 1.5 VALIDACIÓN en BD (Query Verificación)

```sql
-- Verificar préstamo
SELECT Id, SaldoPendiente, Estado 
FROM Prestamos 
WHERE Id = 1;

-- Expected: SaldoPendiente = 45000.00, Estado = 'ACTIVO'

-- Verificar pago registrado
SELECT Id, PrestamoId, Tipo, Monto, MontoCapital, MontoPenalidad, Estado
FROM Pagos
WHERE PrestamoId = 1 AND Tipo = 'ABONO_CAPITAL'
ORDER BY FechaPago DESC;

-- Expected: 1 registro con Tipo='ABONO_CAPITAL', Monto=5000, Estado='COMPLETADO'

-- Verificar cuotas actualizadas
SELECT Id, NumeroCuota, MontoPrincipal, MontoInteres, MontoTotal, MontoPagado, Estado
FROM Cuotas
WHERE PrestamoId = 1
ORDER BY NumeroCuota;

-- Expected: Cuota 1 debe tener MontoPagado = 5000 (o 6000 si se pagó completa)
```

---

## Caso 2: Pago Anticipado

### 2.1 Obtener Token (Analista)

```bash
# Si no tienes, repite Caso 1.1
ANALISTA_TOKEN = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

### 2.2 Calcular Pago Anticipado

```bash
GET https://localhost:7280/api/pagos/1/calculo-anticipado
Authorization: Bearer ANALISTA_TOKEN
Content-Type: application/json

# Response esperado:
{
  "success": true,
  "puedeRealizarPago": true,
  "calculo": {
    "prestamoId": 1,
    "estadoPrestamo": "ACTIVO",
    "capitalPendiente": 45000.00,
    "interesPendiente": 2800.00,
    "moraPendiente": 0.00,
    "porcentajePenalidad": 5,
    "montoPenalidadFormateado": "RD$ 2,250.00",
    "subtotalFormateado": "RD$ 47,800.00",
    "totalAPagarFormateado": "RD$ 50,050.00",
    "pagoProvisionalId": 42,      ? CRÍTICO: GUARDAR ESTE ID
 "pagoProvisionalMonto": 50050.00,
    "mensaje": "Cálculo generado y guardado (provisional)",
    "fechaCalculoFormateada": "21/01/2025 15:30"
  }
}

# GUARDAR: pagoProvisionalId = 42 (para el POST siguiente)
# GUARDAR: totalAPagar = 50050.00 (para validar montoPagado)
```

### 2.3 Ejecutar Pago Anticipado

```bash
POST https://localhost:7280/api/pagos/pago-anticipado
Authorization: Bearer ANALISTA_TOKEN
Content-Type: application/json

{
  "prestamoId": 1,
  "pagoProvisionalId": 42,    ? DEL CÁLCULO ANTERIOR
  "montoPagado": 50050.00,        ? DEBE SER >= totalAPagar
  "metodoPago": "Transferencia",
  "referencia": "TRF-2025-001",
  "comentarios": "Pago anticipado completamente del préstamo"
}

# Response esperado 200 OK:
{
  "success": true,
  "message": "Pago anticipado registrado y préstamo completado.",
  "resultado": {
  "prestamoId": 1,
    "tipoPago": "PAGO_ANTICIPADO",
    "capitalPagado": "RD$ 45,000.00",
    "interesPagado": "RD$ 2,800.00",
    "moraPagada": "RD$ 0.00",
    "penalidadPagada": "RD$ 2,250.00",
    "totalPagadoFormateado": "RD$ 50,050.00",
    "estadoPrestamoNuevo": "COMPLETADO",  ? CRÍTICO: DEBE SER COMPLETADO
    "cuotasCanceladas": 3,
    "fechaPagoFormateada": "21/01/2025 15:35",
    "analistaNombre": "Ana García",
    "prestamoActualizado": {
      "prestamoId": 1,
      "estado": "COMPLETADO",
    "saldoPendiente": 0.00,    ? CRÍTICO: DEBE SER 0
      "cuotasPendientes": 0,       ? CRÍTICO: DEBE SER 0
      "totalCuotas": 3
    }
  }
}
```

### 2.4 VALIDACIÓN CRÍTICA: Verificar Estados Después

```bash
GET https://localhost:7280/api/pagos/1/saldos
Authorization: Bearer ANALISTA_TOKEN

# VERIFICAR:
? estadoPrestamo = "COMPLETADO" (cambió de ACTIVO)
? saldoCapitalPendiente = 0.00 (era 45000)
? cuotasPendientes = 0 (todas pagadas)
? totalPagado = 50050.00
? Todas las cuotas: Estado = "Pagada", MontoPagado = MontoTotal
```

### 2.5 VALIDACIÓN en BD (Query Verificación)

```sql
-- Verificar préstamo está COMPLETADO
SELECT Id, SaldoPendiente, Estado, FechaCierre
FROM Prestamos
WHERE Id = 1;

-- Expected: SaldoPendiente = 0.00, Estado = 'COMPLETADO', FechaCierre = NOT NULL

-- Verificar pagos registrados
SELECT Id, PrestamoId, Tipo, Monto, MontoCapital, MontoPenalidad, Estado
FROM Pagos
WHERE PrestamoId = 1
ORDER BY FechaPago DESC;

-- Expected: 2 registros
-- 1. Tipo='ABONO_CAPITAL', Estado='COMPLETADO'
-- 2. Tipo='PAGO_ANTICIPADO', Estado='COMPLETADO', MontoPenalidad=2250

-- Verificar cuotas todas PAGADAS
SELECT Id, NumeroCuota, MontoPrincipal, MontoInteres, MontoTotal, MontoPagado, MontoMoraAcumulada, Estado
FROM Cuotas
WHERE PrestamoId = 1
ORDER BY NumeroCuota;

-- Expected: TODAS con Estado='Pagada', MontoPagado=MontoTotal, MontoMoraAcumulada=0
```

---

## Validaciones Críticas

### ? Abono a Capital

```
1. Préstamo sigue ACTIVO después:
   SELECT Estado FROM Prestamos WHERE Id = 1
   ? Esperado: ACTIVO

2. Saldo se redujo correctamente:
   SELECT SaldoPendiente FROM Prestamos WHERE Id = 1
   ? Esperado: 50000 - 5000 = 45000

3. Pago registrado con tipo correcto:
   SELECT Tipo FROM Pagos WHERE PrestamoId = 1
   ? Esperado: ABONO_CAPITAL

4. Sin penalidad:
   SELECT MontoPenalidad FROM Pagos WHERE PrestamoId = 1 AND Tipo = 'ABONO_CAPITAL'
   ? Esperado: 0.00

5. Cuota actualizada:
   SELECT MontoPagado FROM Cuotas WHERE PrestamoId = 1 AND NumeroCuota = 1
   ? Esperado: 5000 (o 6000 si se pagó completa)
```

### ? Pago Anticipado

```
1. Préstamo COMPLETADO:
   SELECT Estado FROM Prestamos WHERE Id = 1
   ? Esperado: COMPLETADO

2. Saldo = 0:
   SELECT SaldoPendiente FROM Prestamos WHERE Id = 1
   ? Esperado: 0.00

3. Fecha de cierre registrada:
   SELECT FechaCierre FROM Prestamos WHERE Id = 1
   ? Esperado: NOT NULL

4. TODAS las cuotas PAGADAS:
   SELECT COUNT(*) FROM Cuotas WHERE PrestamoId = 1 AND Estado != 'Pagada'
 ? Esperado: 0 (ninguna pendiente)

5. Mora = 0 en todas las cuotas:
   SELECT SUM(MontoMoraAcumulada) FROM Cuotas WHERE PrestamoId = 1
   ? Esperado: 0.00

6. Pago anticipado registrado:
   SELECT Tipo FROM Pagos WHERE PrestamoId = 1 AND Tipo = 'PAGO_ANTICIPADO'
   ? Esperado: 1 registro con PAGO_ANTICIPADO

7. Penalidad aplicada:
 SELECT MontoPenalidad FROM Pagos WHERE PrestamoId = 1 AND Tipo = 'PAGO_ANTICIPADO'
   ? Esperado: 2250.00 (5% de 45000)

8. Notificación enviada al cliente:
   SELECT * FROM Notificaciones WHERE UsuarioId = 1 ORDER BY FechaCreacion DESC
   ? Esperado: 1 notificación reciente sobre pago anticipado
```

---

## Troubleshooting

### Error: "pagoProvisionalId es requerido"

```
? Problema: Olvidaste incluir pagoProvisionalId en el POST

? Solución:
1. Primero: GET /calculo-anticipado
2. Copiar el pagoProvisionalId de la response
3. Incluirlo en el POST /pago-anticipado
```

### Error: "Préstamo no encontrado"

```
? Problema: PrestamoId no existe en BD

? Solución:
1. Verificar que creaste el préstamo en la BD
2. Usar un ID que exista: SELECT Id FROM Prestamos
3. Asegúrate de que el préstamo está en estado ACTIVO
```

### Error: "El monto no cubre el total a pagar"

```
? Problema: montoPagado < totalAPagar

? Solución:
1. Calcular pago anticipado nuevamente
2. Usar el totalAPagar de la response
3. En el POST, montoPagado debe ser >= totalAPagar
```

### El saldo no se actualiza en tiempo real

```
? Problema: Frontend cachea datos antiguos

? Solución:
1. Frontend debe hacer GET /saldos después de POST
2. No cachear datos más de 30 segundos
3. Usar estado local (useState) en React
4. Refrescar lista de préstamos después de cambios
```

### Cuota no se marca como PAGADA

```
? Problema: MontoPagado no alcanza MontoTotal

? Solución:
1. Verificar: MontoPagado >= MontoTotal
2. En BD: UPDATE Cuotas SET Estado = 'Pagada' WHERE MontoPagado >= MontoTotal
3. El código recalcula en tiempo real
```

---

## Checklist de Testing

```
[ ] Abono a Capital
  [ ] Validar préstamo ACTIVO antes
  [ ] Validar saldo se reduce
  [ ] Validar pago registrado (sin penalidad)
  [ ] Validar cuota actualizada
  [ ] Validar notificación enviada
  [ ] Validar préstamo sigue ACTIVO

[ ] Pago Anticipado
  [ ] Calcular sin ejecutar
  [ ] Guardar pagoProvisionalId
  [ ] Ejecutar con pagoProvisionalId
  [ ] Validar saldo = 0
[ ] Validar estado = COMPLETADO
  [ ] Validar TODAS las cuotas PAGADAS
  [ ] Validar mora = 0 en todas
  [ ] Validar fecha cierre registrada
  [ ] Validar notificación enviada
  [ ] Validar cliente puede nuevo préstamo

[ ] Validaciones de Error
  [ ] Abono en préstamo COMPLETADO ? Error
  [ ] Pago sin pagoProvisionalId ? Error
  [ ] Monto < totalAPagar ? Error
  [ ] Préstamo no existe ? Error 404
```

---

**Próximo paso:** Ejecutar tests y documentar resultados

