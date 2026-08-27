using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinanzasWeb.Models
{
    public class Movimiento
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Folio { get; set; } = string.Empty; // RF-YYYY-MM-XXX

        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required]
        [StringLength(200)]
        public string Concepto { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Valor { get; set; }

        [Required]
        [StringLength(50)]
        public string TipoMovimiento { get; set; } = "Gasto"; 
        // Ingreso, Gasto, AbonoDeuda, CobroCartera, PrestamoOtorgado, PrestamoRecibido, TransferenciaInterna, Rendimiento

        public int? CategoriaId { get; set; }
        [ForeignKey("CategoriaId")]
        public Categoria? Categoria { get; set; }

        public int? CuentaOrigenId { get; set; }
        [ForeignKey("CuentaOrigenId")]
        public Cuenta? CuentaOrigen { get; set; }

        public int? CuentaDestinoId { get; set; }
        [ForeignKey("CuentaDestinoId")]
        public Cuenta? CuentaDestino { get; set; }

        public int? DeudaId { get; set; }
        [ForeignKey("DeudaId")]
        public Deuda? Deuda { get; set; }

        public int? CuentaPorCobrarId { get; set; }
        [ForeignKey("CuentaPorCobrarId")]
        public CuentaPorCobrar? CuentaPorCobrar { get; set; }

        // Desglose de Abono a Cuota (Bifurcado)
        [Column(TypeName = "decimal(18,2)")]
        public decimal? ComponenteCapital { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? ComponenteInteres { get; set; }

        [StringLength(500)]
        public string? Observacion { get; set; }

        public bool Anulado { get; set; } = false;

        [StringLength(300)]
        public string? MotivoAnulacion { get; set; }

        public DateTime? FechaAnulacion { get; set; }

        [StringLength(50)]
        public string? UsuarioAnulacion { get; set; }
    }
}
