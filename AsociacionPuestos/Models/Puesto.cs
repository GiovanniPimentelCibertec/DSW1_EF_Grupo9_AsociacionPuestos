using System.ComponentModel.DataAnnotations;

namespace AsociacionPuestos.Models
{
    public class Puesto
    {
        public int IdPuesto { get; set; }

        [Required(ErrorMessage = "El código es obligatorio.")]
        [StringLength(10)]
        [Display(Name = "Código")]
        public string Codigo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La ubicación es obligatoria.")]
        [StringLength(80)]
        [Display(Name = "Ubicación")]
        public string Ubicacion { get; set; } = string.Empty;

        [Required(ErrorMessage = "El giro es obligatorio.")]
        [StringLength(60)]
        public string Giro { get; set; } = string.Empty;

        // null = el puesto es de la asociación
        [Display(Name = "Propietario")]
        public int? IdSocio { get; set; }

        public bool Activo { get; set; } = true;

        public string? Propietario { get; set; }
    }
}
