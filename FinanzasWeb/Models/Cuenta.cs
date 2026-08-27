using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinanzasWeb.Models
{
    public class Cuenta
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string TipoCuenta { get; set; } = string.Empty; // Efectivo, BilleteraDigital, CuentaAhorros, CuentaRemunerada, Banco

        [Column(TypeName = "decimal(18,2)")]
        public decimal SaldoActual { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? TasaRendimientoAnual { get; set; } // Ej: 5.00% para Ualá

        public bool EsExentaGMF { get; set; } // Gravamen Movimientos Financieros (4x1000)

        [StringLength(50)]
        public string? NumeroCuenta { get; set; }

        public bool Activa { get; set; } = true;

        [StringLength(20)]
        public string ColorHex { get; set; } = "#10B981";

        [StringLength(50)]
        public string Icono { get; set; } = "bi-wallet2";
    }
}
