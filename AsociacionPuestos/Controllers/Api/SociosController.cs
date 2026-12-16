using AsociacionPuestos.Models;
using AsociacionPuestos.Repositorios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AsociacionPuestos.Controllers.Api
{
    [Route("api/socios")]
    [ApiController]
    public class SociosController : ControllerBase
    {
        private readonly ISocioRepositorio _socios;
        private readonly IPuestoRepositorio _puestos;

        public SociosController(ISocioRepositorio socios, IPuestoRepositorio puestos)
        {
            _socios = socios;
            _puestos = puestos;
        }

        [HttpGet]
        public ActionResult<List<Socio>> Listar(string? filtro)
        {
            return _socios.Listar(filtro ?? "");
        }

        [HttpGet("{id}")]
        public ActionResult<Socio> Obtener(int id)
        {
            var socio = _socios.Obtener(id);
            if (socio == null)
            {
                return NotFound();
            }
            return socio;
        }

        [HttpGet("{id}/puestos")]
        public ActionResult<List<Puesto>> Puestos(int id)
        {
            return _puestos.ListarPorSocio(id);
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public IActionResult Registrar(Socio socio)
        {
            var id = _socios.Registrar(socio);
            if (id == -1)
            {
                return Conflict(new { mensaje = "Ya existe un socio con ese DNI." });
            }
            return CreatedAtAction(nameof(Obtener), new { id }, _socios.Obtener(id));
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador")]
        public IActionResult Actualizar(int id, Socio socio)
        {
            socio.IdSocio = id;
            var filas = _socios.Actualizar(socio);
            if (filas == -1)
            {
                return Conflict(new { mensaje = "Ese DNI ya lo tiene otro socio." });
            }
            if (filas == 0)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
