using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinanzasWeb.Models
{
    public class Deuda
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Acreedor { get; set; } = string.Empty; // Banco Agrario, Nubank, Don Diego, Denia, Jhoana, Papá, Paola

        [Required]
        [StringLength(50)]
        public string TipoDeuda { get; set; } = "PrestamoTradicional"; // PrestamoTradicional, TarjetaCredito, TerceroInformal, Familiar

        [Column(TypeName = "decimal(18,2)")]
        public decimal SaldoPendiente { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal CuotaMensualEstimada { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? TasaInteresAnual { get; set; }

        public int? TotalCuotas { get; set; }

        public int CuotasPagadas { get; set; } = 0;

        public int? DiaCorte { get; set; } // Día 20 para tarjeta Nubank

        [Column(TypeName = "decimal(18,2)")]
        public decimal? CupoTotal { get; set; } // 400.000 para tarjeta Nu

        [Column(TypeName = "decimal(18,2)")]
        public decimal? CupoDisponible { get; set; }

        public bool Activa { get; set; } = true;

        [StringLength(200)]
        public string? Observacion { get; set; }
    }
}
