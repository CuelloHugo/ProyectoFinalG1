-- =====================================================
-- SCRIPT: Actualizar usuarios existentes con Estado = 'Activo'
-- Ejecutar después de la migración PerfilUsuarioCompleto
-- =====================================================

-- Actualizar usuarios que tienen Estado vacío o NULL
UPDATE Usuarios 
SET Estado = 'Activo' 
WHERE Estado = '' OR Estado IS NULL;

-- Verificar la actualización
SELECT Id, Email, Nombre, Apellido, Estado, FechaActualizacion 
FROM Usuarios;

PRINT 'Usuarios actualizados correctamente con Estado = Activo';
