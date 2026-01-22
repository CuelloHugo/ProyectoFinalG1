# Script PowerShell: Aplicar migración FechaVencimiento
# Este script aplica automáticamente la migración a la base de datos

Write-Host "??????????????????????????????????????????????????????????" -ForegroundColor Cyan
Write-Host "?  MIGRACIÓN: Agregar FechaVencimiento a Cuotas        ?" -ForegroundColor Cyan
Write-Host "??????????????????????????????????????????????????????????" -ForegroundColor Cyan
Write-Host ""

$projectPath = "C:\Users\hugoc\OneDrive\Desktop\ProyectoFinalG1"
$databaseName = "ProyectoFinalG1"

Write-Host "?? Ruta del proyecto: $projectPath" -ForegroundColor Yellow
Write-Host ""

# Cambiar al directorio del proyecto
Set-Location $projectPath

Write-Host "?? Paso 1: Construir solución..." -ForegroundColor Yellow
dotnet build
if ($LASTEXITCODE -ne 0) {
    Write-Host "? Error en compilación. Abortando..." -ForegroundColor Red
    exit 1
}
Write-Host "? Compilación exitosa" -ForegroundColor Green
Write-Host ""

Write-Host "?? Paso 2: Crear migración..." -ForegroundColor Yellow
dotnet ef migrations add AgregarFechaVencimientoACuota -p Datos -s ProyectoFinalG1
if ($LASTEXITCODE -ne 0) {
    Write-Host "??  Advertencia: La migración podría no haberse creado" -ForegroundColor Yellow
}
Write-Host "? Migración creada/verificada" -ForegroundColor Green
Write-Host ""

Write-Host "?? Paso 3: Aplicar migración a BD..." -ForegroundColor Yellow
dotnet ef database update -p Datos -s ProyectoFinalG1
if ($LASTEXITCODE -ne 0) {
    Write-Host "? Error al actualizar base de datos" -ForegroundColor Red
    exit 1
}
Write-Host "? Base de datos actualizada" -ForegroundColor Green
Write-Host ""

Write-Host "? ¡Migración completada exitosamente!" -ForegroundColor Green
Write-Host ""
Write-Host "Para verificar:" -ForegroundColor Cyan
Write-Host "1. Abre SQL Server Management Studio" -ForegroundColor Gray
Write-Host "2. Conecta a: $databaseName" -ForegroundColor Gray
Write-Host "3. Ejecuta: SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='Cuotas' AND COLUMN_NAME='FechaVencimiento'" -ForegroundColor Gray
