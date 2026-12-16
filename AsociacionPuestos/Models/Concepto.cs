using System.ComponentModel.DataAnnotations;

namespace AsociacionPuestos.Models
{
    public class Concepto
    {
        public int IdConcepto { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(60)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El importe es obligatorio.")]
        [Range(0.01, 99999, ErrorMessage = "El importe debe ser mayor a 0.")]
        public decimal Importe { get; set; }

        public bool Activo { get; set; } = true;
    }
}
