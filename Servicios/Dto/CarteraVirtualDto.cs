namespace Servicios.Dto
{
    public class CarteraVirtualDto
    {
        public int Id { get; set; }
        public string NumeroCarteraVirtual { get; set; } = string.Empty;
        public decimal Saldo { get; set; }
        public DateTime FechaActualizacion { get; set; }
    }
}
