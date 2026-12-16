using System.Security.Claims;
using AsociacionPuestos.Hubs;
using AsociacionPuestos.Models;
using AsociacionPuestos.Repositorios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Data.SqlClient;

namespace AsociacionPuestos.Controllers
{
    [Authorize]
    public class PagoController : Controller
    {
        private readonly IPagoRepositorio _pagos;
        private readonly IPuestoRepositorio _puestos;
        private readonly IHubContext<NotificacionHub> _hub;

        public PagoController(IPagoRepositorio pagos, IPuestoRepositorio puestos, IHubContext<NotificacionHub> hub)
        {
            _pagos = pagos;
            _puestos = puestos;
            _hub = hub;
        }

        public IActionResult Index()
        {
            var puestos = _puestos.Listar("").Select(x => new { x.IdPuesto, Texto = $"{x.Codigo} - {x.Propietario}" });
            ViewBag.Puestos = new SelectList(puestos, "IdPuesto", "Texto");
            return View();
        }

        // Se llama por AJAX desde wwwroot/js/pago.js
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar([FromBody] PagoRequest solicitud)
        {
            if (solicitud == null || solicitud.IdsDeudas.Count == 0)
            {
                return Json(new { ok = false, mensaje = "Seleccione al menos una deuda." });
            }
            try
            {
                var idUsuario = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                var idPago = _pagos.Registrar(idUsuario, solicitud.IdsDeudas);
                if (idPago == -1)
                {
                    return Json(new { ok = false, mensaje = "Alguna de las deudas ya fue pagada o no existe. Actualice la lista e intente otra vez." });
                }
                if (idPago <= 0)
                {
                    return Json(new { ok = false, mensaje = "No se pudo registrar el pago." });
                }

                await _hub.Clients.All.SendAsync("RecibirNotificacion", "Nuevo pago",
                    $"{User.Identity!.Name} registró el pago Nro. {idPago} ({solicitud.IdsDeudas.Count} ítem(s)).");

                return Json(new { ok = true, mensaje = $"Pago Nro. {idPago} registrado correctamente.", idPago });
            }
            catch (SqlException ex)
            {
                return Json(new { ok = false, mensaje = "Error de base de datos: " + ex.Message });
            }
        }
    }
}
