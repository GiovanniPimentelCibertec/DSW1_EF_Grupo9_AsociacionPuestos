using AsociacionPuestos.Models;
using AsociacionPuestos.Repositorios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AsociacionPuestos.Controllers.Api
{
    [Route("api/puestos")]
    [ApiController]
    public class PuestosController : ControllerBase
    {
        private readonly IPuestoRepositorio _puestos;
        private readonly ISocioRepositorio _socios;

        public PuestosController(IPuestoRepositorio puestos, ISocioRepositorio socios)
        {
            _puestos = puestos;
            _socios = socios;
        }

        [HttpGet]
        public ActionResult<List<Puesto>> Listar(string? filtro)
        {
            return _puestos.Listar(filtro ?? "");
        }

        [HttpGet("{id}")]
        public ActionResult<Puesto> Obtener(int id)
        {
            var puesto = _puestos.Obtener(id);
            if (puesto == null)
            {
                return NotFound();
            }
            return puesto;
        }

        // Si idSocio viene vacío el puesto queda a nombre de la asociación
        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public IActionResult Registrar(Puesto puesto)
        {
            if (!SocioValido(puesto.IdSocio))
            {
                return BadRequest(new { mensaje = "El socio indicado no existe." });
            }
            var id = _puestos.Registrar(puesto);
            if (id == -1)
            {
                return Conflict(new { mensaje = "Ya existe un puesto con ese código." });
            }
            return CreatedAtAction(nameof(Obtener), new { id }, _puestos.Obtener(id));
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador")]
        public IActionResult Actualizar(int id, Puesto puesto)
        {
            puesto.IdPuesto = id;
            if (!SocioValido(puesto.IdSocio))
            {
                return BadRequest(new { mensaje = "El socio indicado no existe." });
            }
            var filas = _puestos.Actualizar(puesto);
            if (filas == -1)
            {
                return Conflict(new { mensaje = "Ese código ya lo tiene otro puesto." });
            }
            if (filas == 0)
            {
                return NotFound();
            }
            return NoContent();
        }

        private bool SocioValido(int? idSocio)
        {
            return idSocio == null || _socios.Obtener(idSocio.Value) != null;
        }
    }
}
