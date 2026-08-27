using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinanzasWeb.Models
{
    public class MantenimientoVehiculo
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Vehiculo { get; set; } = "Moto XR150L";

        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required]
        [StringLength(200)]
        public string Concepto { get; set; } = string.Empty; // Cambio de aceite, pastillas freno, revisión, pistón/cilindro

        [Column(TypeName = "decimal(18,2)")]
        public decimal Costo { get; set; }

        [StringLength(50)]
        public string TipoRegistro { get; set; } = "Ejecutado"; // Historico, Ejecutado

        public int? MovimientoId { get; set; }
        [ForeignKey("MovimientoId")]
        public Movimiento? Movimiento { get; set; }

        [StringLength(200)]
        public string? Trazabilidad { get; set; }
    }
}
