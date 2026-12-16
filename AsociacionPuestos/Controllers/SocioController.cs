using AsociacionPuestos.Models;
using AsociacionPuestos.Repositorios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace AsociacionPuestos.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class SocioController : Controller
    {
        private const int FilasPorPagina = 8;
        private readonly ISocioRepositorio _socios;
        private readonly IPuestoRepositorio _puestos;

        public SocioController(ISocioRepositorio socios, IPuestoRepositorio puestos)
        {
            _socios = socios;
            _puestos = puestos;
        }

        public IActionResult Index(string? filtro, int p = 0)
        {
            ViewBag.Filtro = filtro;
            ViewBag.Mensaje = TempData["Mensaje"]?.ToString();
            ViewBag.Error = TempData["Error"]?.ToString();
            try
            {
                var lista = _socios.Listar((filtro ?? "").Trim());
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
                return View(new List<Socio>());
            }
        }

        public IActionResult Detalle(int id)
        {
            var socio = _socios.Obtener(id);
            if (socio == null)
            {
                TempData["Error"] = "El socio no existe.";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Puestos = _puestos.ListarPorSocio(id);
            return View(socio);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View(new Socio());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(Socio socio)
        {
            if (!ModelState.IsValid)
            {
                return View(socio);
            }
            try
            {
                var id = _socios.Registrar(socio);
                if (id == -1)
                {
                    ModelState.AddModelError(nameof(Socio.Dni), "Ya existe un socio con ese DNI.");
                    return View(socio);
                }
                TempData["Mensaje"] = $"Socio {socio.Apellidos}, {socio.Nombres} registrado.";
                return RedirectToAction(nameof(Index));
            }
            catch (SqlException ex)
            {
                ViewBag.Error = "No se pudo registrar: " + ex.Message;
                return View(socio);
            }
        }

        [HttpGet]
        public IActionResult Editar(int id)
        {
            var socio = _socios.Obtener(id);
            if (socio == null)
            {
                TempData["Error"] = "El socio no existe.";
                return RedirectToAction(nameof(Index));
            }
            return View(socio);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(Socio socio)
        {
            if (!ModelState.IsValid)
            {
                return View(socio);
            }
            try
            {
                var filas = _socios.Actualizar(socio);
                if (filas == -1)
                {
                    ModelState.AddModelError(nameof(Socio.Dni), "Ese DNI ya lo tiene otro socio.");
                    return View(socio);
                }
                TempData[filas == 0 ? "Error" : "Mensaje"] = filas == 0
                    ? "No se encontró el socio."
                    : $"Socio {socio.Apellidos}, {socio.Nombres} actualizado.";
                return RedirectToAction(nameof(Index));
            }
            catch (SqlException ex)
            {
                ViewBag.Error = "No se pudo actualizar: " + ex.Message;
                return View(socio);
            }
        }
    }
}
