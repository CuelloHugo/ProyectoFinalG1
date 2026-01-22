namespace Servicios.Dto
{
    public class HistorialPagosCuotasDto
    {
        public int PrestamoId { get; set; }

        public int TotalCuotas { get; set; }
        public int CuotasPagadas { get; set; }
        public int CuotasPendientes { get; set; }

        public decimal MontoPagado { get; set; }
        public decimal MontoRestante { get; set; }

        public decimal MoraTotalPagada { get; set; }
    }
}
