namespace Servicios.Dto
{
  public class CuentaBancariaDto
    {
  public int Id { get; set; }
 public int UsuarioId { get; set; }
    public string NumeroCuenta { get; set; } = string.Empty;
   public string NombreBanco { get; set; } = string.Empty;
  public decimal Saldo { get; set; }
        public DateTime? FechaRegistro { get; set; }
     public string Estado { get; set; } = "Activa";
    }
}
