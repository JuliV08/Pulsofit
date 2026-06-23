using System.ComponentModel.DataAnnotations;

namespace Pulsofit.Models
{
    public class Vehiculo
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "La marca es obligatoria")]
        [StringLength(50)]
        [Display(Name = "Marca")]
        public string Marca { get; set; } = string.Empty;

        [Required(ErrorMessage = "El modelo es obligatorio")]
        [StringLength(50)]
        [Display(Name = "Modelo")]
        public string Modelo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El año es obligatorio")]
        [Range(1900, 2100, ErrorMessage = "Año inválido")]
        [Display(Name = "Año")]
        public int Anio { get; set; }

        [Required(ErrorMessage = "La patente es obligatoria")]
        [StringLength(20)]
        [Display(Name = "Patente")]
        public string Patente { get; set; } = string.Empty;

        [Required(ErrorMessage = "El precio es obligatorio")]
        [Range(0.01, 99999999, ErrorMessage = "El precio debe ser mayor a cero")]
        [Display(Name = "Precio")]
        public decimal Precio { get; set; }
    }
}
