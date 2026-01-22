namespace Servicios.Dto
{
    public class DocumentoDto
    {
        public int Id { get; set; }

        public int PrestamoId { get; set; }

        public string Tipo { get; set; } = string.Empty;

        public string NombreArchivo { get; set; } = string.Empty;

        public string Url { get; set; } = string.Empty;

        public long TamanoBytes { get; set; }

        public string TipoMime { get; set; } = string.Empty;
    }
}
