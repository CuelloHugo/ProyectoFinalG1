using System.ComponentModel.DataAnnotations;

// Asumimos que esta clase está en tu carpeta Servicios.Dto o Infrastructure.Data.DTOs.Finanzas

public class UpdateBalanceDto
{
    /// <summary>
    /// Monto a aplicar al saldo de la cuenta.
    /// Debe ser positivo para un depósito (crédito) y negativo para un retiro (débito).
    /// </summary>
    [Required(ErrorMessage = "El monto es obligatorio.")]
    [Range(0.01, (double)decimal.MaxValue, ErrorMessage = "El monto debe ser mayor que cero o negativo si es un retiro.")]
    public decimal Amount { get; set; }

    /// <summary>
    /// Tipo de transacción o descripción del movimiento (Ej: "Depósito Manual", "Retiro por Cajero", "Ajuste de Saldo").
    /// </summary>
    [MaxLength(100)]
    public string? TransactionType { get; set; }
}
