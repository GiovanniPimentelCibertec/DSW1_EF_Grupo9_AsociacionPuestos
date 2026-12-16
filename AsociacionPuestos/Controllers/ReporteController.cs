using AsociacionPuestos.Models;
using AsociacionPuestos.Repositorios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;

namespace AsociacionPuestos.Controllers
{
    [Authorize]
    public class ReporteController : Controller
    {
        private const int FilasPorPagina = 10;
        private readonly IPagoRepositorio _pagos;
        private readonly IDeudaRepositorio _deudas;
        private readonly ISocioRepositorio _socios;
        private readonly IPuestoRepositorio _puestos;

        public ReporteController(IPagoRepositorio pagos, IDeudaRepositorio deudas,
            ISocioRepositorio socios, IPuestoRepositorio puestos)
        {
            _pagos = pagos;
            _deudas = deudas;
            _socios = socios;
            _puestos = puestos;
        }

        public IActionResult Caja(DateTime? desde, DateTime? hasta, int p = 0)
        {
            var inicio = desde ?? DateTime.Today.AddDays(-30);
            var fin = hasta ?? DateTime.Today;
            ViewBag.Desde = inicio.ToString("yyyy-MM-dd");
            ViewBag.Hasta = fin.ToString("yyyy-MM-dd");
            if (inicio > fin)
            {
                ViewBag.Error = "La fecha inicial no puede ser mayor que la final.";
                return View(new List<FilaCaja>());
            }
            try
            {
                var lista = _pagos.ReporteCaja(inicio, fin);
                int paginas = Paginacion.TotalPaginas(lista.Count, FilasPorPagina);
                if (p < 0 || p >= paginas)
                {
                    p = 0;
                }
                var pagina = lista.Skip(p * FilasPorPagina).Take(FilasPorPagina).ToList();
                ViewBag.p = p;
                ViewBag.paginas = paginas;
                ViewBag.total = lista.Count;
                ViewBag.CantidadPagos = lista.Select(x => x.IdPago).Distinct().Count();
                ViewBag.TotalCaja = lista.Sum(x => x.Importe);
                return View(pagina);
            }
            catch (SqlException ex)
            {
                ViewBag.Error = "No se pudo generar el reporte: " + ex.Message;
                return View(new List<FilaCaja>());
            }
        }

        public IActionResult DeudasSocio(int? idSocio, string? estado, int p = 0)
        {
            ViewBag.Estado = estado;
            ViewBag.IdSocio = idSocio;
            ViewBag.Socios = new SelectList(_socios.Listar(""), nameof(Socio.IdSocio), nameof(Socio.NombreCompleto), idSocio);
            if (idSocio == null)
            {
                return View(new List<FilaDeudaSocio>());
            }
            try
            {
                var socio = _socios.Obtener(idSocio.Value);
                if (socio == null)
                {
                    ViewBag.Error = "El socio no existe.";
                    return View(new List<FilaDeudaSocio>());
                }
                var todas = _deudas.ReportePorSocio(idSocio.Value);
                ViewBag.Socio = socio;
                ViewBag.Puestos = _puestos.ListarPorSocio(idSocio.Value);
                ViewBag.TotalPendiente = todas.Where(x => x.Estado == "Pendiente").Sum(x => x.Importe);
                ViewBag.TotalPagado = todas.Where(x => x.Estado == "Pagado").Sum(x => x.Importe);

                var lista = string.IsNullOrEmpty(estado) ? todas : todas.Where(x => x.Estado == estado).ToList();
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
                ViewBag.Error = "No se pudo generar el reporte: " + ex.Message;
                return View(new List<FilaDeudaSocio>());
            }
        }
    }
}
