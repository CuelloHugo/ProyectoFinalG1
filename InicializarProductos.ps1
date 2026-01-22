# ???????????????????????????????????????????????????????????????
# Script para inicializar productos de préstamo
# Sistema de Préstamos Méndez - DaLuGo API
# ???????????????????????????????????????????????????????????????

$apiUrl = "https://localhost:7280"

Write-Host ""
Write-Host "  INICIALIZADOR DE PRODUCTOS DE PRESTAMO" -ForegroundColor Cyan
Write-Host "  =======================================" -ForegroundColor Cyan
Write-Host ""

# 1. Verificar API
Write-Host "1. Verificando API..." -ForegroundColor Yellow
try {
    $response = Invoke-RestMethod -Uri "$apiUrl/api/productos/estado" -Method Get -SkipCertificateCheck -TimeoutSec 5
    Write-Host "   API activa" -ForegroundColor Green
} catch {
    Write-Host "   API no responde. Ejecuta: dotnet run" -ForegroundColor Red
    exit 1
}

# 2. Inicializar productos
Write-Host ""
Write-Host "2. Inicializando productos..." -ForegroundColor Yellow
try {
    $init = Invoke-RestMethod -Uri "$apiUrl/api/productos/inicializar" -Method Get -SkipCertificateCheck
 Write-Host "   $($init.mensaje)" -ForegroundColor Green
} catch {
    Write-Host " Error: $($_.Exception.Message)" -ForegroundColor Red
}

# 3. Listar productos
Write-Host ""
Write-Host "3. Productos disponibles:" -ForegroundColor Yellow
try {
    $productos = Invoke-RestMethod -Uri "$apiUrl/api/productos" -Method Get -SkipCertificateCheck
    
    if ($productos.success -and $productos.total -gt 0) {
    Write-Host ""
foreach ($p in $productos.productos) {
Write-Host "   [$($p.id)] $($p.nombre)" -ForegroundColor White
            Write-Host "   Monto: RD$ $($p.monto.ToString('N2')) | $($p.cuotas) cuotas $($p.tipoPago.ToLower())es" -ForegroundColor Gray
  Write-Host "       Cuota: RD$ $($p.valorCuota.ToString('N2')) | Tasa: $($p.tasaInteres)%" -ForegroundColor Gray
    Write-Host ""
        }
        Write-Host "   Total: $($productos.total) productos activos" -ForegroundColor Green
    } else {
        Write-Host "   No hay productos" -ForegroundColor Yellow
    }
} catch {
    Write-Host "   Error: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host ""
Write-Host "  Endpoints:" -ForegroundColor Cyan
Write-Host "  - GET $apiUrl/api/productos" -ForegroundColor White
Write-Host "  - GET $apiUrl/swagger" -ForegroundColor White
Write-Host ""
