-- =======================================================================
-- ACTUALIZAR PENALIDAD POR PAGO ANTICIPADO EN PRODUCTOS EXISTENTES
-- =======================================================================
-- 
-- FORMATO: Valores ENTEROS (0-100)
-- Ejemplo: 5 = 5%, 10 = 10%
-- 
-- =======================================================================

-- Paso 1: Actualizar campos enteros basados en decimales existentes
UPDATE ProductosPrestamos 
SET TasaMoraEntero = CASE 
    WHEN TasaMora >= 1 THEN CAST(TasaMora AS INT)
    ELSE CAST(TasaMora * 100 AS INT) 
END,
PenalidadPagoAnticipadoEntero = CASE 
    WHEN PenalidadPagoAnticipado >= 1 THEN CAST(PenalidadPagoAnticipado AS INT)
    ELSE CAST(PenalidadPagoAnticipado * 100 AS INT) 
END;

-- Paso 2: Establecer penalidad del 5% por defecto para productos que tienen 0
UPDATE ProductosPrestamos
SET PenalidadPagoAnticipado = 0.05, 
    PenalidadPagoAnticipadoEntero = 5
WHERE PenalidadPagoAnticipadoEntero = 0 OR PenalidadPagoAnticipadoEntero IS NULL;

-- Paso 3: Establecer tasa de mora del 5% por defecto para productos que tienen 0
UPDATE ProductosPrestamos
SET TasaMora = 0.05, 
    TasaMoraEntero = 5
WHERE TasaMoraEntero = 0 OR TasaMoraEntero IS NULL;

-- =======================================================================
-- CONFIGURAR PENALIDADES PERSONALIZADAS POR TIPO DE PRODUCTO
-- =======================================================================

-- Prestamos Diarios: penalidad del 3% (menor riesgo, plazo corto)
UPDATE ProductosPrestamos
SET PenalidadPagoAnticipado = 0.03, PenalidadPagoAnticipadoEntero = 3
WHERE TipoPago = 'Diario';

-- Prestamos Semanales: penalidad del 4%
UPDATE ProductosPrestamos
SET PenalidadPagoAnticipado = 0.04, PenalidadPagoAnticipadoEntero = 4
WHERE TipoPago = 'Semanal';

-- Prestamos Quincenales: penalidad del 5%
UPDATE ProductosPrestamos
SET PenalidadPagoAnticipado = 0.05, PenalidadPagoAnticipadoEntero = 5
WHERE TipoPago = 'Quincenal';

-- Prestamos Mensuales: penalidad del 6% (mayor plazo, mayor penalidad)
UPDATE ProductosPrestamos
SET PenalidadPagoAnticipado = 0.06, PenalidadPagoAnticipadoEntero = 6
WHERE TipoPago = 'Mensual';

-- =======================================================================
-- VERIFICAR LA ACTUALIZACION
-- =======================================================================

SELECT 
    Id,
    Nombre,
    TipoPago,
    FORMAT(Monto, 'N2') AS MontoFormateado,
    CONCAT(TasaInteres, '%') AS TasaInteres,
    TasaMoraEntero AS TasaMoraPct,
    CONCAT(TasaMoraEntero, '%') AS TasaMoraTexto,
    PenalidadPagoAnticipadoEntero AS PenalidadPct,
    CONCAT(PenalidadPagoAnticipadoEntero, '%') AS PenalidadTexto,
    CASE WHEN EsActivo = 1 THEN 'Activo' ELSE 'Inactivo' END AS Estado
FROM ProductosPrestamos
ORDER BY Id;

-- =======================================================================
-- INFORMACION IMPORTANTE
-- =======================================================================
-- 
-- CAMPOS EN LA BASE DE DATOS:
-- - TasaMoraEntero: Valor entero (5 = 5%)
-- - TasaMora: Valor decimal (0.05 = 5%) [compatibilidad]
-- - PenalidadPagoAnticipadoEntero: Valor entero (5 = 5%)
-- - PenalidadPagoAnticipado: Valor decimal (0.05 = 5%) [compatibilidad]
--
-- PENALIDAD POR PAGO ANTICIPADO:
-- - Se aplica cuando el cliente paga todo el prestamo antes de tiempo
-- - Se calcula sobre el CAPITAL PENDIENTE
-- - Ejemplo: Si quedan RD$ 10,000 de capital y la penalidad es 5%:
--   Penalidad = RD$ 10,000 x 0.05 = RD$ 500
--
-- VALORES RECOMENDADOS:
-- - Diario: 3% (prestamos cortos, bajo riesgo de perdida de intereses)
-- - Semanal: 4%
-- - Quincenal: 5%
-- - Mensual: 6% (prestamos largos, mayor perdida de intereses)
--
-- API ENDPOINTS:
-- PUT /api/productos/{id}/penalidad
-- Body: { "nuevaPenalidad": 5, "motivo": "Ajuste de politica" }
--
-- El frontend envia valores enteros (5 = 5%)
-- El backend los normaliza automaticamente
--
-- =======================================================================
