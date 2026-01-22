# ?? Ejemplos cURL - Pago Anticipado

**Base URL:** `http://localhost:5001`

---

## 1?? Obtener Saldos del Préstamo

```bash
curl -X GET http://localhost:5001/api/pagos/1/saldos \
  -H "Authorization: Bearer {TOKEN_JWT}" \
  -H "Content-Type: application/json"
```

**Respuesta esperada:** 200 OK con desglose de saldos

---

## 2?? Calcular Pago Anticipado

```bash
curl -X GET http://localhost:5001/api/pagos/1/calculo-anticipado \
  -H "Authorization: Bearer {TOKEN_JWT}" \
  -H "Content-Type: application/json"
```

**Respuesta esperada:** 200 OK con:
- `puedeRealizarPago: true`
- `calculo.pagoProvisionalId` (guardar para confirmar)
- `calculo.totalAPagar` (monto a pagar)

---

## 3?? Ejecutar Pago Anticipado

```bash
curl -X POST http://localhost:5001/api/pagos/pago-anticipado \
  -H "Authorization: Bearer {TOKEN_ANALISTA_JWT}" \
  -H "Content-Type: application/json" \
  -d '{
    "prestamoId": 1,
    "pagoProvisionalId": 42,
    "montoPagado": 12800.00,
    "metodoPago": "Transferencia",
    "referencia": "TRF-20250121-001",
    "comentarios": "Pago anticipado ejecutado por cliente"
  }'
```

**Respuesta esperada:** 200 OK con:
- `success: true`
- `resultado.prestamoActualizado.estado: "COMPLETADO"`
- `resultado.totalPagado: 12800.00`

---

## 4?? Obtener Opciones de Pago

```bash
curl -X GET http://localhost:5001/api/pagos/1/opciones \
  -H "Authorization: Bearer {TOKEN_JWT}" \
  -H "Content-Type: application/json"
```

**Respuesta esperada:** 200 OK con opciones disponibles

---

## ?? Errores Comunes

### Error: 404 Préstamo No Encontrado

```bash
curl -X GET http://localhost:5001/api/pagos/999/calculo-anticipado \
  -H "Authorization: Bearer {TOKEN_JWT}"

# Respuesta: {"success": false, "message": "Préstamo no encontrado."}
```

**Solución:** Verificar que el prestamoId sea correcto

### Error: 400 Monto Insuficiente

```bash
curl -X POST http://localhost:5001/api/pagos/pago-anticipado \
  -H "Authorization: Bearer {TOKEN_JWT}" \
  -H "Content-Type: application/json" \
  -d '{
    "prestamoId": 1,
    "pagoProvisionalId": 42,
    "montoPagado": 10000.00
  }'

# Respuesta: {"success": false, "message": "El monto recibido no cubre el total..."}
```

**Solución:** Usar exactamente `calculo.totalAPagar`

### Error: 403 Permiso Denegado

```bash
# Cliente intenta confirmar pago (NO PERMITIDO)
curl -X POST http://localhost:5001/api/pagos/pago-anticipado \
  -H "Authorization: Bearer {TOKEN_CLIENTE_JWT}" \
  -H "Content-Type: application/json" \
  -d '{...}'

# Respuesta: 403 Forbidden
```

**Solución:** Solo analistas/superadmin pueden confirmar. Cliente solo calcula.

### Error: 409 Pago Provisional Inválido

```bash
# Pagar dos veces con mismo pagoProvisionalId
curl -X POST http://localhost:5001/api/pagos/pago-anticipado \
  -H "Authorization: Bearer {TOKEN_JWT}" \
  -H "Content-Type: application/json" \
  -d '{
 "prestamoId": 1,
    "pagoProvisionalId": 42,
    "montoPagado": 12800.00
  }'

# Primera vez: 200 OK
# Segunda vez: {"success": false, "message": "El pago provisional ya fue procesado..."}
```

**Solución:** Calcular nuevamente para obtener nuevo pagoProvisionalId

---

## ?? Cómo Obtener el Token JWT

### 1. Registro

```bash
curl -X POST http://localhost:5001/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "nombre": "Juan",
 "apellido": "Pérez",
    "email": "juan@example.com",
    "password": "Password123!",
  "numeroIdentidad": "123456789"
  }'
```

### 2. Login

```bash
curl -X POST http://localhost:5001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
  "email": "juan@example.com",
    "password": "Password123!"
  }'

# Respuesta: {"token": "eyJhbGciOiJIUzI1NiIs..."}
```

### 3. Guardar el Token

```bash
export TOKEN="eyJhbGciOiJIUzI1NiIs..."

# Usar en requests
curl -X GET http://localhost:5001/api/pagos/1/saldos \
  -H "Authorization: Bearer $TOKEN"
```

---

## ?? Flujo Completo (Ejemplo Real)

