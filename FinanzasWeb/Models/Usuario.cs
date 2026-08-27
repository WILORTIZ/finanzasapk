using System.ComponentModel.DataAnnotations;

namespace FinanzasWeb.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string NombreUsuario { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string PasswordHash { get; set; } = string.Empty;

        [StringLength(100)]
        public string NombreCompleto { get; set; } = string.Empty;

        [StringLength(50)]
        public string Rol { get; set; } = "Administrador";

        public DateTime? UltimoAcceso { get; set; }

        public bool Activo { get; set; } = true;
    }
}
