using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinanzasWeb.Models
{
    public class CuentaPorCobrar
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Deudor { get; set; } = string.Empty; // Jhoana, Gerson, Pahola, Marlin

        [Required]
        [StringLength(200)]
        public string Concepto { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal MontoTotalPrestado { get; set; } = 0.00m;

        [Column(TypeName = "decimal(18,2)")]
        public decimal MontoTotalAbonado { get; set; } = 0.00m;

        [Column(TypeName = "decimal(18,2)")]
        public decimal SaldoPendiente { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public DateTime? FechaUltimoMovimiento { get; set; }

        [StringLength(50)]
        public string Estado { get; set; } = "Activa"; // Activa, Pagada, Cancelada

        [StringLength(50)]
        public string? TelefonoContacto { get; set; }

        public int? TotalCuotas { get; set; } // Número total de cuotas acordadas (ej. 3, 6, 12)

        public int? CuotasPagadas { get; set; } = 0; // Número de cuotas que ya ha cancelado

        public DateTime? FechaVencimiento { get; set; } // Fecha límite / vencimiento de la próxima cuota a cobrar

        [StringLength(30)]
        public string? FrecuenciaPago { get; set; } = "Mensual"; // Mensual, Quincenal, Semanal, Único

        [StringLength(200)]
        public string? Observacion { get; set; }

        public ICollection<Movimiento> Movimientos { get; set; } = new List<Movimiento>();
    }
}
