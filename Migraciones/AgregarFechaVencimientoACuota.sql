-- Migración: Agregar columna FechaVencimiento a tabla Cuotas
-- Si la columna ya existe, no hace nada
-- Descomentar y ejecutar en SQL Server Management Studio

/*
IF NOT EXISTS (
    SELECT 1 
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'Cuotas' 
    AND COLUMN_NAME = 'FechaVencimiento'
)
BEGIN
    ALTER TABLE [Cuotas]
    ADD [FechaVencimiento] DATETIME2 NOT NULL DEFAULT GETUTCDATE();
    
    PRINT 'Columna FechaVencimiento agregada a tabla Cuotas';
END
ELSE
BEGIN
    PRINT 'La columna FechaVencimiento ya existe en tabla Cuotas';
END
*/

-- O si prefieres una versión más simple:
ALTER TABLE [Cuotas]
ADD [FechaVencimiento] DATETIME2 NOT NULL DEFAULT GETUTCDATE();

-- Verificar que se agregó correctamente
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Cuotas'
AND COLUMN_NAME = 'FechaVencimiento';
