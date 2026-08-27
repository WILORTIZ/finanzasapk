using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinanzasWeb.Models
{
    public class PresupuestoPeriodo
    {
        [Key]
        public int Id { get; set; }

        public int Anio { get; set; }

        public int Mes { get; set; }

        public int Quincena { get; set; } // 1 (días 1-15) o 2 (días 16-30/31)

        public int CategoriaId { get; set; }
        [ForeignKey("CategoriaId")]
        public Categoria? Categoria { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MontoPresupuestado { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MontoEjecutado { get; set; }

        [StringLength(200)]
        public string? NotaAuditoria { get; set; }
    }
}
