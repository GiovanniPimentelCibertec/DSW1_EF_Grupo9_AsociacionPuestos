using System.Text.RegularExpressions;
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
    public class DeudaController : Controller
    {
        private const int FilasPorPagina = 10;
        private readonly IDeudaRepositorio _deudas;
        private readonly IPuestoRepositorio _puestos;
        private readonly IConceptoRepositorio _conceptos;
        private readonly IHubContext<NotificacionHub> _hub;

        public DeudaController(IDeudaRepositorio deudas, IPuestoRepositorio puestos,
            IConceptoRepositorio conceptos, IHubContext<NotificacionHub> hub)
        {
            _deudas = deudas;
            _puestos = puestos;
            _conceptos = conceptos;
            _hub = hub;
        }

        public IActionResult Index(string? estado, string? periodo, string? filtro, int p = 0)
        {
            ViewBag.Estado = estado;
            ViewBag.Periodo = periodo;
            ViewBag.Filtro = filtro;
            ViewBag.Mensaje = TempData["Mensaje"]?.ToString();
            ViewBag.Error = TempData["Error"]?.ToString();
            try
            {
                var lista = _deudas.Listar(estado ?? "", periodo ?? "", (filtro ?? "").Trim());
                int paginas = Paginacion.TotalPaginas(lista.Count, FilasPorPagina);
                if (p < 0 || p >= paginas)
                {
                    p = 0;
                }
                var pagina = lista.Skip(p * FilasPorPagina).Take(FilasPorPagina).ToList();
                ViewBag.p = p;
                ViewBag.paginas = paginas;
                ViewBag.total = lista.Count;
                ViewBag.TotalPendiente = lista.Where(d => d.Estado == "Pendiente").Sum(d => d.Importe);
                return View(pagina);
            }
            catch (SqlException ex)
            {
                ViewBag.Error = "No se pudo cargar el listado: " + ex.Message;
                return View(new List<Deuda>());
            }
        }

        [HttpGet]
        [Authorize(Roles = "Administrador")]
        public IActionResult Generar()
        {
            CargarCombos();
            return View(new GenerarDeudaRequest { Periodo = DateTime.Today.ToString("yyyy-MM") });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public IActionResult Generar(GenerarDeudaRequest solicitud)
        {
            var error = Validar(solicitud);
            if (error != null)
            {
                ViewBag.Error = error;
                CargarCombos();
                return View(solicitud);
            }
            try
            {
                var creadas = _deudas.Generar(solicitud.IdsPuestos, solicitud.IdsConceptos, solicitud.Periodo);
                TempData[creadas == 0 ? "Error" : "Mensaje"] = creadas == 0
                    ? "No se creó ninguna deuda: ya existían para ese periodo."
                    : $"Se generaron {creadas} ítem(s) de deuda para el periodo {solicitud.Periodo}.";
                return RedirectToAction(nameof(Index), new { periodo = solicitud.Periodo });
            }
            catch (SqlException ex)
            {
                ViewBag.Error = "No se pudo generar la deuda: " + ex.Message;
                CargarCombos();
                return View(solicitud);
            }
        }

        [HttpGet]
        [Authorize(Roles = "Administrador")]
        public IActionResult Masiva()
        {
            CargarCombos();
            return View(new GenerarDeudaRequest { Periodo = DateTime.Today.ToString("yyyy-MM") });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Masiva(GenerarDeudaRequest solicitud)
        {
            var error = Validar(solicitud);
            if (error != null)
            {
                ViewBag.Error = error;
                CargarCombos();
                return View(solicitud);
            }
            try
            {
                var creadas = _deudas.Generar(solicitud.IdsPuestos, solicitud.IdsConceptos, solicitud.Periodo);
                if (creadas > 0)
                {
                    await _hub.Clients.All.SendAsync("RecibirNotificacion", "Deuda masiva",
                        $"{User.Identity!.Name} generó {creadas} deudas del periodo {solicitud.Periodo}.");
                }
                TempData[creadas == 0 ? "Error" : "Mensaje"] = creadas == 0
                    ? "No se creó ninguna deuda: ya existían para ese periodo."
                    : $"Se generaron {creadas} ítem(s) de deuda en {solicitud.IdsPuestos.Count} puesto(s).";
                return RedirectToAction(nameof(Index), new { periodo = solicitud.Periodo });
            }
            catch (SqlException ex)
            {
                ViewBag.Error = "No se pudo generar la deuda: " + ex.Message;
                CargarCombos();
                return View(solicitud);
            }
        }

        private static string? Validar(GenerarDeudaRequest solicitud)
        {
            if (solicitud.IdsPuestos.Count == 0)
            {
                return "Seleccione al menos un puesto.";
            }
            if (solicitud.IdsConceptos.Count == 0)
            {
                return "Seleccione al menos un concepto.";
            }
            if (!Regex.IsMatch(solicitud.Periodo ?? "", @"^\d{4}-(0[1-9]|1[0-2])$"))
            {
                return "El periodo debe tener el formato AAAA-MM.";
            }
            return null;
        }

        private void CargarCombos()
        {
            var puestos = _puestos.Listar("").Where(x => x.Activo).ToList();
            ViewBag.Puestos = puestos;
            ViewBag.ComboPuestos = new SelectList(puestos.Select(x => new { x.IdPuesto, Texto = $"{x.Codigo} - {x.Propietario}" }), "IdPuesto", "Texto");
            ViewBag.Conceptos = _conceptos.Listar(true);
        }
    }
}
