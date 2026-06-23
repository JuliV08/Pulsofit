using System.ComponentModel.DataAnnotations;

namespace Pulsofit.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El usuario es obligatorio")]
        [StringLength(100)]
        [Display(Name = "Usuario")]
        public string NombreUsuario { get; set; } = string.Empty;

        [StringLength(200)]
        public string Contrasena { get; set; } = string.Empty;

        [Display(Name = "Rol")]
        public int? RolId { get; set; }

        public string? NombreRol { get; set; }
    }
}
