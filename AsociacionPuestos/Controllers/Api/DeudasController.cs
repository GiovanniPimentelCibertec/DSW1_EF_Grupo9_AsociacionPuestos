using System.Text.RegularExpressions;
using AsociacionPuestos.Hubs;
using AsociacionPuestos.Models;
using AsociacionPuestos.Repositorios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace AsociacionPuestos.Controllers.Api
{
    [Route("api/deudas")]
    [ApiController]
    public class DeudasController : ControllerBase
    {
        private readonly IDeudaRepositorio _deudas;
        private readonly IHubContext<NotificacionHub> _hub;

        public DeudasController(IDeudaRepositorio deudas, IHubContext<NotificacionHub> hub)
        {
            _deudas = deudas;
            _hub = hub;
        }

        [HttpGet]
        public ActionResult<List<Deuda>> Listar(string? estado, string? periodo, string? filtro)
        {
            return _deudas.Listar(estado ?? "", periodo ?? "", filtro ?? "");
        }

        [HttpGet("{id}")]
        public ActionResult<Deuda> Obtener(int id)
        {
            var deuda = _deudas.Obtener(id);
            if (deuda == null)
            {
                return NotFound();
            }
            return deuda;
        }

        // La pantalla de pagos usa este método para llenar la tabla
        [HttpGet("pendientes/{idPuesto}")]
        public ActionResult<List<Deuda>> Pendientes(int idPuesto)
        {
            return _deudas.PendientesPorPuesto(idPuesto);
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Generar(GenerarDeudaRequest solicitud)
        {
            if (solicitud.IdsPuestos.Count == 0 || solicitud.IdsConceptos.Count == 0)
            {
                return BadRequest(new { mensaje = "Debe enviar al menos un puesto y un concepto." });
            }
            if (!Regex.IsMatch(solicitud.Periodo ?? "", @"^\d{4}-(0[1-9]|1[0-2])$"))
            {
                return BadRequest(new { mensaje = "El periodo debe tener el formato AAAA-MM." });
            }
            var creadas = _deudas.Generar(solicitud.IdsPuestos, solicitud.IdsConceptos, solicitud.Periodo!);
            if (creadas > 0)
            {
                await _hub.Clients.All.SendAsync("RecibirNotificacion", "Deuda masiva",
                    $"Se generaron {creadas} deudas del periodo {solicitud.Periodo} desde la API.");
            }
            return Ok(new { creadas });
        }
    }
}
