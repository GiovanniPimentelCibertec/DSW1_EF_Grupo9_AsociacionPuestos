using AsociacionPuestos.Protos;
using Grpc.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AsociacionPuestos.Controllers
{
    // Esta pantalla consume el servicio gRPC ConsultaPuesto
    [Authorize]
    public class ConsultaController : Controller
    {
        private readonly ConsultaPuesto.ConsultaPuestoClient _cliente;

        public ConsultaController(ConsultaPuesto.ConsultaPuestoClient cliente)
        {
            _cliente = cliente;
        }

        public async Task<IActionResult> Index(string? codigo)
        {
            ViewBag.Codigo = codigo;
            if (string.IsNullOrWhiteSpace(codigo))
            {
                return View((EstadoCuentaReply?)null);
            }
            try
            {
                var respuesta = await _cliente.ObtenerEstadoCuentaAsync(new PuestoRequest { Codigo = codigo });
                if (!respuesta.Encontrado)
                {
                    ViewBag.Error = $"No existe el puesto {respuesta.Codigo}.";
                    return View((EstadoCuentaReply?)null);
                }
                return View(respuesta);
            }
            catch (RpcException ex)
            {
                ViewBag.Error = "El servicio gRPC no respondió: " + ex.Status.Detail;
                return View((EstadoCuentaReply?)null);
            }
        }
    }
}
