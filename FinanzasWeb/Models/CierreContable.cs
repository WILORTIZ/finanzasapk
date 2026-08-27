using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinanzasWeb.Models
{
    public class CierreContable
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string FolioCierre { get; set; } = string.Empty; // RF-CIERRE-YYYY-MM-Q1/Q2

        public DateTime FechaCierre { get; set; } = DateTime.Now;

        [Required]
        [StringLength(50)]
        public string TipoCierre { get; set; } = "Quincenal"; // Quincenal, Mensual

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalActivos { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPasivos { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PatrimonioNeto { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal LiquidezDisponible { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalIngresosPeriodo { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalGastosPeriodo { get; set; }

        [StringLength(2000)]
        public string DictamenAuditoria { get; set; } = string.Empty;

        [StringLength(100)]
        public string EstadoAuditoria { get; set; } = "Aprobado"; // Conciliación Perfecta, Con Desviación
    }
}
