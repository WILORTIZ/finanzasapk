using System.ComponentModel.DataAnnotations;

namespace FinanzasWeb.Models
{
    public class Categoria
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Tipo { get; set; } = "GastoVariable"; // Ingreso, GastoFijo, GastoVariable, Deuda, Inversion, Transferencia

        [StringLength(50)]
        public string Icono { get; set; } = "bi-tag";

        [StringLength(20)]
        public string ColorHex { get; set; } = "#6B7280";

        public bool EsEsencial { get; set; } = false; // Para gastos vitales (alimentación, salud)
    }
}
