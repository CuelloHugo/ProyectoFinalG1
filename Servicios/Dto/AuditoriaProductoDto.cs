using System.ComponentModel.DataAnnotations;

namespace Servicios.Dto
{
    /// <summary>
    /// DTO para registrar cambios en productos de préstamo (auditoría).
    /// Solo el SuperAdmin puede modificar tasas de interés.
    /// </summary>
    public class AuditoriaProductoDto
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public string NombreProducto { get; set; } = string.Empty;
        
        // Usuario que realizó el cambio
        public int UsuarioId { get; set; }
        public string UsuarioEmail { get; set; } = string.Empty;
        public string UsuarioNombre { get; set; } = string.Empty;
     
        // Tipo de cambio realizado
        public string TipoCambio { get; set; } = string.Empty; // "TasaInteres", "Activacion", "Desactivacion"
        
        // Valores
        public string CampoModificado { get; set; } = string.Empty;
        public string ValorAnterior { get; set; } = string.Empty;
        public string ValorNuevo { get; set; } = string.Empty;
        
     // Fecha del cambio
        public DateTime FechaCambio { get; set; }
        
 // Descripción del cambio
        public string Descripcion { get; set; } = string.Empty;
    }

    // NOTA: ModificarTasaDto y CambiarEstadoProductoDto estan definidos en ProductoPrestamoDto.cs

 /// <summary>
 /// DTO con informacion resumida del producto para el frontend
  /// </summary>
    public class ProductoPrestamoResumenDto
    {
      public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
     public string Descripcion { get; set; } = string.Empty;
        
  public decimal Monto { get; set; }
      public string MontoFormateado => $"RD$ {Monto:N2}";
        
        public string TipoPago { get; set; } = string.Empty;
   public int PeriodicidadDias { get; set; }
        
        public int Cuotas { get; set; }
        public decimal ValorCuota { get; set; }
 public string ValorCuotaFormateado => $"RD$ {ValorCuota:N2}";
        
      public decimal TasaInteres { get; set; }
        public string TasaInteresFormateada => $"{TasaInteres:N2}%";
        public decimal TasaMora { get; set; }
        public string TasaMoraFormateada => TasaMora >= 1 ? $"{TasaMora:N0}%" : $"{TasaMora * 100:N0}%";
    
     public decimal GananciaTotal { get; set; }
        public string GananciaTotalFormateada => $"RD$ {GananciaTotal:N2}";
        
        public decimal TotalAPagar => Monto + GananciaTotal;
    public string TotalAPagarFormateado => $"RD$ {TotalAPagar:N2}";
        
        public decimal MoraEstimadaPorCuota => TasaMora >= 1 ? ValorCuota * (TasaMora / 100) : ValorCuota * TasaMora;
        public string MoraEstimadaFormateada => $"RD$ {MoraEstimadaPorCuota:N2}";
        
        public bool EsActivo { get; set; }
        public bool EsProductoBase { get; set; }
    }

    /// <summary>
    /// DTO para mostrar el cálculo en tiempo real al cliente
    /// </summary>
  public class CalculoPrestamoDto
    {
        public int ProductoId { get; set; }
        public string NombreProducto { get; set; } = string.Empty;
        
    public decimal MontoSolicitado { get; set; }
   public string MontoFormateado => $"RD$ {MontoSolicitado:N2}";
      
        public decimal TasaInteres { get; set; }
        public decimal GananciaSinMora { get; set; }
        public string GananciaSinMoraFormateada => $"RD$ {GananciaSinMora:N2}";
 
        public decimal TotalAPagar { get; set; }
        public string TotalAPagarFormateado => $"RD$ {TotalAPagar:N2}";
    
        public int NumeroCuotas { get; set; }
        public decimal ValorCuota { get; set; }
        public string ValorCuotaFormateado => $"RD$ {ValorCuota:N2}";
 public string TipoPago { get; set; } = string.Empty;
        
        public decimal TasaMora { get; set; }
     public string PorcentajeMora => TasaMora >= 1 ? $"{TasaMora:N0}%" : $"{TasaMora * 100:N0}%";
        public decimal MoraPorCuotaVencida { get; set; }
        public string MoraPorCuotaFormateada => $"RD$ {MoraPorCuotaVencida:N2}";
  
        public decimal MoraMaximaPosible => MoraPorCuotaVencida * NumeroCuotas;
        public string MoraMaximaFormateada => $"RD$ {MoraMaximaPosible:N2}";
        public decimal TotalConMoraMaxima => TotalAPagar + MoraMaximaPosible;
public string TotalConMoraMaximaFormateado => $"RD$ {TotalConMoraMaxima:N2}";
    }
}
