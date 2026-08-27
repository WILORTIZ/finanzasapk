using System.ComponentModel.DataAnnotations;

namespace FinanzasWeb.Models.ViewModels
{
    public class MovimientoCreateVM
    {
        [Required(ErrorMessage = "El concepto es obligatorio")]
        public string Concepto { get; set; } = string.Empty;

        [Required(ErrorMessage = "El valor es obligatorio")]
        [Range(0.01, 100000000, ErrorMessage = "Ingrese un valor válido")]
        public decimal Valor { get; set; }

        [Required(ErrorMessage = "Seleccione el tipo de movimiento")]
        public string TipoMovimiento { get; set; } = "Gasto";

        public DateTime Fecha { get; set; } = DateTime.Now;

        public int? CategoriaId { get; set; }
        public int? CuentaOrigenId { get; set; }
        public int? CuentaDestinoId { get; set; }
        public int? DeudaId { get; set; }
        public int? CuentaPorCobrarId { get; set; }

        // Para abonos bifurcados
        public decimal? ComponenteCapital { get; set; }
        public decimal? ComponenteInteres { get; set; }

        public string? Observacion { get; set; }
    }

    public class TransferenciaVM
    {
        [Required(ErrorMessage = "Seleccione la cuenta origen")]
        public int CuentaOrigenId { get; set; }

        [Required(ErrorMessage = "Seleccione la cuenta destino")]
        public int CuentaDestinoId { get; set; }

        [Required(ErrorMessage = "El valor es obligatorio")]
        [Range(0.01, 100000000, ErrorMessage = "Ingrese un monto válido")]
        public decimal Valor { get; set; }

        public string Concepto { get; set; } = "Transferencia Interna de Fondos";
        public string? Observacion { get; set; }
    }

    public class AbonoDeudaVM
    {
        [Required]
        public int DeudaId { get; set; }

        [Required]
        public int CuentaOrigenId { get; set; }

        [Required]
        [Range(0.01, 100000000)]
        public decimal ValorTotal { get; set; }

        [Required]
        public decimal AbonoCapital { get; set; }

        [Required]
        public decimal PagoInteres { get; set; }

        public string Concepto { get; set; } = "Abono a Deuda";
        public string? Observacion { get; set; }
    }
}