### Paso 1: Cliente Calcula

```bash
CLIENTE_TOKEN="eyJhbGciOiJIUzI1NiIs..."

curl -X GET http://localhost:5001/api/pagos/1/calculo-anticipado \
  -H "Authorization: Bearer $CLIENTE_TOKEN" | jq '.calculo | {pagoProvisionalId, totalAPagar, totalAPagarFormateado}'

# Output:
# {
#"pagoProvisionalId": 42,
#   "totalAPagar": 12800,
#   "totalAPagarFormateado": "RD$ 12,800.00"
# }
```

### Paso 2: Analista Confirma

```bash
ANALISTA_TOKEN="eyJhbGciOiJIUzI1NiIs..."
PAGO_PROVISIONAL_ID=42
MONTO_TOTAL=12800.00

curl -X POST http://localhost:5001/api/pagos/pago-anticipado \
  -H "Authorization: Bearer $ANALISTA_TOKEN" \
  -H "Content-Type: application/json" \
  -d "{
    \"prestamoId\": 1,
    \"pagoProvisionalId\": $PAGO_PROVISIONAL_ID,
    \"montoPagado\": $MONTO_TOTAL,
  \"metodoPago\": \"Transferencia\",
    \"referencia\": \"TRF-$(date +%s)\"
  }" | jq '.resultado | {prestamoId, estadoPrestamoNuevo, totalPagado, fechaCierre}'

# Output:
# {
#   "prestamoId": 1,
#   "estadoPrestamoNuevo": "COMPLETADO",
#   "totalPagado": 12800,
#   "fechaCierre": "2025-01-21T15:30:00Z"
# }
```

### Paso 3: Verificar Cierre

```bash
curl -X GET http://localhost:5001/api/pagos/1/saldos \
  -H "Authorization: Bearer $CLIENTE_TOKEN" | jq '.saldos | {estadoPrestamo, saldoCapitalPendiente, saldoInteresPendiente, cuotasPendientes}'

# Output:
# {
#   "estadoPrestamo": "COMPLETADO",
#   "saldoCapitalPendiente": 0,
#   "saldoInteresPendiente": 0,
#"cuotasPendientes": 0
# }
```

---

## ??? PowerShell Script Completo

```powershell
# Variables
$baseUrl = "http://localhost:5001"
$prestamoId = 1

# Paso 1: Login Cliente
Write-Host "1. Logueando cliente..." -ForegroundColor Cyan
$loginResponse = Invoke-RestMethod -Uri "$baseUrl/api/auth/login" -Method POST -ContentType "application/json" -Body '{
  "email": "cliente@example.com",
  "password": "Password123!"
}'
$clienteToken = $loginResponse.token

# Paso 2: Calcular Pago
Write-Host "2. Calculando pago anticipado..." -ForegroundColor Cyan
$calculoResponse = Invoke-RestMethod -Uri "$baseUrl/api/pagos/$prestamoId/calculo-anticipado" -Method GET -Headers @{
  "Authorization" = "Bearer $clienteToken"
}
$pagoProvisionalId = $calculoResponse.calculo.pagoProvisionalId
$totalAPagar = $calculoResponse.calculo.totalAPagar

Write-Host "   Monto a pagar: $totalAPagar" -ForegroundColor Green

# Paso 3: Login Analista
Write-Host "3. Logueando analista..." -ForegroundColor Cyan
$analista Login = Invoke-RestMethod -Uri "$baseUrl/api/auth/login" -Method POST -ContentType "application/json" -Body '{
  "email": "analista@example.com",
  "password": "Password123!"
}'
$analistaToken = $analistaLoginResponse.token

# Paso 4: Ejecutar Pago
Write-Host "4. Ejecutando pago anticipado..." -ForegroundColor Cyan
$body = @{
  prestamoId = $prestamoId
  pagoProvisionalId = $pagoProvisionalId
  montoPagado = $totalAPagar
  metodoPago = "Transferencia"
  referencia = "TRF-$(Get-Date -Format 'yyyyMMddHHmmss')"
  comentarios = "Pago anticipado ejecutado"
} | ConvertTo-Json

$ejecResponse = Invoke-RestMethod -Uri "$baseUrl/api/pagos/pago-anticipado" -Method POST -ContentType "application/json" -Headers @{
  "Authorization" = "Bearer $analistaToken"
} -Body $body

if ($ejecResponse.success) {
  Write-Host "? Pago exitoso" -ForegroundColor Green
  Write-Host "   Estado: $($ejecResponse.resultado.estadoPrestamoNuevo)" -ForegroundColor Green
  Write-Host "   Total pagado: $($ejecResponse.resultado.totalPagado)" -ForegroundColor Green
} else {
  Write-Host "? Error: $($ejecResponse.message)" -ForegroundColor Red
}
```

---

**Última actualización:** 21 de Enero de 2025
