using AsociacionPuestos.Models;
using AsociacionPuestos.Repositorios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;

namespace AsociacionPuestos.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class PuestoController : Controller
    {
        private const int FilasPorPagina = 8;
        private readonly IPuestoRepositorio _puestos;
        private readonly ISocioRepositorio _socios;

        public PuestoController(IPuestoRepositorio puestos, ISocioRepositorio socios)
        {
            _puestos = puestos;
            _socios = socios;
        }

        public IActionResult Index(string? filtro, int p = 0)
        {
            ViewBag.Filtro = filtro;
            ViewBag.Mensaje = TempData["Mensaje"]?.ToString();
            ViewBag.Error = TempData["Error"]?.ToString();
            try
            {
                var lista = _puestos.Listar((filtro ?? "").Trim());
                int paginas = Paginacion.TotalPaginas(lista.Count, FilasPorPagina);
                if (p < 0 || p >= paginas)
                {
                    p = 0;
                }
                var pagina = lista.Skip(p * FilasPorPagina).Take(FilasPorPagina).ToList();
                ViewBag.p = p;
                ViewBag.paginas = paginas;
                ViewBag.total = lista.Count;
                return View(pagina);
            }
            catch (SqlException ex)
            {
                ViewBag.Error = "No se pudo cargar el listado: " + ex.Message;
                return View(new List<Puesto>());
            }
        }

        [HttpGet]
        public IActionResult Crear()
        {
            CargarSocios();
            return View(new Puesto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(Puesto puesto)
        {
            if (!ModelState.IsValid)
            {
                CargarSocios();
                return View(puesto);
            }
            try
            {
                var id = _puestos.Registrar(puesto);
                if (id == -1)
                {
                    ModelState.AddModelError(nameof(Puesto.Codigo), "Ya existe un puesto con ese código.");
                    CargarSocios();
                    return View(puesto);
                }
                TempData["Mensaje"] = $"Puesto {puesto.Codigo.Trim().ToUpper()} registrado.";
                return RedirectToAction(nameof(Index));
            }
            catch (SqlException ex)
            {
                ViewBag.Error = "No se pudo registrar: " + ex.Message;
                CargarSocios();
                return View(puesto);
            }
        }

        [HttpGet]
        public IActionResult Editar(int id)
        {
            var puesto = _puestos.Obtener(id);
            if (puesto == null)
            {
                TempData["Error"] = "El puesto no existe.";
                return RedirectToAction(nameof(Index));
            }
            CargarSocios(puesto.IdSocio);
            return View(puesto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(Puesto puesto)
        {
            if (!ModelState.IsValid)
            {
                CargarSocios(puesto.IdSocio);
                return View(puesto);
            }
            try
            {
                var filas = _puestos.Actualizar(puesto);
                if (filas == -1)
                {
                    ModelState.AddModelError(nameof(Puesto.Codigo), "Ese código ya lo tiene otro puesto.");
                    CargarSocios(puesto.IdSocio);
                    return View(puesto);
                }
                TempData[filas == 0 ? "Error" : "Mensaje"] = filas == 0
                    ? "No se encontró el puesto."
                    : $"Puesto {puesto.Codigo.Trim().ToUpper()} actualizado.";
                return RedirectToAction(nameof(Index));
            }
            catch (SqlException ex)
            {
                ViewBag.Error = "No se pudo actualizar: " + ex.Message;
                CargarSocios(puesto.IdSocio);
                return View(puesto);
            }
        }

        private void CargarSocios(int? idSocioActual = null)
        {
            // También se muestra el dueño actual aunque esté inactivo, para no perderlo al editar
            var socios = _socios.Listar("").Where(s => s.Activo || s.IdSocio == idSocioActual);
            ViewBag.Socios = new SelectList(socios, nameof(Socio.IdSocio), nameof(Socio.NombreCompleto));
        }
    }
}
