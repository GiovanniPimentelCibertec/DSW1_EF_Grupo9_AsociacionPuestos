using System.ComponentModel.DataAnnotations;

namespace AsociacionPuestos.Models
{
    public class Socio
    {
        public int IdSocio { get; set; }

        [Required(ErrorMessage = "El DNI es obligatorio.")]
        [RegularExpression(@"^\d{8}$", ErrorMessage = "El DNI debe tener 8 dígitos.")]
        [Display(Name = "DNI")]
        public string Dni { get; set; } = string.Empty;

        [Required(ErrorMessage = "Los nombres son obligatorios.")]
        [StringLength(60)]
        public string Nombres { get; set; } = string.Empty;

        [Required(ErrorMessage = "Los apellidos son obligatorios.")]
        [StringLength(60)]
        public string Apellidos { get; set; } = string.Empty;

        [StringLength(15)]
        [Display(Name = "Teléfono")]
        public string? Telefono { get; set; }

        [StringLength(120)]
        [Display(Name = "Dirección")]
        public string? Direccion { get; set; }

        public bool Activo { get; set; } = true;

        [Display(Name = "Puestos")]
        public int CantidadPuestos { get; set; }

        public string NombreCompleto => $"{Apellidos}, {Nombres}";
    }
}
