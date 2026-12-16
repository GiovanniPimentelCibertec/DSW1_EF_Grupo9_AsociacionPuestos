using System.ComponentModel.DataAnnotations;

namespace AsociacionPuestos.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Ingrese su usuario.")]
        public string Usuario { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese su clave.")]
        [DataType(DataType.Password)]
        public string Clave { get; set; } = string.Empty;
    }

    public class GenerarDeudaRequest
    {
        public List<int> IdsPuestos { get; set; } = new();
        public List<int> IdsConceptos { get; set; } = new();
        public string Periodo { get; set; } = string.Empty;
    }

    public class PagoRequest
    {
        public List<int> IdsDeudas { get; set; } = new();
    }

    public class UsuarioSesion
    {
        public int IdUsuario { get; set; }
        public string Login { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Perfil { get; set; } = string.Empty;
    }
}
