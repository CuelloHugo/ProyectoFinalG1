using System.ComponentModel.DataAnnotations;

namespace Datos
{
        // Almacena la referencia a los archivos subidos por el cliente (cédula, comprobante de ingreso, etc.)
        public class Documento
        {
            public int Id { get; set; }

            // RELACIÓN CON EL PRÉSTAMO
            [Required]
            public int PrestamoId { get; set; }
            public virtual Prestamo? Prestamo { get; set; } // El préstamo al que pertenece este documento

            // DATOS DE IDENTIFICACIÓN
            [Required]
            [MaxLength(50)]
            public string Tipo { get; set; } = string.Empty; // Ej: "Cedula_Frontal", "Comprobante_Salario", "Recibo_Publico"

            [Required]
            [MaxLength(255)]
            public string NombreArchivo { get; set; } = string.Empty; // Nombre original del archivo (ej: 'mi_cedula.pdf')

            [Required]
            [MaxLength(1024)]
            public string Url { get; set; } = string.Empty; // URL donde está almacenado el archivo (S3, Azure Blob, etc.)

            // METADATOS DEL ARCHIVO
            [Required]
            public long TamanoBytes { get; set; } // Tamaño del archivo

            [Required]
            [MaxLength(100)]
            public string TipoMime { get; set; } = string.Empty; // Tipo MIME del archivo (ej: 'application/pdf', 'image/jpeg')

           //public DateTime FechaSubida { get; set; } = DateTime.UtcNow;
        }
}

