using AsociacionPuestos.Models;
using AsociacionPuestos.Repositorios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace AsociacionPuestos.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class ConceptoController : Controller
    {
        private readonly IConceptoRepositorio _conceptos;

        public ConceptoController(IConceptoRepositorio conceptos)
        {
            _conceptos = conceptos;
        }

        public IActionResult Index()
        {
            ViewBag.Mensaje = TempData["Mensaje"]?.ToString();
            ViewBag.Error = TempData["Error"]?.ToString();
            try
            {
                return View(_conceptos.Listar(false));
            }
            catch (SqlException ex)
            {
                ViewBag.Error = "No se pudo cargar el listado: " + ex.Message;
                return View(new List<Concepto>());
            }
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View(new Concepto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(Concepto concepto)
        {
            if (!ModelState.IsValid)
            {
                return View(concepto);
            }
            try
            {
                var id = _conceptos.Registrar(concepto);
                if (id == -1)
                {
                    ModelState.AddModelError(nameof(Concepto.Nombre), "Ya existe un concepto con ese nombre.");
                    return View(concepto);
                }
                TempData["Mensaje"] = $"Concepto {concepto.Nombre} registrado.";
                return RedirectToAction(nameof(Index));
            }
            catch (SqlException ex)
            {
                ViewBag.Error = "No se pudo registrar: " + ex.Message;
                return View(concepto);
            }
        }

        [HttpGet]
        public IActionResult Editar(int id)
        {
            var concepto = _conceptos.Obtener(id);
            if (concepto == null)
            {
                TempData["Error"] = "El concepto no existe.";
                return RedirectToAction(nameof(Index));
            }
            return View(concepto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(Concepto concepto)
        {
            if (!ModelState.IsValid)
            {
                return View(concepto);
            }
            try
            {
                var filas = _conceptos.Actualizar(concepto);
                if (filas == -1)
                {
                    ModelState.AddModelError(nameof(Concepto.Nombre), "Ese nombre ya lo tiene otro concepto.");
                    return View(concepto);
                }
                TempData[filas == 0 ? "Error" : "Mensaje"] = filas == 0
                    ? "No se encontró el concepto."
                    : $"Concepto {concepto.Nombre} actualizado.";
                return RedirectToAction(nameof(Index));
            }
            catch (SqlException ex)
            {
                ViewBag.Error = "No se pudo actualizar: " + ex.Message;
                return View(concepto);
            }
        }
    }
}
